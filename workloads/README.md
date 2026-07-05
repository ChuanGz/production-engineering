# Reproducible Workloads

The six profiles progress from correctness to bounded endurance. Run them in
order; do not start the one-million-request profile until the earlier decision is
`continue` and the operator retains control of the target.

```bash
ASPNETCORE_URLS=http://127.0.0.1:5080 \
  dotnet run --project src/ReferenceService

SOURCE_REVISION=$(git rev-parse HEAD) \
  node workloads/run.mjs \
  workloads/profiles/01-correctness.json \
  results/local/01-correctness.json
```

Set `TARGET_URL` only to an environment you own and are authorized to load test.
The runner stops when the profile's error-rate budget is exceeded. Preserve the
generated result with environment saturation, cost, recovery, variance, and
limitations in the production review; client-side JSON alone is incomplete
operational evidence.

The endurance profile defines one million requests but is intentionally excluded
from routine CI. Request count never determines PASS.
