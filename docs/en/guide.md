# Kubernetes for Developers: a section-by-section guide

This is an original companion to the course's 58-topic sequence, not a transcript. Follow each topic with a small experiment in the [labs](../../labs/README.md). You should already understand container images, HTTP ports, YAML and a terminal. The key mental model: submit **desired state** to the API; controllers repeatedly compare it with **actual state** and reconcile the difference.

## 1. Foundations and tools (videos 1–13)

1. **Welcome:** The goal is to deploy, diagnose and secure an app. Learn the relationship between resources instead of memorizing commands.
2. **What you will learn:** Progress from workloads to networking, storage, security and observability. Recreate each stage on a disposable cluster.
3. **Audience and prerequisites:** Know images, containers, HTTP and YAML. `kubectl` talks to Kubernetes; Docker builds images and may host a local cluster.
4. **What is Kubernetes?** It orchestrates container workloads against desired state: for example, keep two replicas available. It cannot automatically restore deleted application data.
5. **Architecture introduction:** API server accepts requests; etcd stores cluster state; scheduler chooses nodes; controllers reconcile; kubelet runs Pods on a node. Creating a Deployment ultimately produces ReplicaSets and Pods.
6. **Teaser demo:** Trace `Deployment → ReplicaSet → Pod → Service`. Use `kubectl describe` for conditions and `kubectl get events` for recent failures.
7. **Docker Desktop and Minikube:** Both offer local clusters. Their networking and storage defaults differ, so inspect the environment before reusing manifests.
8. **KinD:** Runs Kubernetes nodes as containers. Create a test cluster with `kind create cluster --name awesome-k8s`, then check `kubectl get nodes`.
9. **Authentication and kubeconfig:** Kubeconfig holds clusters, users and contexts. Run `kubectl config current-context` before changes; never commit credentials.
10. **kubectl, imperative commands, contexts:** Imperative commands help explore; declarative manifests make changes reviewable. `kubectl config get-contexts` and `-n <namespace>` show where a command acts.
11. **K9s:** A terminal resource browser using your kubeconfig permissions. Confirm context before edits or deletes.
12. **Lens / OpenLens:** A graphical cluster view. Feature sets vary by release; learn the equivalent kubectl operations for diagnosis.
13. **VS Code and IDE integration:** YAML schema help catches typos, but acceptance depends on the cluster API version and installed CRDs.

## 2. Workloads (14–19)

14. **Declarative Deployment:** `replicas` is desired Pod count; `selector.matchLabels` identifies managed Pods; `template` defines each Pod. The selector must match template labels. Try [lab 1](../../labs/README.md).
15. **ReplicaSets:** A Deployment creates and manages them. Deleting a Pod leads to replacement; directly editing its ReplicaSet is usually overwritten by the Deployment workflow.
16. **Rolling updates:** A Pod template change creates a new ReplicaSet and shifts replicas gradually. Watch `kubectl rollout status deployment/web`; a readiness probe helps protect traffic during the transition.
17. **Readiness, liveness, startup probes:** Readiness controls traffic eligibility, liveness restarts an unhealthy container, startup gives slow initialization a grace period. A fragile external dependency is usually a poor liveness check. Try [lab 3](../../labs/README.md).
18. **Requests and limits:** The scheduler uses requests for placement. CPU limits can throttle; exceeding a memory limit can kill a container. Some original course manifests have empty `resources:` sections; use a complete lab manifest when practicing.
19. **Sidecars:** Helpers share a Pod's network and volumes with the main container, such as a tightly coupled file processor. Their shared lifecycle makes them unsuitable for loosely coupled services.

## 3. Services, ingress, configuration (20–28)

20. **Service types:** ClusterIP exposes inside the cluster, NodePort on a node port, LoadBalancer through infrastructure. `port` is the Service port; `targetPort` is the application port. The course's Module6 example maps 80 to 8080.
21. **Service demo:** `kubectl get endpointslice -n learn-k8s` reveals selected backends. If none appear, compare the Service selector, Pod labels and Pod readiness.
22. **How Services work:** A stable DNS name reaches changing Pod backends via the cluster networking implementation. Clients should use the Service name rather than a Pod IP.
23. **Ingress:** HTTP(S) host/path rules target Services. An Ingress object requires an installed controller. Module7 routes `/` for `my-domain.com` to `hello-api` port 80.
24. **Ingress demo:** Trace `client → ingress controller → Service → Pod`. For 404 check host/path; for 503 inspect Service endpoints and readiness.
25. **TLS:** The hostname, certificate Secret and controller configuration must agree. Edge TLS does not necessarily encrypt traffic within the cluster.
26. **Local development:** `kubectl port-forward service/web 8080:80` is a convenient test route, not a production ingress. Automate your edit/build/deploy loop after verifying context.
27. **ConfigMaps:** Keep non-sensitive config outside images. Environment variables are read at container start; mounted files have different refresh behavior. Module8 demonstrates both, and [lab 2](../../labs/README.md) shows env injection.
28. **Secrets:** Base64 is encoding, not encryption. Restrict RBAC, configure encryption at rest for real clusters and keep real credentials out of Git.

