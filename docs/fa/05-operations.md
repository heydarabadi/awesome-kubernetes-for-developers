<div dir="rtl" align="right">

# فصل ۵: مقیاس، مشاهده‌پذیری و ادارهٔ خوشه

**کد مرجع:** `Module17` تا `Module20`. این بخش چند افزونه و سرویس بیرونی دارد. خواندن زنجیرهٔ وابستگی‌ها از اجرای شتاب‌زدهٔ اسکریپت‌های نصب مهم‌تر است. ابتدا یک خوشهٔ دورریختنی، context درست و منابع کافی داشته باشید.

**پیاده‌سازی مرتبط:** [HPA روی HelloApi](../../examples/03-policy/README.fa.md).

## ۱. HPA و Metrics Server؛ Module17

`MetricsServerAndHPAs/Nginx.yaml` برای nginx مقدار `requests.cpu: 100m` گذاشته است. `HPA.yaml` با `autoscaling/v2` بین یک تا ده replica و هدف CPU برابر ۵۰٪ request کار می‌کند. یعنی اگر متوسط مصرف ۵۰m برای پادی با request صد میلی‌هسته باشد، تقریباً در هدف است؛ این عدد ۵۰٪ کل ظرفیت Node نیست. HPA به API metric نیاز دارد و معمولاً Metrics Server آن را فراهم می‌کند. اگر `kubectl top pods` یا `kubectl describe hpa -n hpa-demo` metric ندهد، نبودن Metrics Server یا مشکل ارتباط را بررسی کنید. اسکریپت نمونه پس از نصب، `--kubelet-insecure-tls` می‌افزاید؛ این راه‌حل آزمایشگاهی اعتبارسنجی TLS kubelet را ضعیف می‌کند و نباید بی‌بررسی به محیط واقعی منتقل شود.

## ۲. Prometheus و OpenTelemetry؛ Module17

`PrometheusStack/values.yaml` برای Grafana میزبان `grafana.local` تنظیم و گیرندهٔ remote-write را در Prometheus فعال می‌کند. این فقط بخشی از نصب است؛ Ingress controller، DNS/hosts و منابع CPU/RAM لازم‌اند. در برنامهٔ .NET، `HelloApi/Program.cs` در هر درخواست log می‌نویسد، شمارندهٔ `greetings-counter` را یک واحد زیاد می‌کند و NameApi را صدا می‌زند. `OTel.cs` نام سرویس، محیط و host را به resource می‌افزاید و metric، trace و log را با OTLP به Collector می‌فرستد. `NameApi/Program.cs` نیز log و trace خودش را تولید می‌کند. اگر instrument کردن HttpClient یا context propagation درست نباشد، trace سراسری ممکن است ناقص باشد؛ آن را در Jaeger بررسی کنید.

`Collector.yaml` از kind سفارشی `OpenTelemetryCollector` استفاده می‌کند؛ تا Operator نصب نشده باشد Kubernetes این نوع را نمی‌شناسد. سه pipeline تعریف شده: trace به Jaeger، metric به Prometheus remote-write و log به Loki/console. `OpenTelemetry/Install.ps1` ابتدا Helm repo و سرویس‌های Loki/Jaeger را نصب می‌کند، سپس Operator و Collector را. نسخه و سازگاری exporterها، از جمله نام‌های `logging` و `loki`، به نسخهٔ Collector/Operator بستگی دارد؛ قبل از اجرا config نهایی و log Collector را بررسی کنید. در `Module17/all.ps1` مسیر `Api/Yaml` نوشته شده، ولی پوشهٔ موجود `Apis/Yaml` است؛ این script در آن مرحله به مسیر ناموجود می‌رود. برای اجرای دستی از مسیر واقعی استفاده کنید.

**سه پرسش عیب‌یابی:** آیا برنامه درخواست را ثبت کرده؟ `kubectl logs`. آیا Collector داده را دریافت/صادر کرده؟ log و وضعیت Collector. آیا backend داده را نمایه کرده؟ query در Prometheus/Loki/Jaeger. metric عدد تجمعی، log رویداد و trace مسیر درخواست را توضیح می‌دهند؛ یکی جای دیگری نیست.

## ۳. Service mesh؛ Module18

