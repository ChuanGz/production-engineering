# Production Engineering

A practical, vendor-neutral playbook for scaling, security, incident response, observability, and performance engineering in production systems.

## Status

The repository now includes a minimum production evidence contract. A controlled
reference service and measured exercises remain required before the guidance can
claim reproducible operational evidence.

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

## Setup and usage

No build or runtime setup is required. Start with the guide matching the current production problem, record the system context and baseline, then define measurable acceptance and stop conditions before making changes.

## Contribution

Read [CONTRIBUTING.md](CONTRIBUTING.md) before proposing significant work. Report suspected vulnerabilities through [SECURITY.md](SECURITY.md), not a public issue.

## License

Licensed under the [MIT License](LICENSE).