## 4. Batch, storage, scheduling (29–35)

29. **Jobs and CronJobs:** A Job runs finite work to completion; a CronJob creates Jobs on a schedule. Make repeated or retried work idempotent. Module9 runs each minute; its CronJob lacks a namespace field, so it lands in the command's current namespace.
30. **Storage:** Ephemeral volumes disappear with the Pod. PV is capacity, PVC is a claim, StorageClass determines provisioning. Module10 asks for `standard`, which may not exist on your cluster. Try [lab 4](../../labs/README.md).
31. **StatefulSets:** Stable identities (`nginx-0`) and per-replica PVCs suit stateful apps. Module11 combines a headless Service and volumeClaimTemplates. Data durability still depends on storage and backups.
32. **DaemonSets:** Run one Pod on each eligible node, often for collection or node agents. Use Deployments for ordinary replicated APIs.
33. **Architecture overview:** Trace API server, scheduler, controller manager, kubelet, runtime and network plugin. Pending points toward scheduling/storage; CrashLoopBackOff points toward application execution.
34. **Taints and tolerations:** A taint repels Pods without a matching toleration; a toleration permits placement but does not force it. Use selector or affinity for placement. Module13's affinity requires `disk=ssd`.
35. **Cordon and drain:** Cordon stops new scheduling; drain evicts eligible workloads for maintenance. Check spare capacity, disruption budgets and local data first.

## 5. Extensibility, packaging, security (36–43)

36. **Extensibility overview:** Prefer built-in resources where they fit; consider a CRD and controller for genuinely new domain state.
37. **CRDs:** Define a new Kubernetes API resource. Module14's `Apple` is a stored typed object; creating one alone does not run code.
38. **Operators:** Controllers reconcile custom resources with domain-specific behavior, such as database backups or replica management. A CRD without a controller mostly adds structured API storage.
39. **Packaging overview:** Keep environment differences small and explicit instead of copying entire manifest trees.
40. **Kustomize:** Build overlays on a base; inspect the rendered result with `kubectl kustomize <dir>` before applying it.
41. **Helm:** Charts template resources from values. Run `helm lint` and `helm template`; review third-party chart behavior before install.
42. **RBAC:** Role is namespace-scoped, ClusterRole cluster-scoped; bindings grant them to subjects. Module16 grants bob get/list/watch on Pods. Verify using `kubectl auth can-i`.
43. **NetworkPolicies:** Restrict Pod traffic only when the CNI enforces them. Plan DNS and monitoring connectivity before applying default deny.

## 6. Operations and ecosystem (44–58)

44. **Operations overview:** Separate Pod health, cluster health and user-facing correctness. Ready does not prove a request is correct.
45. **Metrics Server and HPA:** Metrics Server usually supplies the resource metrics API. HPA adjusts replicas from metrics; CPU utilization targets require CPU requests.
46. **Prometheus stack:** Scraping, queries and alerting. High-cardinality labels are costly; plan retention and storage.
47. **OpenTelemetry, Loki, Jaeger:** Traces connect request spans, logs record events, metrics show numeric trends. A Collector receives, processes and exports telemetry. Module17 needs its operator CRD and external services before it can run.
48. **Service meshes:** Add traffic controls and often mTLS, at operational cost. Establish a concrete need before adoption.
49. **Managed Kubernetes:** Providers operate some control-plane pieces; you still design access, node lifecycle, storage, costs and backups.
50. **Rancher:** A multi-cluster management and access interface. Confirm its precise role and supported version in your environment.
51. **kubeadm:** Builds self-managed clusters. You own networking, certificates, upgrades, etcd health and recovery testing.
52. **Additional tools overview:** Understand the Kubernetes API first; tools are different views of its resources.
53. **cert-manager / Let's Encrypt:** Issuers and Certificates request and renew TLS certs. Public challenges require reachable DNS/endpoints; a local-only domain is insufficient.
54. **kubectx and kubens:** Shortcuts for context and namespace switching. Recheck active context and namespace after switching.
55. **Kubernetes Dashboard:** A web interface that needs strict authentication and RBAC. Avoid broadly privileged shared tokens.
56. **Private registries:** `imagePullSecrets` let Pods pull private images. Scope and rotate credentials; inspect Pod events for ImagePullBackOff.
57. **kubectl JSON with jq:** `kubectl get pods -o json | jq '.items[].metadata.name'` reads structured fields. In PowerShell, `ConvertFrom-Json` is another option.
58. **Course conclusion:** Build an app from image through Deployment, Service, config, probes, resource sizing, logs and permissions; introduce a failure and diagnose it with describe/events/logs.

