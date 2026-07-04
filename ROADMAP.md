# Roadmap

This roadmap turns operational knowledge into a reviewable production system.
It does not claim that a workload or control is proven until measurement or an
exercise produces evidence.

## Outcome

Help an engineer move from an unknown system to an owned operating envelope:
known critical flows, measurable service health, controlled changes, tested
recovery, and evidence-led capacity decisions.

## Milestone 0: Production context

- Define users, critical workflows, dependencies, and business impact.
- Inventory sensitive data, privileged actions, and trust boundaries.
- Name service owners, escalation paths, and decision authority.
- Record current deployment, rollback, backup, and recovery mechanisms.

**Exit evidence:** one system context record identifies what must be protected,
who owns it, and which unknowns can change a production decision.

## Milestone 1: Observable critical path

- Introduce stable correlation across edge, application, data, and dependencies.
- Add structured logs, request and dependency metrics, and distributed traces.
- Define a small service-level indicator set for the critical workflow.
- Build one operator view from customer symptom to likely failing boundary.

**Exit evidence:** an operator can answer impact, location, onset, and recent
change using telemetry without reproducing the issue locally.

## Milestone 2: Safe delivery and recovery

- Define release readiness, progressive exposure, and rollback triggers.
- Test backup restore, configuration rollback, and dependency degradation.
- Document runbooks with authority, prerequisites, verification, and fallback.
- Exercise one failure scenario and record gaps as owned work.

**Exit evidence:** a release and a rollback are repeatable; recovery evidence
shows data and service behavior, not only successful command execution.

## Milestone 3: Security operating model

- Threat-model the critical workflow and privileged operations.
- Enforce least privilege, secret lifecycle, input boundaries, and auditability.
- Add dependency and artifact provenance checks to delivery.
- Exercise vulnerability intake, containment, recovery, and disclosure decisions.

**Exit evidence:** each material control has an owner, test result, review
trigger, and residual risk; no checklist is accepted as proof by itself.

## Milestone 4: Incident learning system

- Define severity by user and business impact rather than technical novelty.
- Establish incident command, communication, evidence preservation, and handoff.
- Review contributing system conditions without removing decision accountability.
- Convert findings into keep, adapt, stop, or escalate decisions.

**Exit evidence:** one exercise or real incident demonstrates detection,
coordination, stabilization, communication, and verified corrective learning.

## Milestone 5: Capacity and performance baseline

- Model normal, peak, burst, and one degraded workload.
- Measure latency percentiles, errors, saturation, queueing, and cost.
- Identify the first constraint before selecting a scaling mechanism.
- Convert the model into test profiles, alerts, and capacity review triggers.

**Exit evidence:** results are reproducible and preserve workload, environment,
revision, raw data, variance, and known limitations.

## Milestone 6: One-million-request exercise

Run one million requests as a bounded experiment, not a headline. Define duration,
arrival rate, concurrency, request mix, data distribution, cache state, dependency
behavior, latency and error budgets, resource limits, and recovery expectations.

Use progressive profiles:

1. correctness at low concurrency;
2. expected steady state;
3. credible peak and burst;
4. dependency degradation;
5. overload and recovery;
6. one-million-request endurance under the accepted profile.

**Exit evidence:** the operating envelope and first unsafe failure mode are known.
A pass requires correctness and recovery within the stated budget, not merely a
completed request count.

## Milestone 7: Production review loop

- Correlate incidents, reliability, capacity, security, and cost evidence.
- Remove unactionable alerts and controls that do not prevent a named failure.
- Revisit architecture only when observed pressure justifies migration cost.
- Publish reusable, anonymized lessons without exposing private system evidence.

**Exit evidence:** each review produces a documented continue, adapt, stop, or
escalate decision with an owner and re-evaluation trigger.

See the [execution plan](PLAN.md) and
[production diagrams](docs/diagrams.md).
