# Chapter 5: scaling, observability and cluster operations

**Source:** `Module17` through `Module20`. These samples involve external add-ons and services. Trace prerequisites before running installation scripts, and use only a disposable cluster with the intended context and adequate resources.

**Implementation:** [HPA on HelloApi](../../examples/03-policy/README.en.md).

## 1. HPA and Metrics Server (Module17)

`MetricsServerAndHPAs/Nginx.yaml` sets `requests.cpu: 100m`. `HPA.yaml` uses `autoscaling/v2`, one to ten replicas, and a target of 50% CPU utilization. A Pod using about 50m against a 100m request is near the target; this is **not** 50% of a whole Node. HPA needs a metrics API, usually served by Metrics Server. If `kubectl top pods` or `kubectl describe hpa -n hpa-demo` has no metrics, check that add-on and connectivity. The install script adds `--kubelet-insecure-tls` after installation; that weakens kubelet TLS verification and is an expedient local-lab setting, not a production default.

## 2. Prometheus and OpenTelemetry (Module17)

`PrometheusStack/values.yaml` configures `grafana.local` for Grafana ingress and enables the Prometheus remote-write receiver. The stack also needs an Ingress controller, hostname resolution and enough CPU/memory. In the .NET sample, `HelloApi/Program.cs` logs each call, increments `greetings-counter` and calls NameApi. `OTel.cs` adds service, environment and host resource attributes, then exports metrics, traces and logs via OTLP to the Collector. `NameApi/Program.cs` produces its own logs and traces. Verify end-to-end trace propagation in Jaeger; do not assume two independently emitted spans form one trace automatically.

`Collector.yaml` uses the custom type `OpenTelemetryCollector`, which the API recognizes only after its Operator is installed. It defines separate pipelines: traces to Jaeger, metrics to Prometheus remote-write, and logs to Loki/console. `OpenTelemetry/Install.ps1` adds Helm repositories, installs Loki/Jaeger, then the Operator and Collector. Exporter names and configuration such as `logging` and `loki` depend on Collector/Operator versions; inspect the installed versions and Collector logs. `Module17/all.ps1` says `Api/Yaml` while the source directory is `Apis/Yaml`, so that step points to a nonexistent path. Use the actual directory for manual study.

Diagnose in layers: did the application log a request? Did the Collector receive and export it? Did the backend index it? A metric is a numeric trend, a log an event, and a trace the path of a request.

## 3. Service mesh (Module18)

`InstallOsm.ps1` installs Open Service Mesh with `enablePermissiveTrafficPolicy=true` and bundled observability tools. `Yaml/HelloApi.yaml` contains an ordinary Ingress plus custom `IngressBackend`, allowing ingress-nginx traffic into the mesh backend. The custom object needs OSM's CRD and controller. Permissive mode demonstrates routing; it is not a strict security policy. A mesh adds proxies, traffic policy and operational complexity. Master the ordinary Service/Ingress path in chapter 2 first, and verify tool/version availability before running this example.

## 4. Cluster management (Module19)

`Rancher/SpinUpRancher.ps1` starts one Rancher container with `--privileged` and host ports 8080/8081. This is a local demo, not a durable or hardened deployment. `Rancher/Yaml` reuses HelloApi/NameApi on a managed cluster. Check the target cluster context before applying. The supplied source does not contain a provider-specific managed-cluster manifest; provider selection, costs and access are outside the example.

## 5. Certificates and Dashboard (Module20)

`LetsEncrypt/ClusterIssuer.yaml` defines an ACME staging issuer with an HTTP-01 solver. `Yaml/HelloApi.yaml` uses an issuer annotation and `tls.secretName` to request a certificate for `hello-api.com`. Public issuance needs DNS pointing at the cluster ingress and an externally reachable challenge. `install.ps1` itself says the local demo will not complete and the Certificate may remain Pending. Replace the sample email before real use; staging does not issue a production-trusted certificate.

`KubernetesDashboard/auth.yaml` binds `admin-user` to `cluster-admin`, granting **full cluster control**. It is suitable only for a consciously disposable demo. `install.ps1` pins a Dashboard version and creates a short-lived token; `proxy.ps1` opens a temporary localhost route. For real clusters use limited RBAC and check current official installation guidance. This source tree contains no dedicated code examples for kubectx, kubens, private-registry auth or jq, so this source-driven textbook does not claim to teach those through code.

## Capstone

Build your own small HelloApi/NameApi system with a correct ConfigMap, Deployment requests and readiness, internal Service and temporary port-forward. Then (1) break DNS and inspect app logs; (2) break a Service selector and inspect EndpointSlices; (3) remove the CPU request and explain HPA status. Record each YAML change and describe output. These failures distinguish application configuration, Service networking and autoscaling.

Read more: [HPA](https://kubernetes.io/docs/concepts/workloads/autoscaling/horizontal-pod-autoscale/), [observability](https://kubernetes.io/docs/concepts/cluster-administration/observability/), [cert-manager](https://cert-manager.io/docs/), [security checklist](https://kubernetes.io/docs/concepts/security/security-checklist/).
