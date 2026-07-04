# Scaling and Capacity

Scaling begins with a workload model, not an infrastructure product.

## Establish the baseline

Record request rate, concurrency, payload size, read/write ratio, dependency latency, resource saturation, queue depth, error rate, and cost per useful transaction. Separate average behavior from peaks and sustained load.

## Choose the constraint

Identify the limiting resource and test one change at a time. Common choices include reducing work, caching bounded data, improving algorithms or queries, controlling concurrency, scaling a component vertically, or adding horizontal capacity.

## Release evidence

A scaling change needs a reproducible workload, before-and-after measurements, failure behavior at the limit, cost impact, rollback criteria, and an owner for ongoing capacity review.
