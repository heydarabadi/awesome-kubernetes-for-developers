# Chapter 1: from kubectl to healthy Pods

**Source:** `Module4/Kubectl/*.ps1` and `Module5/Section1...`, `Section4...`, `Section5...`, `Section6...`. **Goal:** deploy declaratively and distinguish running, ready and healthy.

**Implementation:** [two APIs with Deployments, Services and probes](../../examples/01-greetings/README.en.md).

## 1. Context, namespace and imperative commands (Module4)

`Contexts.ps1` says at the top that it is reference only. `kubectl config get-contexts` lists targets; `current-context` identifies the active one. A context selects cluster, user and default namespace. `set-context --current --namespace=...` changes your kubeconfig, while `-n` scopes one command. Check before mutations; an otherwise correct command can affect the wrong cluster.

`ImperativeCommands.ps1` creates a namespace, a three-replica Deployment and a Service. `kubectl expose deployment my-website --port=80` uses the Deployment selector for the new Service. `rollout status` waits for the rollout; `port-forward service/my-website 8080:80` temporarily routes local port 8080 to Service port 80. The script does not set context. Its namespace deletion is commented out because deleting a namespace removes all resources inside it. Compare this quick workflow with the declarative [lab 1](../../labs/README.md).

## 2. Deployment and ReplicaSet (Module5/Section1)

In `Deployment.yaml`, `apiVersion` and `kind` select the API resource, `metadata.namespace` selects where it lives, and `replicas: 2` sets desired Pod count. `selector.matchLabels.app: nginx` must match `template.metadata.labels.app: nginx`. The Pod template supplies image and container details. `containerPort` documents the expected port; it does not by itself expose it or make an application listen there.

A Deployment creates a ReplicaSet for each Pod-template revision. An image change creates a new ReplicaSet and gradually replaces Pods. See `kubectl get deploy,rs,pods -n my-namespace`. Delete one Pod and the controller recreates it because desired replicas remain two. A rollout undo is useful only if the previous image and its dependencies still work; observe revision history and readiness before relying on it.

## 3. Probes and application code (Module5/Section4)

`MyApi/Program.cs` stores three fake-fault flags in process memory, initially false. `/liveness`, `/readiness` and `/startup` return success or a problem response based on those flags. `POST /faults` changes them. With multiple replicas, a POST reaching one Pod does not change the other Pod's memory. This makes the example useful for understanding load balancing.

`Yaml/Deployment.yaml` probes `/readiness` and `/liveness` on port 8080. Failed readiness removes that Pod from Service backends; repeated failed liveness restarts its container and resets the in-memory flags. The startup probe is commented out in the supplied YAML, so enable it to study startup behavior. Delay, period, timeout and thresholds determine probe timing. `SetFakeFaults.ps1` launches a temporary curl Pod and posts to `my-service`; check the Service and namespace first.

**Predict:** readiness fails while liveness succeeds: no restart, but traffic stops reaching that Pod. Liveness fails repeatedly: inspect restart count and probe Events.

## 4. Requests, limits and sidecars (Module5/Section5–6)

The resources example requests 250m CPU and 64Mi memory, and limits CPU to 500m and memory to 128Mi per container. 250m means a quarter of one CPU core. Scheduling uses requests; a CPU limit can throttle and memory beyond its limit can result in OOMKilled. The example says `containerPort: 8080`, while the standard nginx image normally listens on 80. That field does not reconfigure nginx, so probes and Services must use the actual listening port.

The sidecar example mounts one `emptyDir` volume into nginx and an Alpine `log-sidecar`. nginx writes access logs and the sidecar tails the file. `emptyDir` lasts only as long as the Pod. If the file does not yet exist, tail may exit and the sidecar can restart; inspect its own logs with `kubectl logs <pod> -c log-sidecar -n sidecar-demo`. A sidecar is useful for closely coupled helpers, not durable log storage.

## Check yourself

1. Why do two replicas not imply two nodes? **Answer:** replicas count Pods; scheduling is separate.
2. Service exists but has no ready destination. What do you inspect? **Answer:** selectors/labels, readiness and EndpointSlices.
3. Should an external database outage usually fail liveness? **Answer:** usually no; restarting a healthy process does not repair the database. Readiness may be appropriate.

Read more: [Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/), [probes](https://kubernetes.io/docs/concepts/configuration/liveness-readiness-startup-probes/), [resource management](https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/).
