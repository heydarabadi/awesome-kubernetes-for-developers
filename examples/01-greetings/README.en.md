# Example 1: two real APIs and a request path

**Related supplied source:** `Module6/HelloApi`, `Module6/NameApi`, `Module8/HelloApi`, `Module15/KustomizeDemo`. This independent implementation uses two .NET 8 applications with explicit configuration.

## Architecture and code

```text
client -> port-forward -> hello-api Service:80 -> HelloApi Pod:8080
                                         -> name-api Service:8080 -> NameApi Pod:8080
```

`NameApi/Program.cs` returns JSON such as `{"name":"Ada"}` at `/`. `HelloApi/Program.cs` uses `IHttpClientFactory` and returns `{"message":"Hello, Ada!","pod":"..."}`. The NameApi address comes from .NET key `NameApi:BaseUrl`; Kubernetes supplies it as environment variable `NameApi__BaseUrl` from a ConfigMap. Compare the C# configuration read with `k8s/base/hello-api.yaml`: double underscores in environment variable names map to `:` in .NET configuration.

Both APIs expose `/live` and `/ready`. Here they check only the local process. If NameApi is down, HelloApi can remain Ready while `/` returns 502. That difference is intentional: a probe guarantees only what it checks. The upstream call has a three-second timeout and network failures become 502. Design retries, circuit breaking and readiness semantics for each real application rather than assuming these simple checks are universal.

## Run locally without Kubernetes

Terminal 1:

```powershell
$env:ASPNETCORE_URLS='http://localhost:5001'
dotnet run --project examples/01-greetings/NameApi/NameApi.csproj --no-launch-profile
```

Terminal 2:

```powershell
$env:ASPNETCORE_URLS='http://localhost:5000'
dotnet run --project examples/01-greetings/HelloApi/HelloApi.csproj --no-launch-profile
```

Terminal 3: `curl.exe http://localhost:5000/` should include `Hello, Ada!`. Stop each process with Ctrl+C. If those ports are occupied, change the URLs and `NameApi__BaseUrl` together.

## Run in a disposable cluster

Start the Docker daemon. Create a test cluster, or skip the first line if `kind-awesome-k8s` already exists. From the **repository root**:

```powershell
kind create cluster --name awesome-k8s
kubectl config current-context                 # kind-awesome-k8s
docker build -f examples/01-greetings/NameApi/Dockerfile -t learn/name-api:1 .
docker build -f examples/01-greetings/HelloApi/Dockerfile -t learn/hello-api:1 .
kind load docker-image learn/name-api:1 learn/hello-api:1 --name awesome-k8s
kubectl kustomize examples/01-greetings/k8s/overlays/dev
kubectl apply -k examples/01-greetings/k8s/overlays/dev
kubectl -n greetings-dev rollout status deployment/name-api
kubectl -n greetings-dev rollout status deployment/hello-api
kubectl -n greetings-dev get pods,svc,endpointslice
kubectl -n greetings-dev port-forward service/hello-api 8080:80
```

In another terminal, `curl.exe http://localhost:8080/` should return a greeting. Service selectors find Pods by labels; `targetPort: http` resolves the named container port 8080. `imagePullPolicy: IfNotPresent` lets kind use loaded images. A new build with the same tag does not change an already-running Pod; change the tag or restart the rollout.

## Dev versus prod overlays

`k8s/base` contains common resources. Dev uses namespace `greetings-dev` and one replica per API. Prod uses `greetings-prod`, three HelloApi replicas, two NameApi replicas and `minReadySeconds: 5` for HelloApi. Compare rendered YAML with `kubectl kustomize examples/01-greetings/k8s/overlays/dev` and the same command for `prod`. "Prod" is only an overlay name here; these manifests alone do not provide production TLS, backup or complete security. The short DNS name `name-api` resolves within each overlay's namespace.

## Controlled failures

1. Run `kubectl -n greetings-dev scale deployment/name-api --replicas=0`. HelloApi `/` should return 502, while `/ready` remains 200. Inspect `kubectl -n greetings-dev logs deployment/hello-api`; restore `--replicas=1`.
2. Change a Service selector to a wrong label in a test copy. Its EndpointSlice will have no ready backend. Reapply the correct manifest.
3. Break the ConfigMap NameApi address. After repairing it, run `kubectl -n greetings-dev rollout restart deployment/hello-api`, because a running Pod's environment does not refresh.

**Cleanup:** stop port-forward with Ctrl+C. On your disposable cluster only, `kubectl delete namespace greetings-dev` removes all resources in that namespace.
