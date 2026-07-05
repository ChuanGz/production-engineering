import { readFile, writeFile, mkdir } from "node:fs/promises";
import { cpus } from "node:os";
import { dirname } from "node:path";

const [profilePath, outputPath] = process.argv.slice(2);
if (!profilePath || !outputPath) {
  throw new Error("usage: node workloads/run.mjs <profile.json> <result.json>");
}

const profile = JSON.parse(await readFile(profilePath, "utf8"));
const baseUrl = process.env.TARGET_URL ?? "http://127.0.0.1:5080";
const latencies = [];
let completed = 0;
let errors = 0;
let stopped = false;
const startedAt = new Date();

async function worker(index) {
  for (let request = index; request < profile.requests && !stopped; request += profile.concurrency) {
    const failure = profile.failureEvery > 0 && request % profile.failureEvery === 0
      ? "&failure=error"
      : "";
    const started = performance.now();
    try {
      const response = await fetch(
        `${baseUrl}/critical-flow?delayMs=${profile.delayMs}${failure}`,
        { signal: AbortSignal.timeout(profile.timeoutMs) },
      );
      latencies.push(performance.now() - started);
      completed++;
      if (!response.ok) errors++;
    } catch {
      latencies.push(performance.now() - started);
      completed++;
      errors++;
    }
    if (errors / completed > profile.stopErrorRate) stopped = true;
  }
}

await Promise.all(Array.from({ length: profile.concurrency }, (_, index) => worker(index)));
latencies.sort((a, b) => a - b);
const percentile = (value) => latencies[Math.min(
  latencies.length - 1,
  Math.floor(latencies.length * value),
)] ?? 0;
const endedAt = new Date();
const durationSeconds = (endedAt - startedAt) / 1000;
const result = {
  schemaVersion: "1.0",
  profile: profile.name,
  sourceRevision: process.env.SOURCE_REVISION ?? "working-tree",
  environment: {
    runtime: process.version,
    platform: process.platform,
    architecture: process.arch,
    logicalCpuCount: cpus().length,
    target: baseUrl,
  },
  startedAt: startedAt.toISOString(),
  endedAt: endedAt.toISOString(),
  workload: profile,
  measurements: {
    completed,
    errors,
    errorRate: completed === 0 ? 1 : errors / completed,
    requestsPerSecond: completed / Math.max(durationSeconds, 0.001),
    latencyMs: { p50: percentile(0.50), p95: percentile(0.95), p99: percentile(0.99) },
  },
  decision: stopped ? "stop" : "continue",
  stopReason: stopped ? "error-rate budget exceeded" : null,
  limitations: [
    "Client-side measurements from one process",
    "No production capacity or availability claim",
  ],
};

await mkdir(dirname(outputPath), { recursive: true });
await writeFile(outputPath, `${JSON.stringify(result, null, 2)}\n`);
console.log(JSON.stringify(result.measurements));
if (stopped) process.exitCode = 2;
