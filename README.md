# Awesome Kubernetes for Developers | کوبرنتیز برای توسعه‌دهندگان

An original, bilingual, hands-on textbook built from the Kubernetes and .NET source examples in the local course directory. The supplied source is studied as reference; runnable manifests here are newly written. Course videos, archives, and supplied code are **not** part of this repository.

<div dir="rtl" align="right">

کتاب آموزشی تألیفی و دوزبانهٔ کوبرنتیز بر پایهٔ کدهای .NET، YAML و اسکریپت‌های موجود در پوشهٔ محلی دوره. کدهای اصلی مرجع مطالعه‌اند و مثال‌های این مخزن مستقل نوشته شده‌اند. فیلم‌ها و آرشیوهای دوره منتشر نمی‌شوند.

## شروع فارسی

- [کتاب فارسی](docs/fa/README.md): درس‌های کدمحور و تمرین هر فصل
- [نمونه‌های پیاده‌سازی](examples/README.md): برنامه‌ها و manifestهای قابل اجرا
- [مسیر سنجش یادگیری](docs/fa/learning-path.md): معیار عبور از هر مرحله

</div>

## Start here | شروع

1. [Persian textbook](docs/fa/README.md) — source-driven modules, examples and troubleshooting.
2. [English textbook](docs/en/README.md) — the same source-driven modules, examples and exercises.
3. [Hands-on labs / آزمایشگاه‌ها](labs/README.md) — commands, expected observations, cleanup and prerequisites.
4. [Glossary / واژه‌نامه](docs/glossary.md).
5. [Source findings / نکته‌های کد مرجع](docs/source-findings.md) — intentional faults, prerequisites and mismatches to investigate.
6. [Implementation examples / نمونه‌های پیاده‌سازی](examples/README.md) — real .NET code, Dockerfiles, Kubernetes manifests, overlays and policy.
7. [Learning checkpoints](docs/en/learning-path.md) / [Persian version](docs/fa/learning-path.md) — what to build and explain before moving on.

## Learning path | مسیر یادگیری

| Stage | Source modules | Goal |
|---|---:|---|
| Fundamentals and workloads | 4–5 | kubectl, Deployment, probes, resources, sidecars |
| Application networking | 6–8 | Two APIs, Services, Ingress, TLS, configuration |
| Batch and data | 9–11 | Jobs, CronJobs, PVCs, StatefulSets, DaemonSets |
| Scheduling and governance | 13–16 | Scheduling, CRDs, Kustomize, Helm, RBAC, policy |
| Operations | 17–20 | HPA, telemetry, mesh, management and certificates |

## Practice ladder | نردبان تمرین

Read a chapter, predict the output, render the YAML, run its linked example, then introduce one controlled failure and explain it using logs, Events and EndpointSlices. The [examples](examples/README.md) progress from a two-service application to a batch worker and optional policy/autoscaling. All source in `examples/` is original and included in this repository.

Use a disposable local `kind` cluster for the labs. Check your context before each command that changes cluster state: `kubectl config current-context`. In production, review security, storage and availability requirements before adapting these examples.

## Source and currency | منابع و به‌روز بودن

This is an original explanation of the **source files**, not a transcript. The source directory has modules 4–11 and 13–20; there is no Module12 directory in the provided materials. Where source examples deliberately contain broken configuration or rely on specific third-party versions, the lessons call that out. Features and commands can vary by cluster version and installed add-ons. Check the [Kubernetes concepts](https://kubernetes.io/docs/concepts/), [kubectl reference](https://kubernetes.io/docs/reference/kubectl/) and [security checklist](https://kubernetes.io/docs/concepts/security/security-checklist/) for your cluster version.

## Repository scope

Only this directory should be pushed. The parent directory contains the original course media and archives. `.gitignore` also excludes media and archives as a second safeguard.
