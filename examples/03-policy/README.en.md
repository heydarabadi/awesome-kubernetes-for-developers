# Example 3: RBAC, network policy and HPA on the earlier app

**Related supplied source:** `Module16/RBAC`, `Module16/NetworkPolicies`, `Module17/MetricsServerAndHPAs`. This example attaches to the `greetings-dev` namespace from [Example 1](../01-greetings/README.en.md). It adds three independent behaviors rather than another application.

## 1. Kubernetes API permission: RBAC

`k8s/rbac.yaml` creates ServiceAccount `greetings-reader`, a Role permitting only `get/list/watch` on Pods, and a RoleBinding within `greetings-dev`. It does not permit deleting Pods or reading Secrets. The ServiceAccount is not attached to either application Pod; it is a separate identity for study. From a test account allowed to impersonate:

```powershell
kubectl apply -f examples/03-policy/k8s/rbac.yaml
kubectl auth can-i list pods -n greetings-dev --as=system:serviceaccount:greetings-dev:greetings-reader
kubectl auth can-i delete pods -n greetings-dev --as=system:serviceaccount:greetings-dev:greetings-reader
kubectl auth can-i list secrets -n greetings-dev --as=system:serviceaccount:greetings-dev:greetings-reader
```

Expected answers: `yes`, `no`, `no`. If impersonation itself is denied, your current account lacks that permission; do not confuse this with the Role result. The sample intentionally avoids cluster-wide binding.

## 2. Pod traffic: NetworkPolicy

`k8s/networkpolicy.yaml` selects `app: name-api` Pods for ingress isolation. It allows TCP 8080 only from `app: hello-api` Pods **in the same namespace**. It does not restrict egress, so HelloApi DNS and outbound traffic are unaffected. A compatible CNI must enforce NetworkPolicy; successful `kubectl apply` alone proves nothing about enforcement. Test a request from a temporary Pod with another label against the normal HelloApi-to-NameApi request. A default kind network may need a separate compatible CNI; verify before interpreting results.

## 3. Replica count: HPA

`k8s/hpa.yaml` targets `hello-api` with one to four replicas at 50% CPU utilization against its 50m CPU request. Resource metrics require Metrics Server. `kubectl -n greetings-dev describe hpa hello-api` explains status. Low traffic may not cause any scale-up; a live scale test needs sufficient load and healthy metrics. Keep generated load on a disposable cluster. Applying the dev overlay again with `replicas: 1` can compete with HPA ownership of desired replicas; define one owner for replicas in a real deployment.

## Apply and clean up

```powershell
kubectl config current-context
kubectl -n greetings-dev get deployment hello-api
kubectl kustomize examples/03-policy/k8s
kubectl apply -k examples/03-policy/k8s
kubectl -n greetings-dev get role,rolebinding,serviceaccount,networkpolicy,hpa
```

Remove only these add-ons with `kubectl delete -k examples/03-policy/k8s`; Example 1 remains. Without a capable CNI or Metrics Server, run RBAC alone and study rendered policy/HPA until those add-ons are ready.

## Check yourself

1. Why does RoleBinding not affect HTTP traffic? RBAC controls the **Kubernetes API**; NetworkPolicy controls Pod network traffic.
2. Why does an accepted policy not prove a connection was blocked? Enforcement depends on the CNI.
3. What is 50% CPU here? With a 50m request, roughly 25m per Pod, not half a node CPU.
