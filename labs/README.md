# Hands-on labs | آزمایشگاه‌های عملی

For complete .NET applications and advanced Kubernetes objects after these small labs, continue to the [implementation examples](../examples/README.md).

<div dir="rtl" align="right">

برای پروژه‌های کامل‌تر پس از این آزمایش‌های کوچک، [نمونه‌های پیاده‌سازی](../examples/README.md) را بخوانید.

</div>

Prerequisites: Docker daemon running, `kind`, `kubectl`, and a terminal. The YAML is intentionally small and self-contained. Run the commands from **this repository root**. On PowerShell, each line can be run separately.

For a local render and YAML parse without changing a cluster, run `kubectl kustomize labs`. This renders all four examples; apply the individual files in the order below when learning them.

<div dir="rtl" align="right">

پیش‌نیاز: Docker روشن، `kind` و `kubectl` نصب، و یک ترمینال. فرمان‌ها را از ریشهٔ همین مخزن اجرا کنید. خوشهٔ `kind` آزمایشی است؛ قبل از اجرای دستورات، context را بررسی کنید.

</div>

```powershell
kind create cluster --name awesome-k8s
kubectl config current-context # expected: kind-awesome-k8s
kubectl get nodes # expected: Ready
```

## 1. Deployment, Service, rollout

```powershell
kubectl apply -f labs/01-web.yaml
kubectl -n learn-k8s rollout status deployment/web
kubectl -n learn-k8s get deploy,pods,svc -o wide
kubectl -n learn-k8s port-forward service/web 8080:80
```

Open `http://localhost:8080` in another terminal/browser. `Service.port: 80` forwards to container port 80. The Service selects Pods with `app: web`; the Deployment creates those labels. Stop port-forward with Ctrl+C. Try `kubectl -n learn-k8s scale deployment/web --replicas=3` and see three Pods while the Service name stays the same.

<div dir="rtl" align="right">

مرورگر را روی `http://localhost:8080` باز کنید. selector سرویس باید با برچسب پادها یکسان باشد. تعداد پادها را به سه برسانید؛ آدرس سرویس ثابت می‌ماند. `port-forward` را با Ctrl+C متوقف کنید.

</div>

## 2. ConfigMap and Job

```powershell
kubectl apply -f labs/02-config-job.yaml
kubectl -n learn-k8s wait --for=condition=complete job/print-message --timeout=90s
kubectl -n learn-k8s logs job/print-message # expected: Hello from ConfigMap
```

The Job runs once to completion. The ConfigMap provides non-sensitive text as an environment variable. Updating a ConfigMap does not update an already-running container's environment; create a new Job to read the new value.

<div dir="rtl" align="right">

Job یک کار را تا پایان اجرا می‌کند. ConfigMap متن غیرمحرمانه را به‌صورت متغیر محیطی می‌دهد. تغییر ConfigMap متغیر محیطی کانتینرِ در حال اجرا را خودکار عوض نمی‌کند.

</div>

## 3. Probes and resources

```powershell
kubectl apply -f labs/03-probes.yaml
kubectl -n learn-k8s rollout status deployment/probed-web
kubectl -n learn-k8s describe pod -l app=probed-web
```

Readiness removes an unready Pod from Service endpoints; liveness restarts an unhealthy container; startup gives slow boot a separate grace window. CPU and memory requests guide scheduling; limits cap usage (memory overage can cause OOM kill). This example probes nginx's `/` on port 80.

<div dir="rtl" align="right">

readiness پاد آماده‌نبودۀ را از مسیر سرویس کنار می‌گذارد؛ liveness کانتینر ناسالم را دوباره راه می‌اندازد؛ startup برای آغاز کند فرصت جدا می‌دهد. request مبنای زمان‌بندی است و limit سقف مصرف.

</div>

## 4. PVC and data persistence

This lab needs a default StorageClass; check `kubectl get storageclass`. A `kind` cluster may not provide dynamic storage in every installation. If no default class exists, skip this lab or install a suitable local provisioner first.

```powershell
kubectl apply -f labs/04-storage.yaml
kubectl -n learn-k8s get pvc
kubectl -n learn-k8s wait --for=condition=complete job/write-data --timeout=90s
kubectl -n learn-k8s logs job/write-data
```

PVC storage outlives the writer Pod, but its actual durability depends on the provisioner and underlying disk. A local `kind` cluster is not a backup system.

<div dir="rtl" align="right">

PVC پس از پایان پاد می‌ماند، اما دوام واقعی داده به StorageClass و دیسک زیرین وابسته است. خوشهٔ محلی جای پشتیبان‌گیری نیست.

</div>

## Cleanup | پاک‌سازی

```powershell
kubectl delete namespace learn-k8s
kind delete cluster --name awesome-k8s
```

Deleting the namespace may remove its PVC and underlying lab data. Only do this on the disposable cluster you created above.
