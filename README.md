# Awesome Kubernetes for Developers

<div dir="rtl" align="right">

راهنمای عملی کوبرنتیز برای توسعه‌دهندگان، با فصل‌های کدمحور و نمونه‌های مستقل .NET و YAML.

## شروع فارسی

۱. فصل‌ها را به‌ترتیب بخوانید و با پرسش‌های پایان فصل دانسته‌هایتان را بسنجید. [کتاب فارسی](docs/fa/README.md) · [مسیر سنجش یادگیری](docs/fa/learning-path.md)

۲. استقرار، Service، probe، Job و PVC را با manifestهای کوچک تمرین کنید. [آزمایشگاه‌ها](labs/README.md)

۳. نمونه‌های کامل را به‌ترتیب اجرا کنید. ابتدا مسیر درخواست بین دو API، سپس پردازش گزارش و در پایان دسترسی و مقیاس‌پذیری.

- [دو API با .NET و Kustomize](examples/01-greetings/README.fa.md)
- [Worker گزارش با Job، CronJob و PVC](examples/02-report-worker/README.fa.md)
- [RBAC، NetworkPolicy و HPA روی نمونهٔ دو API](examples/03-policy/README.fa.md)

برای مرور اصطلاحات و عیب‌یابی نمونه‌های مرجع از [واژه‌نامه](docs/glossary.md) و [یافته‌های کد مرجع](docs/source-findings.md) استفاده کنید.

</div>

## Start in English

1. Follow the source-driven chapters and check what you can explain at each stage. [English textbook](docs/en/README.md) · [Learning checkpoints](docs/en/learning-path.md)
2. Practice the Kubernetes objects one at a time. [Hands-on labs](labs/README.md)
3. Build and troubleshoot a complete example. [Two .NET APIs](examples/01-greetings/README.en.md) · [Report worker](examples/02-report-worker/README.en.md) · [Policy and autoscaling](examples/03-policy/README.en.md)

## Repository map

| Directory | Contents |
|---|---|
| [docs/fa](docs/fa/README.md) | Persian chapters and checkpoints |
| [docs/en](docs/en/README.md) | English chapters and checkpoints |
| [labs](labs/README.md) | Four small Kubernetes labs with expected results and cleanup steps |
| [examples](examples/README.md) | Three implementations with source code, container build files where needed, manifests and guides in both languages |

## First local check

With `kubectl` installed, render the small labs from the repository root. This command works without a running cluster.

```powershell
kubectl kustomize labs
```

For live exercises, use a local `kind` cluster and check the active context with `kubectl config current-context` before applying manifests. The [lab guide](labs/README.md) covers the prerequisites and execution order.

## Source references

The chapters refer to source modules 4–11 and 13–20 from the original course. Those paths are relative to the local course directory. This repository contains the original study notes, labs and implementations. For version-specific details, see the [Kubernetes concepts](https://kubernetes.io/docs/concepts/) and [kubectl reference](https://kubernetes.io/docs/reference/kubectl/).
