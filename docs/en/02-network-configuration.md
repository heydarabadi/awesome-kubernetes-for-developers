# Chapter 2: one request through two APIs

**Source:** `Module6/HelloApi`, `Module6/NameApi`, `Module6/Yaml`, `Module7/Yaml*`, `Module7/TLS`, `Module8/HelloApi`, `Module8/Yaml`. **Goal:** trace a request and isolate DNS, label, port and configuration failures.

**Implementation:** [two APIs and a ConfigMap](../../examples/01-greetings/README.en.md).

## 1. Why two APIs? (Module6)

`NameApi/Program.cs` returns `Dan` at `GET /`. `HelloApi/Program.cs` calls `http://name-api.services-demo.svc.cluster.local` using `HttpClient`, then returns `Hello Dan`. This DNS name is `service.namespace.svc.cluster.local`. Inside the same namespace, `http://name-api` normally suffices. If NameApi is unavailable, `GetStringAsync` throws and HelloApi fails too; the sample has no explicit timeout, retry or fallback policy.

`Yaml/NameApi.yaml` contains both a Service and a Deployment. Service port 80 forwards to Pod target port 8080. `app: name-api` must match the Pod label. `Yaml/HelloApi.yaml` makes HelloApi a NodePort Service with node port 30000. Access from a kind host can require port mappings, so start with `kubectl -n services-demo port-forward service/hello-api 8080:80`. Apply the Namespace and both applications; HelloApi alone cannot produce a healthy answer.

Use `kubectl -n services-demo get pods,svc,endpointslice` plus logs of both apps. Correct DNS but empty endpoints means no ready Pod selected. Populated endpoints with an error points toward the application, actual port or next dependency.

## 2. Ingress and TLS (Module7)

`Yaml/HelloApi.yaml` routes host `my-domain.com`, path `/`, to Service `hello-api:80`. An Ingress is only a rule; an ingress-nginx controller must be installed. The supplied kind and controller files configure a particular local setup. DNS or a hosts entry must also lead clients to the ingress endpoint. The full route is browser → controller → HelloApi Service → HelloApi Pod → NameApi Service → NameApi Pod.

The TLS example's Ingress asks for Secret `my-tls-secret`, but `TLS/CreateCert.ps1` creates `mydomain-tls`. These names do not match. Align them and ensure the Secret exists in `services-demo`. The generated self-signed certificate is for learning; browsers will not trust it by default. Keep the private key out of Git. A real deployment needs trusted issuance, working DNS and renewal.

## 3. Externalized .NET configuration and a deliberate bug (Module8)

`HelloApi/Program.cs` reads `NameApiUri` from .NET configuration, so the same image can use different destinations. `Yaml/HelloApi.yaml` defines two Deployments. `env-example` imports ConfigMap keys as environment variables at container start. `volume-example` mounts `appsettings.json` via a ConfigMap and `subPath`; a subPath mount does not receive ordinary ConfigMap file refreshes. The Service selects only `version: env-example`.

The env ConfigMap points to `name-api.services-demo.svc.cluster.local`, while this module's NameApi runs in `configmap-demo`. This mismatch is **intentional**. If the earlier namespace still exists, the mistake may be hidden by connecting to the earlier service; on a clean cluster, DNS resolution likely fails. Change the DNS namespace to `configmap-demo` and restart the env Deployment, because an existing process does not acquire changed env variables. The volume example already points to the right namespace, but to route through it, change the Service selector to `version: volume-example`.

## 4. Where a Secret belongs

Module8 has no independent Secret example. Do not put credentials in its ConfigMap. A Secret can supply env or a mounted volume, but base64 in a manifest is encoding rather than encryption. A real cluster also needs restricted RBAC, encryption at rest, rotation and a safe delivery process that avoids committing live values.

## Questions

1. Which side uses `port: 80` and `targetPort: 8080`? **Answer:** the Service and then the Pod.
2. What does an incorrect Ingress host do? **Answer:** it misses the intended routing rule, often yielding a default 404.
3. Why does an env-based ConfigMap update not immediately repair a running Pod? **Answer:** the environment was read at process start.
4. Why is the TLS script insufficient as written? **Answer:** its Secret name differs from `tls.secretName`.

Read more: [Services](https://kubernetes.io/docs/concepts/services-networking/service/), [Ingress](https://kubernetes.io/docs/concepts/services-networking/ingress/), [ConfigMaps](https://kubernetes.io/docs/concepts/configuration/configmap/), [Secrets](https://kubernetes.io/docs/concepts/configuration/secret/).
