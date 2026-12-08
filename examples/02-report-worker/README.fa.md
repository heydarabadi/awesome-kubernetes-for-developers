<div dir="rtl" align="right">

# نمونهٔ ۲: Job، CronJob، PVC و اجرای تکرارپذیر

**ارجاع کد اصلی:** `Module9/JobDemoConsoleApp`, `Module9/Yaml`, `Module10/Yaml`, `Module11/StatefulSets`. برنامهٔ جدید `ReportWorker/Program.cs` یک گزارش متنی برای تاریخ مشخص می‌نویسد. این برنامه فرایند کوتاه‌عمر است، بنابراین Job مناسب آن است؛ Deployment تلاش می‌کرد پس از پایان، آن را دوباره راه‌اندازی کند.

## منطق کد

`REPORT_DATE` باید قالب `yyyy-MM-dd` داشته باشد؛ اگر تعیین نشود تاریخ UTC روز اجرا به کار می‌رود. `REPORT_OUTPUT_DIR` مسیر خروجی است. برنامه با `FileMode.CreateNew` فایل `report-<date>.txt` را می‌سازد. اگر فایلی با همان تاریخ وجود داشته باشد، پیام «Already exists» می‌دهد و بدون ساخت گزارش تکراری با کد صفر پایان می‌یابد. این یک نمونهٔ سادهٔ **idempotency روی یک volume مشترک** است. برای چند نویسنده روی ذخیره‌سازی توزیع‌شده یا عملیات حساس بیرونی، قفل/تراکنش و شناسهٔ یکتای قوی‌تر لازم است.

### آزمایش روی سیستم خودتان

از ریشهٔ مخزن:

<div dir="ltr" align="left">

```powershell
$env:REPORT_DATE='2026-01-01'
$env:REPORT_OUTPUT_DIR='examples/02-report-worker/reports'
dotnet run --project examples/02-report-worker/ReportWorker/ReportWorker.csproj
dotnet run --project examples/02-report-worker/ReportWorker/ReportWorker.csproj
Get-Content examples/02-report-worker/reports/report-2026-01-01.txt
```

</div>

بار اول `Created` و بار دوم `Already exists` انتظار می‌رود. پوشهٔ `reports/` در Git نادیده گرفته می‌شود. برای دیدن خطای ورودی، تاریخ نامعتبر بدهید و کد خروجی ۲ را مشاهده کنید.

## اجزای Kubernetes

`k8s/storage.yaml` یک PVC به نام `reports` با ظرفیت ۱۰۰Mi می‌خواهد. StorageClass پیش‌فرض لازم است؛ `kubectl get storageclass` را پیش از اجرا ببینید. `k8s/job.yaml` یک Job با `backoffLimit: 2` و تاریخ ثابت آموزشی می‌سازد. volume در `/data` mount می‌شود. `fsGroup: 1654` برای سازگاری نوشتن با کاربر غیرریشهٔ image .NET استفاده شده است، هرچند رفتار آن به driver ذخیره‌سازی بستگی دارد. `reader-job.yaml` بعد از پایان Job اصلی همان فایل را از PVC می‌خواند و به‌صورت جدا apply می‌شود. PVC پس از پایان Job می‌ماند؛ **backup نیست**.

`k8s/cronjob.yaml` هر روز ساعت ۰۲:۰۰ به وقت UTC اجرا می‌شود. `concurrencyPolicy: Forbid` همپوشانی Jobهای ساخته‌شده توسط همین CronJob را منع می‌کند، ولی جای منطق idempotent برنامه را نمی‌گیرد و مانع Job دستی جداگانه نمی‌شود. `timeZone` زمان‌بندی را صریح می‌کند. CronJob را فقط پس از درک Job یک‌باره فعال کنید.

### اجرای خوشه‌ای

Docker روشن و `kind-awesome-k8s` ساخته شده باشد؛ context را تأیید کنید:

<div dir="ltr" align="left">

```powershell
kubectl config current-context
kubectl get storageclass
docker build -f examples/02-report-worker/ReportWorker/Dockerfile -t learn/report-worker:1 .
kind load docker-image learn/report-worker:1 --name awesome-k8s
kubectl kustomize examples/02-report-worker/k8s
kubectl apply -k examples/02-report-worker/k8s
kubectl -n report-demo get pvc,job,pods
kubectl -n report-demo wait --for=condition=complete job/report-once --timeout=120s
kubectl -n report-demo logs job/report-once
kubectl apply -f examples/02-report-worker/k8s/reader-job.yaml
kubectl -n report-demo wait --for=condition=complete job/read-report --timeout=120s
kubectl -n report-demo logs job/read-report
```

</div>

خروجی reader باید `Report for 2026-01-01` داشته باشد. اگر PVC در Pending است، `kubectl -n report-demo describe pvc reports` را بخوانید؛ اگر Pod `Permission denied` داد، `fsGroup` و قابلیت driver را بررسی کنید. اگر image پیدا نشد، `kind load docker-image` و نام cluster را بررسی کنید.

**CronJob اختیاری:** `kubectl apply -f examples/02-report-worker/k8s/cronjob.yaml`، سپس `kubectl -n report-demo get cronjob,jobs`. برای آزمایش بدون انتظار تا ۰۲:۰۰، از روی CronJob یک Job دستی با نام تازه بسازید: `kubectl -n report-demo create job report-now --from=cronjob/daily-report`. این Job گزارش تاریخ UTC امروز را می‌سازد.

**پاک‌سازی:** فقط روی خوشهٔ دورریختنی `kubectl delete namespace report-demo` را اجرا کنید. این کار PVC و احتمالاً دادهٔ volume را نیز حذف می‌کند.

</div>
