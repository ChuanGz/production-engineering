# Production Engineering

A practical, vendor-neutral playbook for scaling, security, incident response, observability, and performance engineering in production systems.

## Status

The repository includes a minimum production evidence contract and a controlled
reference service with correlation, metrics, traces, health, injected dependency
latency, failure, and recovery tests. Measured workload exercises remain the next
evidence gate.

## What this repository covers

- [Scaling and capacity](docs/scaling-and-capacity.md)
- [Security](docs/security.md)
- [Incident management](docs/incidents.md)
- [Observability](docs/observability.md)
- [Performance and the one-million-request exercise](docs/performance.md)
- [Evidence-gated roadmap](ROADMAP.md)
- [Execution plan](PLAN.md)
- [Production engineering diagrams](docs/diagrams.md)
- [Production evidence pack](evidence/README.md)
- [Production review template](evidence/review-template.md)

Each guide separates goals, controls, measurements, and failure conditions. Recommendations must be adapted to the system's workload, risk, ownership model, and recovery objectives.

## Run the reference service

Requires the .NET 8 SDK.

```bash
dotnet run --project src/ReferenceService
```

The controlled critical path is `GET /critical-flow?delayMs=10`. Add
`failure=error` to inject a dependency failure. Validate the instrumentation and
recovery contract with:

```bash
dotnet test ProductionEngineering.sln
```

This service is an operational laboratory, not a production application or a
performance claim.

## Contribution

Read [CONTRIBUTING.md](CONTRIBUTING.md) before proposing significant work. Report suspected vulnerabilities through [SECURITY.md](SECURITY.md), not a public issue.

## License

Licensed under the [MIT License](LICENSE).

## Evidence & Workload Artifacts

- `evidence/`: production evidence packs and verification records.
- `results/`: benchmark and workload run outputs.
- Pairs with [Engineering Playbook](https://github.com/ChuanGz/engineering-playbook) and [AI Engineering Playbook](https://github.com/ChuanGz/ai-playbook).
