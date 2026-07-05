# Production Evidence Pack

This directory defines the minimum review contract for one bounded system. Copy
the template for a real review; do not fill unknown fields with invented values.
Raw measurements belong under a dated result directory and must remain linked
from the review.

## Ownership and triggers

| Artifact | Decision it supports | Owner | Review trigger |
|---|---|---|---|
| System context | What must be protected and who can act | Service owner | Workflow, dependency, or ownership change |
| Service objective | Whether customer impact requires action | Service owner | Traffic, risk, or error-budget change |
| Runbook | How an operator contains and verifies recovery | On-call owner | Exercise, incident, or command change |
| Incident timeline | Which conditions and decisions must change | Incident commander | Every material incident or game day |
| Capacity model | When capacity action is justified | Service owner | Workload or unit-cost change |
| Threat model | Which abuse path needs a tested control | Security owner | Trust-boundary or sensitive-data change |
| Performance report | Where the operating envelope ends | Test owner | Revision, environment, or profile change |

Completion means the artifact can drive its named decision. File presence is not
evidence of completion.
