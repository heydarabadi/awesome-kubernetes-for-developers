# Source findings | نکته‌های کد مرجع

This table makes the original source's teaching traps explicit. Paths are relative to the **parent course directory**, whose supplied code is not included in this repository. These are findings from reading the files, not a claim that every demo was run on a live cluster.

<div dir="rtl" align="right">

این جدول خطاها و وابستگی‌های قابل مشاهده در کد اصلی را روشن می‌کند. مسیرها نسبت به **پوشهٔ مادر** هستند. نتیجه‌ها از خواندن کد به دست آمده‌اند و به معنی اجرای زندهٔ همهٔ دموها نیستند.

</div>

<div dir="rtl" align="right">

| Source | Observation / مشاهده | Check or correction / بررسی یا اصلاح |
|---|---|---|
| `Module4/Kubectl/Contexts.ps1` | Reference-only script with placeholder context names / اسکریپت مرجع با نام‌های فرضی | Read commands; do not run as a whole / فرمان‌ها را بخوانید، کل فایل را اجرا نکنید |
| `Module5/Section4.../Yaml/Deployment.yaml` | Startup probe is commented out / startup probe غیرفعال است | Enable it deliberately before testing startup behavior / برای آزمایش فعالش کنید |
| `Module5/Section5.../Yaml/Deployment.yaml` | nginx containerPort says 8080, standard nginx normally listens on 80 / پورت توصیفی با پورت معمول nginx فرق دارد | Inspect actual listener; containerPort does not reconfigure nginx / پورت واقعی را بررسی کنید |
| `Module7/TLS/CreateCert.ps1` and `Yaml-TlsExample/HelloApi.yaml` | Secret created as `mydomain-tls`, Ingress requests `my-tls-secret` / نام‌ها ناهماهنگ‌اند | Use the same name in one namespace / نام یکسان در همان namespace |
| `Module8/Yaml/HelloApi.yaml` | Env ConfigMap points to `services-demo`, NameApi is in `configmap-demo` / DNS عمداً به namespace دیگری می‌رود | Correct DNS and restart env Deployment; compare with volume example / DNS را اصلاح و Pod را restart کنید |
| `Module9/Yaml/Cronjob.yaml` | CronJob has no namespace, despite Namespace object above / CronJob بی‌namespace است | Add `metadata.namespace` or use `-n job-demo` / namespace را صریح کنید |
| `Module10/Yaml/PVC.yaml`, `Module11/StatefulSets/...` | Require StorageClass `standard` / به کلاس `standard` نیاز دارند | `kubectl get storageclass`; Pending PVC signals provisioning issue / کلاس و وضعیت PVC را ببینید |
| `Module15/HelmDemo/Greetings/templates/HelloApi.yaml` | `helloApi.imageTag` is unused; HelloApi image tag is fixed at 1 / value بی‌اثر است | Compare `helm template` with changed value / خروجی رندر را مقایسه کنید |
| `Module16/RBAC/ServiceAccountsDemo/kubectl.yaml` | `serviceAccountName` is commented / حساب سرویس انتخاب نشده | Enable it to test the RoleBinding; keep permissions minimal / برای آزمایش فعالش کنید |
| `Module16/NetworkPolicies/Kind/KindCluster.yaml` | Default CNI disabled / شبکهٔ پیش‌فرض خاموش است | Install and verify Calico or another compatible CNI before traffic tests / CNI را نصب و تأیید کنید |
| `Module17/MetricsServerAndHPAs/InstallMetricsServer.ps1` | Adds `--kubelet-insecure-tls` / اعتبارسنجی TLS را ضعیف می‌کند | Treat as local-lab workaround, review TLS for real clusters / فقط در آزمایشگاه با آگاهی استفاده کنید |
| `Module17/all.ps1` | Uses `Api/Yaml`, actual directory is `Apis/Yaml` / مسیر اسکریپت اشتباه است | Use the existing `Apis/Yaml` directory / مسیر درست را بزنید |
| `Module17/OpenTelemetry/Collector.yaml`, `Module18/Yaml/HelloApi.yaml` | Require installed custom-resource definitions and compatible components / به CRD و مؤلفه‌های سازگار نیاز دارند | Install/check operator or mesh before applying / پیش‌نیازها را بررسی کنید |
| `Module20/KubernetesDashboard/auth.yaml` | Binds demo account to `cluster-admin` / مجوز کامل خوشه می‌دهد | Use only on disposable cluster; use least privilege elsewhere / بیرون از محیط آزمایشی محدود کنید |

</div>

For live diagnosis: check context, `kubectl describe`, Events, Pod logs and Service EndpointSlices. A successful `kubectl apply` only means the API accepted objects; it does not prove that the application works.

<div dir="rtl" align="right">

برای تشخیص زنده: context، `describe`، Event، log و EndpointSlice را ببینید. موفقیت `kubectl apply` فقط پذیرش شیء توسط API را نشان می‌دهد، نه درست‌کارکردن برنامه را.

</div>
