# Production Review: `<system and revision>`

## Decision record

- Decision: `continue | adapt | stop | escalate`
- Owner:
- Review date:
- Re-evaluation trigger:
- Evidence limitations:

## System context

- Critical customer outcome:
- Business impact of failure:
- Data requiring protection:
- Privileged actions:
- Dependencies and trust boundaries:
- Service owner and escalation path:
- Deployment, rollback, backup, and restore mechanism:
- Unknowns capable of changing this decision:

## Service objective

- Service-level indicator and measurement point:
- Target and window:
- Error-budget policy:
- Alert threshold and operator action:
- Excluded traffic and reason:

## Runbook

- Symptom and customer impact:
- Required authority and prerequisites:
- Diagnosis steps and expected evidence:
- Containment action:
- Recovery action:
- Verification from customer behavior and data:
- Fallback, escalation, and stop condition:

## Incident or exercise timeline

| Time | Signal or observation | Decision and owner | Result |
|---|---|---|---|
| | | | |

- Detection gap:
- Stabilization and communication result:
- Contributing system conditions:
- Corrective experiment, owner, and due trigger:

## Capacity model

- Normal, peak, burst, and degraded demand:
- Request mix and data distribution:
- Current limiting resource:
- Capacity range and uncertainty:
- Unit-cost model:
- Scale-up and scale-down triggers:

## Threat model

| Asset or action | Abuse path | Prevent or detect control | Test evidence | Residual risk owner |
|---|---|---|---|---|
| | | | | |

## Performance report

- Source revision and environment identity:
- Workload profile and raw-result link:
- Duration, arrival rate, concurrency, and cache state:
- Latency percentiles, errors, and saturation:
- Dependency behavior and queueing:
- Cost or bounded proxy:
- Recovery time and first unsafe failure mode:
- Variance and known limitations:

## Evidence integrity checks

- [ ] Raw input and results are preserved.
- [ ] Time window, revision, and environment are identifiable.
- [ ] Averages and request totals are not the only measurements.
- [ ] Recovery includes customer behavior and data verification.
- [ ] Every action has an owner and review trigger.
- [ ] Secrets, personal data, and exploitable production detail are removed.
