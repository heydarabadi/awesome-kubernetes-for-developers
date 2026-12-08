# Learning checkpoints

This is a competency path, not a calendar. Finish a stage when you can **predict**, render or run, and explain the result without reading the answer. Without Docker or a cluster, complete the source-reading and rendering portions first and return to live checks later.

| Stage | Read | Build or inspect | Pass when you can... |
|---|---|---|---|
| 1. Objects and controllers | Chapter 1; labs 1 and 3 | Deployment, Service, probes | explain Pod replacement and readiness versus liveness. |
| 2. Request path | Chapter 2; Example 1 | two .NET APIs and ConfigMap | trace every port and selector to NameApi and diagnose 502. |
| 3. Work and data | Chapter 3; Example 2 | Job, PVC, reader; optional CronJob | avoid a duplicate report and explain a Pending PVC. |
| 4. Environments and access | Chapter 4; overlays and Example 3 | dev/prod render, Role, NetworkPolicy | distinguish Kubernetes API RBAC from Pod network policy and check CNI enforcement. |
| 5. Operations | Chapter 5; Example 3 HPA | HPA status, logs and Events | calculate CPU target relative to request and diagnose missing metrics. |

## Repeatable failure investigation

1. **Destination:** record active context and namespace.
2. **Desired state:** read the manifest or Kustomize render; extract name, labels, ports and image.
3. **Actual state:** inspect `get`, `describe` and Events. Use logs for the app and EndpointSlices for Services.
4. **Hypothesis:** write one precise cause, such as a selector-label mismatch. Change one variable, then observe again.
5. **Restore:** undo the experimental fault and prove the expected result returned.

## Capstone

Build a new service consumed by HelloApi. Create its image, Deployment and Service; place its URL in a ConfigMap; add readiness and resource requests; render dev/prod overlays; and write a Job that stores output on a PVC. Deliberately break an image name, a Service selector and a URL. For each, record **symptom, cause, diagnostic command and repair**. Reaching causes from observed data rather than guesses is the core skill.

Public Ingress/TLS, durable storage provisioners, enforced NetworkPolicy, live HPA metrics and observability stacks need add-ons, DNS, capacity and sometimes external access. Rendering YAML is only the first validation step; verify controller status and real requests afterward.