## Course examples decoded

- **Module5 Deployment:** `selector.matchLabels.app=nginx` matches `template.metadata.labels.app=nginx`; two replicas means two desired Pods, not two nodes.
- **Module6 Service:** NodePort 30000 exposes a node port; Service port 80 routes to application port 8080. With kind, host access can require port mappings, so start with port-forward.
- **Module8 ConfigMap:** The two Deployments have `version: env-example` and `version: volume-example`; the Service selects only the env version. Changing selector changes routing, provided the target is ready.
- **Module9 CronJob:** `* * * * *` schedules every minute. Long-running jobs make concurrency policy and idempotency important.
- **Module11 StatefulSet:** Each replica gets a separate PVC. A stable name is not a substitute for backups.
- **Module14 Apple CRD:** An API record needs a controller to produce useful operational effects.

## Understand the four labs in detail

### Lab 1: Deployment to HTTP response

In [01-web.yaml](../../labs/01-web.yaml), the Namespace scopes resource names. The Deployment requests two Pods. Its `selector.matchLabels.app: web` matches the Pod template label; mismatching these breaks ownership. nginx listens on container port 80. The Service also selects `app: web` and provides the stable name `web.learn-k8s.svc.cluster.local`. Port-forward opens a temporary tunnel from your computer to that Service. Scaling to three changes Pod count while the Service name remains. If `kubectl get endpointslice -n learn-k8s` has no destinations, inspect selectors and readiness.

### Lab 2: Separate ConfigMap and Job

In [02-config-job.yaml](../../labs/02-config-job.yaml), the ConfigMap holds `GREETING`. The Job's `configMapKeyRef` injects it as an environment variable, and the shell prints it. `kubectl logs job/print-message` reveals the result. A completed Job does not rerun merely because you apply the same named object again; create a new Job name for a new run. Do not put credentials in this ConfigMap.

### Lab 3: Three probes, three questions

In [03-probes.yaml](../../labs/03-probes.yaml), each probe requests `GET /` on port 80. Startup gives boot time before liveness/readiness take over. Failed readiness removes traffic eligibility; repeated failed liveness restarts the container. Probing `/` on nginx is educational. A real API's readiness route should test ability to serve, while liveness should test internal process health without making a temporary external outage restart every replica.

### Lab 4: The scope of PVC persistence

In [04-storage.yaml](../../labs/04-storage.yaml), a PVC requests 100Mi and the Job mounts it at `/data`. The created file is in the volume rather than the container's temporary layer. Completing the Job does not remove the PVC. If no suitable StorageClass exists, the claim stays Pending. If the underlying disk or local cluster is lost, the data can still disappear. Test persistence with a reader Pod mounting the same PVC on a compatible node; design backups separately for real workloads.

## Quick troubleshooting map

| Symptom | First checks | Common causes |
|---|---|---|
| Pod Pending | `kubectl describe pod`, PVC, node resources | insufficient capacity, taint, missing provisioner |
| ImagePullBackOff | Pod Events | image name, registry or credential |
| CrashLoopBackOff | `kubectl logs --previous`, describe | app error, command, over-strict liveness |
| Service unreachable | selectors, labels, EndpointSlice, readiness | no selected ready Pod |
| Ingress 404/503 | host/path, controller, Service, endpoints | unmatched rule or unavailable backend |
| HPA missing metric | `kubectl describe hpa`, Metrics Server, CPU request | metrics API absent or no request |

Specify the intended namespace and context. This table is a starting point: prove the cause from Events, logs and resource status.

## Check yourself

1. A Pod is healthy but its Service has no backends. Which selector, labels, EndpointSlice and readiness state do you inspect?
2. Why can a liveness check tied to an external database cause a restart loop?
3. Which resource runs a nightly finite task, and why should it be idempotent?
4. Why is a Secret alone insufficient protection for a credential?
5. How does a toleration differ from node affinity?

**Answers:** 1) Match selectors and labels, then readiness/endpoints; 2) an outage restarts otherwise healthy containers; 3) CronJob, because retries/overlaps can happen; 4) RBAC, encryption and credential lifecycle also matter; 5) toleration removes a taint barrier while affinity steers placement.

**Further reading:** [Kubernetes concepts](https://kubernetes.io/docs/concepts/), [workloads](https://kubernetes.io/docs/concepts/workloads/), [Services](https://kubernetes.io/docs/concepts/services-networking/service/), [security checklist](https://kubernetes.io/docs/concepts/security/security-checklist/), [HPA](https://kubernetes.io/docs/concepts/workloads/autoscaling/horizontal-pod-autoscale/).
