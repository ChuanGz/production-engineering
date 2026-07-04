# Production Engineering Diagrams

## Production control loop

```mermaid
flowchart LR
    Intent["User and business intent"] --> Change["Design and change"]
    Change --> Gate["Test and release gate"]
    Gate --> Runtime["Production runtime"]
    Runtime --> Signals["Metrics, logs, traces, profiles"]
    Signals --> Detect["Detect impact and constraint"]
    Detect --> Respond["Stabilize and recover"]
    Respond --> Learn["Incident or outcome review"]
    Learn --> Decision["Keep, adapt, stop, or escalate"]
    Decision --> Change
```

## Observable critical request

```mermaid
flowchart LR
    Client["Client"] --> Edge["Edge or gateway"]
    Edge --> App["Application"]
    App --> Data[("Owned data")]
    App --> Dependency["External dependency"]

    Edge -. "correlation ID" .-> Telemetry["Telemetry pipeline"]
    App -. "logs, metrics, traces" .-> Telemetry
    Data -. "latency, errors, saturation" .-> Telemetry
    Dependency -. "outcome and duration" .-> Telemetry
    Telemetry --> Operator["Operator view and actionable alert"]
    Operator --> Runbook["Owned response or escalation"]
```

## Performance experiment staircase

```mermaid
flowchart TD
    Correct["Correctness at low concurrency"] --> Steady["Expected steady state"]
    Steady --> Peak["Peak and burst"]
    Peak --> Degraded["Dependency degradation"]
    Degraded --> Overload["Overload and recovery"]
    Overload --> Endurance["One-million-request endurance"]
    Endurance --> Envelope["Document operating envelope"]

    Correct -. "fail" .-> Repair["Repair correctness or instrumentation"]
    Steady -. "fail" .-> Repair
    Peak -. "fail" .-> Repair
    Degraded -. "fail" .-> Repair
    Overload -. "fail" .-> Repair
    Repair --> Correct
```

## Incident decision flow

```mermaid
sequenceDiagram
    participant Signal as Signal or report
    participant Lead as Incident lead
    participant Team as Responders
    participant Owner as Service owner
    participant Review as Learning review

    Signal->>Lead: User impact and evidence
    Lead->>Team: Establish scope, roles, and timeline
    Team->>Owner: Propose lowest-risk stabilization
    Owner-->>Team: Authorize action or escalation
    Team->>Lead: Verify recovery and residual risk
    Lead->>Review: Preserve timeline and decisions
    Review-->>Owner: Keep, adapt, stop, or escalate
```