`InstallOsm.ps1` Open Service Mesh را با `enablePermissiveTrafficPolicy=true` و ابزارهای نمایش/پایش نصب می‌کند. `Yaml/HelloApi.yaml` علاوه بر Ingress عادی، شیء سفارشی `IngressBackend` دارد تا ترافیک ingress-nginx به backend mesh برسد؛ بدون CRD/کنترلر OSM، این YAML پذیرفته نمی‌شود. حالت permissive برای شروع نمایش رفتار است، نه یک سیاست امنیتی سخت‌گیر. سرویس‌مش لایهٔ جدیدی از proxy، policy و عیب‌یابی وارد می‌کند؛ برای درک آن ابتدا مسیر معمول Service/Ingress فصل ۲ را مسلط شوید. نسخهٔ ابزار و امکان نصب OSM را پیش از اجرای عملی بررسی کنید.

## ۴. مدیریت خوشه؛ Module19

`Rancher/SpinUpRancher.ps1` یک کانتینر Rancher را با `--privileged` و پورت‌های ۸۰۸۰/۸۰۸۱ روی میزبان اجرا می‌کند. این فرمان محیط آزمایشی تک‌کانتینری است؛ امنیت، پایداری داده و دسترسی شبکهٔ محیط واقعی را تأمین نمی‌کند. `Rancher/Yaml` دوباره زوج HelloApi/NameApi را برای خوشهٔ مدیریت‌شده به‌کار می‌برد. قبل از نصب برنامه، context خوشهٔ هدف را بررسی کنید. بخش «خوشهٔ مدیریت‌شده» در کد، manifest اختصاصی ارائه‌دهنده ندارد؛ انتخاب سرویس و هزینه/دسترسی بیرون از این نمونه‌هاست.

## ۵. گواهی و Dashboard؛ Module20

`LetsEncrypt/ClusterIssuer.yaml` یک ACME staging issuer با HTTP-01 solver تعریف می‌کند. `Yaml/HelloApi.yaml` با annotation و `tls.secretName` درخواست گواهی برای `hello-api.com` می‌سازد. برای صدور عمومی، دامنه باید به ورودی خوشه اشاره کند و challenge از اینترنت در دسترس باشد. خود `install.ps1` هم هشدار می‌دهد آزمایش محلی کامل نمی‌شود و Certificate احتمالاً Pending می‌ماند. ایمیل نمونهٔ داخل فایل را پیش از استفادهٔ واقعی عوض کنید؛ staging برای آزمایش است و گواهی مورداعتماد عمومیِ production نمی‌دهد.

`KubernetesDashboard/auth.yaml` حساب `admin-user` را به `cluster-admin` وصل می‌کند؛ این **دسترسی کامل خوشه** است. فقط برای خوشهٔ دورریختنی و با آگاهی از گسترهٔ دسترسی مناسب است. `install.ps1` نسخهٔ مشخص Dashboard را نصب و token کوتاه‌عمر تولید می‌کند؛ `proxy.ps1` مسیر موقت localhost فراهم می‌کند. در خوشهٔ واقعی، هویت و RBAC محدود تعریف کنید و نسخهٔ جاری/روش نصب رسمی را بررسی کنید. ابزارهای kubectx، kubens، registry secret و jq در فایل‌های این پوشه نمونهٔ مستقل ندارند؛ این کتاب دربارهٔ آن‌ها ادعای آموزش کدمحور نمی‌کند.

## پروژهٔ پایانی

یک HelloApi/NameApi کوچک خودتان بسازید: ConfigMap درست، Deployment با request و readiness، Service داخلی و دسترسی موقت port-forward. سپس (۱) نام DNS را خراب کنید و log را ببینید؛ (۲) selector Service را غلط کنید و EndpointSlice را ببینید؛ (۳) CPU request را بردارید و رفتار HPA را توضیح دهید. هر تغییر را با YAML و خروجی `describe` مستند کنید. این سه خرابی تفاوت «برنامه»، «شبکهٔ سرویس» و «کنترلر مقیاس» را روشن می‌کنند.

**منابع:** [HPA](https://kubernetes.io/docs/concepts/workloads/autoscaling/horizontal-pod-autoscale/)، [observability](https://kubernetes.io/docs/concepts/cluster-administration/observability/)، [cert-manager documentation](https://cert-manager.io/docs/)، [security checklist](https://kubernetes.io/docs/concepts/security/security-checklist/).

</div>
