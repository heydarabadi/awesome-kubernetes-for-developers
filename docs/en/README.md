# English textbook: learn Kubernetes from the source

Read this by **source module**, not by video sequence. Open the referenced files in the parent course directory as you study. Paths such as `Module6/HelloApi/Program.cs` are relative to that parent directory. The supplied source is not copied into this publishable repository; the independent runnable examples are in `labs/`.

## Study method

1. Read the chapter question, open its source files and trace namespace, labels, ports and image names.
2. Before touching a cluster, check `kubectl config current-context` and `kubectl get nodes`. Some supplied scripts delete clusters or install remote add-ons; review them before running them.
3. Use read-only inspection commands, `helm template` and `kubectl kustomize` to compare observations with the lesson.
4. Run the independent [labs](../../labs/README.md) on a disposable cluster, then answer the chapter exercises without looking up the solution.
5. Build the [independent implementations](../../examples/README.md): two APIs, a report worker, and policy/autoscaling. Each includes real code or manifests, expected results and a failure exercise.

| Chapter | Source | Goal |
|---|---|---|
| [1. kubectl to healthy Pods](01-foundations-workloads.md) | Module4–5 | contexts, Deployments, rollouts, probes, resources, sidecars |
| [2. A request through two APIs](02-network-configuration.md) | Module6–8 | Services, Ingress, TLS, ConfigMaps and Secrets |
| [3. Finite work and data](03-batch-storage.md) | Module9–11 | Jobs, CronJobs, PVCs, StatefulSets, DaemonSets |
| [4. Scheduling, packaging, security](04-platform-security.md) | Module13–16 | taints, CRDs, Kustomize, Helm, RBAC, NetworkPolicy |
| [5. Operations and observability](05-operations.md) | Module17–20 | HPA, Prometheus, OTel, mesh, Rancher, cert-manager |

**Prerequisites:** containers, images, HTTP ports, JSON/YAML and a small .NET app. **Mental model:** user request → Ingress (when present) → Service → Pod → app; control path: manifest → API server → controller/scheduler → kubelet. The Service name stays stable while Pods can move.

Keep the [learning checkpoints](learning-path.md) beside the chapters to decide when you are ready to move on.

There is no Module12 directory in the supplied source. Some files deliberately contain errors or need external images, add-ons, DNS and registry access. A live result is proven only on a cluster with those dependencies.

Further reading: [Kubernetes concepts](https://kubernetes.io/docs/concepts/), [kubectl reference](https://kubernetes.io/docs/reference/kubectl/), [security checklist](https://kubernetes.io/docs/concepts/security/security-checklist/).
