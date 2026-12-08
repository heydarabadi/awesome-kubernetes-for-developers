<div dir="rtl" align="right">

# کتاب فارسی: کوبرنتیز از روی کد

این کتاب را از **فایل‌های مرجع** بخوانید، نه از ترتیب ویدئو. کنار هر درس، فایل مربوط را در پوشهٔ اصلی دوره باز کنید. چون این مخزن به‌تنهایی قابل انتشار است، کد اصلی را کپی نکرده‌ایم؛ مسیرهایی مثل `Module6/HelloApi/Program.cs` نسبت به **پوشهٔ مادر** این مخزن هستند. آزمایشگاه‌های مستقل در `labs/` داخل همین مخزن قرار دارند.

## روش مطالعه

1. اول سؤال درس را بخوانید، سپس فایل‌های مرجع را باز کنید و مقدارهای `namespace`، label، port و image را روی کاغذ دنبال کنید.
2. پیش از هر اجرای واقعی، `kubectl config current-context` و `kubectl get nodes` را بررسی کنید. اسکریپت‌های اصلی ممکن است خوشه را حذف یا افزونهٔ بیرونی نصب کنند؛ آن‌ها را کورکورانه اجرا نکنید.
3. فرمان‌های خواندنی مانند `kubectl get`, `describe`, `logs` و خروجی `helm template`/`kubectl kustomize` را اجرا کنید. نتیجهٔ مورد انتظار را با توضیح درس مقایسه کنید.
4. تمرین‌های [labs](../../labs/README.md) را روی خوشهٔ دورریختنی اجرا کنید. در پایان پرسش‌های هر فصل را بدون نگاه به پاسخ جواب دهید.
5. [پیاده‌سازی‌های مستقل](../../examples/README.md) را بسازید و اجرا کنید: دو API، Worker گزارش و سیاست/مقیاس‌پذیری. هرکدام کد واقعی، manifest و آزمایش خرابی دارند.

## فصل‌ها

| فصل | کد مرجع | آنچه یاد می‌گیرید |
|---|---|---|
| [۱. از kubectl تا Pod سالم](01-foundations-workloads.md) | Module4–5 | context، Deployment، rollout، probe، resource و sidecar |
| [۲. دو API و مسیر درخواست](02-network-configuration.md) | Module6–8 | Service، Ingress، TLS، ConfigMap و Secret |
| [۳. کارهای محدود و داده](03-batch-storage.md) | Module9–11 | Job، CronJob، PVC، StatefulSet و DaemonSet |
| [۴. زمان‌بندی، بسته‌بندی و امنیت](04-platform-security.md) | Module13–16 | taint، CRD، Kustomize، Helm، RBAC، NetworkPolicy |
| [۵. اداره و مشاهده‌پذیری](05-operations.md) | Module17–20 | HPA، Prometheus، OTel، mesh، Rancher، cert-manager |

**پیش‌نیاز مفهومی:** کانتینر، image، پورت HTTP، JSON/YAML و یک برنامهٔ سادهٔ .NET. **نقشهٔ ذهنی:** درخواست کاربر → Ingress (در صورت وجود) → Service → Pod → برنامه؛ و در سمت کنترل، manifest → API server → controller/scheduler → kubelet. نام Service پایدار است، اما Pod می‌تواند جابه‌جا شود.

برای اینکه بدانید چه زمانی هر فصل را فهمیده‌اید، [مسیر سنجش یادگیری](learning-path.md) را کنار فصل‌ها باز نگه دارید.

## مرزهای این منبع

در فایل‌های اصلی پوشهٔ Module12 وجود ندارد. برخی نمونه‌ها عمداً خطا دارند، برخی به imageهای `k8scourse/*`، افزونه‌ها، DNS و registry خارجی نیاز دارند. هر جا اجرا ممکن نیست، روی خواندن خروجی، پیش‌نیاز و نشانهٔ خطا تمرکز کرده‌ایم. **اثبات اجرای زنده** فقط با خوشه و وابستگی‌های نصب‌شده ممکن است.

منابع تکمیلی: [مفاهیم Kubernetes](https://kubernetes.io/docs/concepts/)، [مرجع kubectl](https://kubernetes.io/docs/reference/kubectl/)، [امنیت](https://kubernetes.io/docs/concepts/security/security-checklist/).

</div>
