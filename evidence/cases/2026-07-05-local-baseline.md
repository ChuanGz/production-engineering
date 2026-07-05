# Local Reference-Service Baseline

## Decision

- Decision: `continue` to overload/recovery design
- Source revision: `ae1255b`
- Environment: macOS arm64, Node.js v22.12.0 client, local .NET 8 service
- Limitation: client and service shared one laptop; saturation and cost were not
  captured, so these results do not define production capacity

## Results

| Profile | Requests | Concurrency | Errors | p50 | p95 | p99 | Result |
|---|---:|---:|---:|---:|---:|---:|---|
| Correctness | 20 | 1 | 0 | 6.75 ms | 130.35 ms | 130.35 ms | Continue |
| Steady state | 1,000 | 10 | 0 | 11.46 ms | 13.18 ms | 22.88 ms | Continue |
| Burst | 2,000 | 50 | 0 | 11.49 ms | 28.34 ms | 64.21 ms | Continue |
| Dependency degradation | 500 | 10 | 50 expected | 101.64 ms | 111.19 ms | 120.05 ms | Continue |

The degraded profile injected one controlled HTTP 503 per ten requests. Its 10%
error rate remained below the profile's 15% stop threshold, and a subsequent
non-failing request succeeded in the integration suite. The result demonstrates
injection and recovery visibility, not acceptable customer availability.

## Findings and next decision

- The first correctness request included process/client warm-up and dominated
  p95; a reviewed report must separate warm-up from steady state.
- Client-side latency and error rate are reproducible, but CPU, memory, queueing,
  telemetry export, and unit cost are still absent.
- The overload/recovery profile must capture saturation and recovery time before
  it is run as evidence.
- The one-million-request profile remains deliberately unexecuted. It may run
  only after overload/recovery passes and an operator stop mechanism is verified.
