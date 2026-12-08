<div dir="rtl" align="right">

# فصل ۳: کار محدود، فضای پایدار و پادهای خاص

**کد مرجع:** `Module9/JobDemoConsoleApp`, `Module9/Yaml`, `Module10/Yaml`, `Module11/StatefulSets`, `Module11/DaemonSets`. **هدف:** برای هر نوع کار، کنترلر درست را انتخاب کنید و حدود پایداری داده را بفهمید.

**پیاده‌سازی مرتبط:** [Worker گزارش با Job، CronJob و PVC](../../examples/02-report-worker/README.fa.md).

## ۱. Job در برابر Deployment؛ Module9

`JobDemoConsoleApp/Program.cs` شروع را چاپ می‌کند، ده ثانیه صبر می‌کند و پایان را چاپ می‌کند. اگر آرگومان `simulateError` باشد، استثنا می‌دهد. اگر `JOB_COMPLETION_INDEX` وجود داشته باشد، شمارهٔ اجرای Indexed را چاپ می‌کند. Deployment تلاش می‌کند فرایند را دائماً زنده نگه دارد؛ Job برای کاری است که **باید تمام شود**. در `Yaml/Job.yaml`، `restartPolicy: Never` باعث می‌شود اجرای شکست‌خورده به‌صورت Pod ناموفق دیده شود و کنترلر Job طبق backoff دوباره تلاش کند. گزینه‌های کامنت‌شدهٔ `completions`, `parallelism`, `backoffLimit` و `ttlSecondsAfterFinished` را یکی‌یکی فعال کنید و اثرشان را در `kubectl get jobs,pods -n job-demo` ببینید. Indexed mode وقتی معنا دارد که کارها با index تقسیم شوند.

`Yaml/Cronjob.yaml` هر دقیقه Job می‌سازد، اما روی خود CronJob `metadata.namespace` ندارد؛ Namespace بالای فایل به‌تنهایی namespace اشیای بعدی را تعیین نمی‌کند. اگر با context پیش‌فرض اجرا کنید، CronJob ممکن است در `default` ساخته شود. با `kubectl get cronjob -A` تشخیص دهید و برای اصلاح `metadata.namespace: job-demo` بیفزایید یا هنگام apply `-n job-demo` بدهید. زمان‌بندی تکراری می‌تواند همپوشانی یا اجرای مجدد داشته باشد؛ عمل واقعی باید idempotent باشد. برای نمونه اگر Job ایمیل می‌فرستد، شناسهٔ یکتای عملیات مانع ارسال دوباره شود.

## ۲. PVC و volume؛ Module10

`PVC.yaml` درخواست `100Mi` با `ReadWriteOnce` و StorageClass `standard` دارد. `Busybox.yaml` این claim را به volume `storage` وصل و در `/data` mount می‌کند. دستور `sleep infinity` Pod را زنده نگه می‌دارد تا بتوانید داخلش فایل بسازید. مسیر را دنبال کنید: PVC → provisioner/volume → volume Pod → mountPath کانتینر. اگر StorageClass با نام `standard` نباشد، PVC در Pending می‌ماند و Pod هم نمی‌تواند بالا بیاید. `kubectl get storageclass,pv,pvc -A` و `kubectl describe pvc busybox-pvc -n storage-demo` را بخوانید.

`ReadWriteOnce` به معنی «فقط یک Pod» نیست؛ محدودیت دسترسی volume به گره مربوط است و رفتار دقیق به driver بستگی دارد. PVC داده را از عمر یک Pod جدا می‌کند، اما در برابر حذف volume، خرابی دیسک یا حذف خوشهٔ محلی backup نیست. [lab 4](../../labs/README.md) نمونهٔ مستقل با همین ایده است.

## ۳. StatefulSet و DaemonSet؛ Module11

`StatefulSetDemo.yaml` یک Service بدون ClusterIP (`clusterIP: None`) و StatefulSet سه‌نسخه‌ای دارد. Podها نام‌های مرتب و پایدار `nginx-0` تا `nginx-2` می‌گیرند. `volumeClaimTemplates` برای هر Pod claim جدا می‌سازد؛ یعنی بازآفرینی `nginx-1` می‌تواند volume خودش را دوباره mount کند. این رفتار با Deployment که Podهای قابل‌تعویض و بدون هویت پایدار می‌سازد فرق دارد. قبل از apply، وجود StorageClass `standard` را چک کنید و بعد `kubectl get pods,pvc -n statefulset-demo` را ببینید.

`DaemonSetDemo.yaml` یک Fluentd را روی هر گرهٔ واجد شرایط می‌خواهد. هدف شمار ثابت ۳ نیست؛ شمار از تعداد گره‌های واجد شرایط می‌آید. برای log collector یا عامل شبکه مناسب است. image نمونهٔ اصلی قدیمی و بیرونی است؛ وجود image و سازگاری آن را پیش از آزمایش بررسی کنید. نصب این فایل به‌تنهایی خط انتقال log به Elasticsearch را کامل نمی‌کند؛ فقط Podهای collector را تعریف می‌کند.

## تمرین تصمیم‌گیری

| مسئله | کنترلر | چرا |
|---|---|
| API همیشه پاسخ‌گو | Deployment | Podهای قابل‌جایگزینی با شمار مطلوب |
| گزارش یک‌باره | Job | پایان موفق کار مهم است |
| گزارش هر شب | CronJob | زمان‌بندی Jobها |
| پایگاه داده با شناسه و volume جدا | StatefulSet | هویت و claim پایدار هر replica |
| عامل روی هر Node | DaemonSet | پوشش گره‌ها |

**سؤال:** اگر Pod یک Job دو بار اجرا شود، آیا تضمین می‌شود فقط یک بار اثر بیرونی داشته باشد؟ **خیر.** برای اثرهایی مثل پرداخت یا پیام، شناسهٔ عملیات و منطق idempotent لازم است.

**منابع:** [Jobs](https://kubernetes.io/docs/concepts/workloads/controllers/job/)، [CronJobs](https://kubernetes.io/docs/concepts/workloads/controllers/cron-jobs/)، [persistent volumes](https://kubernetes.io/docs/concepts/storage/persistent-volumes/)، [StatefulSets](https://kubernetes.io/docs/concepts/workloads/controllers/statefulset/).

</div>
