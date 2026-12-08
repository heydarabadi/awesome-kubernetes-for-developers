# Awesome Kubernetes for Developers | کوبرنتیز برای توسعه‌دهندگان

An original, bilingual, hands-on companion to a 58-part Kubernetes developer course. The documents explain the concepts in the course order; the runnable manifests here are newly written. Course videos, archives, and supplied code are **not** part of this repository.

راهنمای تألیفی و دوزبانهٔ کوبرنتیز، مطابق ترتیب ۵۸ بخش دوره. متن‌ها و مثال‌های این پوشه مستقل نوشته شده‌اند. فیلم‌ها، فایل‌های فشرده و کد همراه دوره در این مخزن قرار نمی‌گیرند.

## Start here | شروع

1. [راهنمای کامل فارسی](docs/fa/guide.md) — توضیح هر ۵۸ بخش، مثال‌های شفاف، پرسش‌های مرور و مسیر تمرین.
2. [Complete English guide](docs/en/guide.md) — matching course map, conceptual explanations, exercises and checks.
3. [Hands-on labs / آزمایشگاه‌ها](labs/README.md) — commands, expected observations, cleanup and prerequisites.
4. [Glossary / واژه‌نامه](docs/glossary.md).

## Learning path | مسیر یادگیری

| Stage | Videos | Goal |
|---|---:|---|
| Fundamentals | 1–13 | Understand a cluster, tools and kubeconfig |
| Workloads | 14–19 | Deploy, update and health-check Pods |
| Networking and config | 20–28 | Expose and configure applications |
| Data and scheduling | 29–35 | Run tasks and stateful workloads |
| Extensibility and security | 36–43 | Customize, package and protect workloads |
| Operations | 44–58 | Scale, observe and manage clusters |

Use a disposable local `kind` cluster for the labs. Check your context before each command that changes cluster state: `kubectl config current-context`. In production, review security, storage and availability requirements before adapting these examples.

## Source and currency | منابع و به‌روز بودن

These are study notes, not a transcript. They were checked against the [Kubernetes concepts](https://kubernetes.io/docs/concepts/), [kubectl reference](https://kubernetes.io/docs/reference/kubectl/) and [Kubernetes security checklist](https://kubernetes.io/docs/concepts/security/security-checklist/) in December 2026. Features and commands can vary by cluster version and installed add-ons. The original course materials remain with their respective rights holders.

## Repository scope

Only this directory should be pushed. The parent directory contains the original course media and archives. `.gitignore` also excludes media and archives as a second safeguard.
