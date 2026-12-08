# Implementation examples | نمونه‌های پیاده‌سازی

These are **new, publishable implementations** inspired by the concepts in the supplied source. The original course code is only a reference. Run from this repository root unless a step says otherwise. Do not apply to a shared cluster; inspect `kubectl config current-context` first.

<div dir="rtl" align="right">

این پروژه‌ها کدهای **جدید و مستقل** هستند که مفاهیم کد مرجع را به تمرین قابل اجرا تبدیل می‌کنند. فرمان‌ها از ریشهٔ همین مخزن اجرا می‌شوند. قبل از هر تغییر، context خوشه را بررسی کنید.

</div>

| Example | Related source | What is implemented | Prerequisites |
|---|---|---|---|
| [01 Greetings — فارسی](01-greetings/README.fa.md) / [English](01-greetings/README.en.md) | Module5–8, 15 | Two .NET APIs, Dockerfiles, ConfigMap, probes, Services, Kustomize dev/prod | .NET 8; Docker + kind for cluster |
| [02 Report worker — فارسی](02-report-worker/README.fa.md) / [English](02-report-worker/README.en.md) | Module9–11 | .NET console app, idempotent output, Job, CronJob, PVC and reader | .NET 8; default StorageClass for cluster |
| [03 Policy and HPA — فارسی](03-policy/README.fa.md) / [English](03-policy/README.en.md) | Module16–17 | ServiceAccount/Role, NetworkPolicy and CPU HPA on Greetings | Example 01; policy-capable CNI and Metrics Server for live behavior |

## Dependency order | ترتیب وابستگی

1. Example 01 runs by itself, locally or in a disposable `kind` cluster.
2. Example 02 runs independently; its Kubernetes version needs persistent storage.
3. Example 03 attaches to Example 01's **dev** namespace. RBAC can be checked without CNI/Metrics Server; live NetworkPolicy and HPA behavior need their respective add-ons.

To inspect manifests without a cluster: `kubectl kustomize examples/01-greetings/k8s/overlays/dev`, `kubectl kustomize examples/02-report-worker/k8s`, and `kubectl kustomize examples/03-policy/k8s`. Rendering proves syntax and transformations, not runtime health.

<div dir="rtl" align="right">

برای بررسی بدون خوشه، فرمان‌های `kubectl kustomize` بالا را اجرا کنید. رندر موفق به معنی اجرای موفق برنامه یا وجود افزونه‌ها نیست.

</div>
