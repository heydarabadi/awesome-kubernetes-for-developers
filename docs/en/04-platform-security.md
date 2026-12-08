# Chapter 4: scheduling, API extension, packaging and security

**Source:** `Module13` through `Module16`. Ask three questions while reading: where may a Pod run, which types exist in the API, and who or what may perform an action?

**Implementations:** [Kustomize overlays](../../examples/01-greetings/README.en.md) and [RBAC/NetworkPolicy](../../examples/03-policy/README.en.md).

## 1. Selecting nodes (Module13)

`NodeSelectionDemo.yaml` requires a node labeled `disk=ssd`. With no such node, its ten desired Pods stay Pending; `kubectl describe pod` shows scheduling failures. `NodeAffinityDemo.yaml` expresses the same rule with `requiredDuringSchedulingIgnoredDuringExecution`: required when scheduled, but removing the label later does not by itself evict an existing Pod. Affinity can also express preferences and more complex rules.

`NodeTolerationsDemo.yaml` permits a Pod to pass taint `region-only=uk:NoSchedule`. **Permission is not placement.** Combine toleration with a selector or affinity when location matters. `Examples.txt` includes taint/label, cordon, uncordon and drain commands. Cordon blocks new scheduling; drain evicts eligible Pods, and its `--delete-emptydir-data` allows loss of temporary data. Practice only on a disposable cluster with spare capacity. The three sample Deployments use the same broad `app: nginx` selector in one namespace; give each experiment unique labels when studying them together to keep observations unambiguous.

## 2. CRDs and Operators (Module14)

`Yaml/CRD.yaml` defines `Apple` in API group `fruit.com`, version `v1`, namespace scope. The CRD name is plural plus group: `apples.fruit.com`. `Yaml/Apple.yaml` creates an instance. A schema defines stored data, not behavior. An Operator adds a controller that watches Apples and acts on their specs. After installing in a disposable cluster, inspect `kubectl explain apple.spec` and `kubectl get apples -A`. Deleting a CRD also affects its instances; avoid doing this on a shared cluster.

## 3. One base, two environments (Module15/KustomizeDemo)

`base/kustomization.yaml` collects Namespace, HelloApi and NameApi. Dev and prod overlays set namespace, replica counts, Ingress hostname and generated ConfigMap content. Dev asks for one replica per API; prod asks for three. `configMapGenerator` builds `NameApiUri`; Kustomize normally adds a content hash to generated names and updates recognized references. Inspect what **this** source renders, from the parent directory:

```powershell
kubectl kustomize Module15/KustomizeDemo/dev
kubectl kustomize Module15/KustomizeDemo/prod
```

Compare final namespaces, replicas, hosts and ConfigMap names. In this source, the base Namespace becomes `kustomize-demo-dev` or `kustomize-demo-prod`; each overlay gets a distinct hash-suffixed ConfigMap name, and the Deployment reference is rewritten. Review rendered YAML before applying an overlay.

## 4. Charts and values (Module15/HelmDemo)

`Greetings/Chart.yaml` defines package metadata. `values.yaml` supplies defaults; `Values/values-dev.yaml` and `values-prod.yaml` override environment differences. Templates use `{{ .Values... }}`. The PowerShell scripts call `helm upgrade --install`, installing a missing release or upgrading an existing one. Inspect without installing:

```powershell
helm lint Module15/HelmDemo/Greetings
helm template greetings-dev Module15/HelmDemo/Greetings -f Module15/HelmDemo/Values/values-dev.yaml
```

`helloApi.imageTag` is set in values and scripts but HelloApi's image is hardcoded to `k8scourse/module8-hello-api:1`, so changing that value does nothing. NameApi's template **does** use `nameApi.imageTag`. Prove both by comparing render output. `helm lint` passed for the supplied chart. The WordPress demo is a separate external chart and has its own ingress and storage prerequisites.

## 5. Who is authorized? (Module16/RBAC)

`RoleAndBinding.yaml` gives user `bob` get/list/watch on Pods in `rbac-demo`. `ClusterRoleAndBinding.yaml` grants Pod and Service reading cluster-wide; a ClusterRoleBinding has much wider reach. `ServiceAccountsDemo/ServiceAccount.yaml` binds a Role to a ServiceAccount, but `kubectl.yaml` comments out `serviceAccountName: kubectl-pod`. The Pod therefore uses the namespace's default account and should not inherit the intended permission. `kubectl auth can-i list pods -n rbac-demo --as=bob` checks API authorization; how bob authenticates is a separate concern.

## 6. Which traffic is allowed? (Module16/NetworkPolicies)

HelloApi and NameApi run in separate namespaces. `deny-all` selects every Pod in NameApi's namespace and isolates ingress and egress. A second policy permits ingress to `app: name-api` only from `app: hello-api` Pods in namespace `netpol-demo-helloapi`. The namespace and Pod selectors in **one peer item** must both match. Policies are additive rather than ordered firewall rules. Enforcement requires a capable CNI. `Kind/KindCluster.yaml` disables default CNI; its creation script installs Calico. If Calico or another CNI is absent, Pods may have no networking at all. Verify CNI health first, then test allowed and blocked calls using the sample curl Pod in another namespace.

## Questions

1. Why does toleration not force a Pod onto a tainted node? **Answer:** it removes a barrier; the scheduler still has options.
2. Why is a CRD not an Operator? **Answer:** a CRD is an API type; an Operator supplies a reconciliation controller.
3. How do you know a Helm value is used? **Answer:** read templates and compare rendered output with two values.
4. Why is the sample ServiceAccount binding insufficient by itself? **Answer:** the Pod must select that ServiceAccount.

Read more: [Scheduling](https://kubernetes.io/docs/concepts/scheduling-eviction/), [custom resources](https://kubernetes.io/docs/concepts/extend-kubernetes/api-extension/custom-resources/), [Kustomize](https://kubernetes.io/docs/tasks/manage-kubernetes-objects/kustomization/), [RBAC](https://kubernetes.io/docs/reference/access-authn-authz/rbac/), [NetworkPolicy](https://kubernetes.io/docs/concepts/services-networking/network-policies/).
