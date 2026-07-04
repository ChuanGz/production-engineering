# Performance Engineering

Performance work requires a workload model, a stable environment, and percentile-based results.

## One-million-request exercise

"One million requests" is incomplete until the test defines:

- total requests and test duration;
- arrival pattern and concurrency;
- request mix, payloads, and data distribution;
- cache state and dependency behavior;
- latency percentiles and error budget;
- resource and cost limits;
- warm-up, repetition, and result variance;
- overload behavior and recovery time.

The goal is not to produce a large number. It is to find the system's operating envelope and the first unsafe failure mode.

## Evidence

Preserve the test configuration, environment, revision, raw results, analysis, and known limitations. Compare changes against the same baseline and reject improvements that hide errors, shift cost to another dependency, or degrade recovery.
