# راهنمای گام‌به‌گام کوبرنتیز برای توسعه‌دهندگان

این متن، یادداشت آموزشیِ مستقل بر اساس ترتیب ۵۸ عنوان دوره است، نه پیاده‌سازی لفظ‌به‌لفظ ویدئوها. هر بخش بگوید «چه چیزی»، «چرا» و «چطور بررسی کنم». برای اجرای عملی از [آزمایشگاه‌ها](../../labs/README.md) شروع کنید. فرض: با کانتینر و خط فرمان آشنا هستید؛ اگر نه، ابتدا ساخت image، پورت و volume در Docker را تمرین کنید.

## ۱. شروع و ابزارها (ویدئوهای ۱ تا ۱۳)

1. **خوش‌آمدگویی:** خروجی مطلوب، توانایی استقرار، عیب‌یابی و ایمن‌سازی یک برنامه است. صرف حفظ فرمان‌ها کافی نیست؛ هر منبع را از مسیر «وضعیت مطلوب → کنترلر → وضعیت واقعی» ببینید.
2. **در این دوره چه می‌آموزید:** مسیر از Pod و Deployment به شبکه، ذخیره‌سازی، امنیت و مشاهده‌پذیری می‌رسد. هر مرحله را روی خوشهٔ آزمایشی تکرار کنید.
3. **مخاطب و پیش‌نیازها:** مفهوم image/container، HTTP، YAML و ترمینال لازم است. `kubectl` با API حرف می‌زند؛ Docker image را می‌سازد و لزوماً موتور اجرای مستقیم خوشه نیست.
4. **کوبرنتیز چیست؟** ارکستراتور کانتینرهاست: شما می‌گویید چند نمونه و با چه پیکربندی می‌خواهید، کنترلرها برای حفظ آن تلاش می‌کنند. «خودترمیمی» به معنی بازیابی خودکار دادهٔ پاک‌شده نیست.
5. **معرفی معماری:** API server درگاه کنترل، etcd پایگاه وضعیت، scheduler انتخاب‌گر گره و kubelet عامل اجرای پاد روی گره است. مثال: ساخت Deployment در API ثبت می‌شود، سپس کنترلر ReplicaSet و Pod می‌سازد.
6. **دموی مقدماتی:** هنگام دیدن دمو مسیر `Deployment → ReplicaSet → Pod → Service` را دنبال کنید. برای هر شیء `kubectl describe` و برای رخدادها `kubectl get events` را امتحان کنید.
7. **Docker Desktop و Minikube:** هر دو خوشهٔ محلی می‌دهند. تفاوت تنظیمات شبکه و StorageClass را بررسی کنید؛ موفقیت یک manifest روی لپ‌تاپ به معنای رفتار یکسان در ابر نیست.
8. **KinD:** خوشه‌ای با گره‌های کانتینری برای تمرین سریع است. `kind create cluster --name awesome-k8s` و سپس `kubectl get nodes`؛ پیش از حذف، نام خوشه را چک کنید.
9. **احراز هویت و kubeconfig:** فایل kubeconfig اطلاعات cluster، user و context را نگه می‌دارد. `kubectl config current-context` را قبل از تغییرات بزنید؛ kubeconfig ممکن است دسترسی حساس داشته باشد و نباید commit شود.
10. **kubectl، فرمان دستوری و context:** `kubectl create` برای آزمایش سریع است، manifest با `apply` وضعیت مطلوب را قابل بازبینی می‌کند. `kubectl config get-contexts` و `kubectl -n learn-k8s get pods` محدودهٔ فرمان را روشن می‌کنند.
11. **K9s:** رابط ترمینالی برای دیدن منابع، رخداد و log است. همان مجوزهای kubeconfig را مصرف می‌کند؛ پیش از حذف یا ویرایش منبع context را ببینید.
12. **Lens/OpenLens:** رابط گرافیکی برای مرور خوشه است؛ قابلیت‌های دقیق نسخه‌ها ممکن است فرق کند. برای فهم عیب‌یابی، فرمان معادل kubectl را هم یاد بگیرید.
13. **VS Code و IDE:** تکمیل YAML و دیدن schema خطاهای تایپی را کم می‌کند. پذیرش API به نسخهٔ خوشه و CRDهای نصب‌شده بستگی دارد؛ اعتبار نهایی با API server است.

## ۲. اجرای برنامه (۱۴ تا ۱۹)

14. **اولین Deployment اعلانی:** `spec.replicas` شمار پادها، `selector.matchLabels` معیار مالکیت و `template` الگوی پاد است. selector باید با label در template منطبق باشد؛ [lab 1](../../labs/README.md) را اجرا کنید.
15. **ReplicaSet:** Deployment آن را برای نگه‌داشتن شمار پادها می‌سازد. اگر یک Pod را پاک کنید، کنترلر جایگزین می‌سازد؛ تغییر مستقیم ReplicaSet تحت مدیریت Deployment معمولاً پایدار نمی‌ماند.
16. **به‌روزرسانی چرخشی:** تغییر image در Pod template نسخهٔ تازهٔ ReplicaSet می‌سازد. `kubectl rollout status deployment/web` نتیجه را نشان می‌دهد؛ readiness مناسب مانع ورود زودهنگام پاد جدید به سرویس می‌شود.
17. **readiness، liveness، startup:** اولی دریافت ترافیک را کنترل می‌کند، دومی راه‌اندازی دوبارهٔ کانتینر ناسالم را، سومی به شروع کند مهلت می‌دهد. liveness را به وابستگی خارجی شکننده گره نزنید تا خرابی آن موجب چرخهٔ restart نشود؛ [lab 3](../../labs/README.md).
18. **request و limit:** scheduler از request برای جا دادن پاد استفاده می‌کند. CPU limit می‌تواند throttling و عبور از memory limit می‌تواند OOMKilled بدهد. در فایل نمونهٔ دوره بعضی `resources:`ها خالی‌اند؛ برای تمرین از manifest کامل این مخزن استفاده کنید.
19. **sidecar:** کانتینر کمکی در همان Pod، شبکه و volume مشترک دارد؛ مثلاً پردازش فایل log کنار برنامه. چون چرخهٔ عمر مشترک است، تنها برای وابستگی واقعاً نزدیک مناسب است.

## ۳. شبکه، ورودی و پیکربندی (۲۰ تا ۲۸)

20. **انواع Service:** ClusterIP فقط داخل خوشه، NodePort روی پورت گره، LoadBalancer با یکپارچه‌سازی زیرساخت. `port` پورت Service و `targetPort` پورت Pod است؛ در نمونهٔ اصلی Module6، ۸۰ به ۸۰۸۰ می‌رود.
21. **دموی Service:** با `kubectl get endpointslice -n learn-k8s` مقصدهای انتخاب‌شده را ببینید. اگر خالی است، label پاد و selector سرویس را مقایسه کنید؛ [lab 1](../../labs/README.md).
22. **Service زیر پوسته:** نام DNS به Service می‌رسد و پیاده‌سازی شبکه ترافیک را به پادهای آماده می‌فرستد. IP پاد موقتی است؛ وابستگی برنامه را به نام Service بسازید.
23. **Ingress:** قواعد HTTP(S) برای host/path به Service اشاره می‌کنند؛ خودِ شیء Ingress بدون controller ترافیک را جابه‌جا نمی‌کند. نمونهٔ Module7 مسیر `/` دامنه را به Service `hello-api` روی پورت ۸۰ می‌برد.
24. **دموی Ingress:** زنجیرهٔ `client → ingress controller → Service → Pod` را بررسی کنید. اگر 404 می‌بینید، host/path؛ اگر 503 می‌بینید، endpoints و readiness را بررسی کنید.
25. **TLS:** گواهی برای hostname در لبهٔ ورودی استفاده می‌شود. نام DNS، secret گواهی و تنظیم controller باید همخوان باشند. TLS ورودی الزاماً ترافیک داخل خوشه را رمزگذاری نمی‌کند.
26. **توسعهٔ محلی بهتر:** `kubectl port-forward service/web 8080:80` برای آزمایش سریع است، نه مسیر دسترسی تولیدی. برای چرخهٔ سریع‌تر، build/deploy را اسکریپت کنید و context را قفل‌ذهنی نگه دارید.
27. **ConfigMap:** تنظیمات غیرمحرمانه را از image جدا می‌کند. `envFrom` کلیدها را هنگام شروع کانتینر به env می‌برد؛ volume فایل می‌دهد و رفتار تازه‌سازی آن با env فرق دارد. نمونهٔ Module8 هر دو روش را نشان می‌دهد؛ [lab 2](../../labs/README.md).
28. **Secret:** برای دادهٔ حساس است، اما base64 به‌تنهایی رمزنگاری نیست. مجوز RBAC را محدود و رمزنگاری داده در حالت سکون را در خوشهٔ واقعی تنظیم کنید؛ secret واقعی را داخل Git نگذارید.

## ۴. کارهای پس‌زمینه، داده و زمان‌بندی (۲۹ تا ۳۵)

29. **Job و CronJob:** Job کار محدود را تا موفقیت یا رسیدن به حد retry اجرا می‌کند؛ CronJob طبق زمان‌بندی Job می‌سازد. برای کار حساس به تکرار، idempotency لازم است. نمونهٔ Module9 هر دقیقه اجرا می‌شود و namespace در خود CronJob مشخص نشده است؛ [lab 2](../../labs/README.md).
30. **Storage:** volume موقت با حذف Pod از دست می‌رود؛ PV ظرفیت ذخیره‌سازی و PVC درخواست آن است. StorageClass شیوهٔ تأمین را تعیین می‌کند. نمونهٔ Module10 کلاس `standard` می‌خواهد که شاید روی خوشهٔ شما نباشد؛ [lab 4](../../labs/README.md).
31. **StatefulSet:** شناسهٔ پایدار مانند `nginx-0` و volumeClaimTemplate برای هر replica جدا می‌دهد. نمونهٔ Module11 با Service بدون clusterIP نام DNS پایدار می‌سازد؛ پایداری داده همچنان به storage backend وابسته است.
32. **DaemonSet:** برای اجرای یک Pod روی هر گرهٔ واجد شرایط است، مثلاً log collector. افزودن گره معمولاً یک نمونهٔ دیگر می‌آورد؛ برای API معمولی از Deployment استفاده کنید.
33. **مرور معماری:** API server، scheduler، controller manager، kubelet، runtime و افزونهٔ شبکه را در یک درخواست دنبال کنید. خطای Pending معمولاً از scheduling/storage و خطای CrashLoopBackOff از اجرای کانتینر سرنخ می‌دهد.
34. **taint و toleration:** taint روی Node از پذیرش پادهای بی‌اجازه جلوگیری می‌کند؛ toleration فقط اجازهٔ بررسی می‌دهد و تضمین placement نیست. برای الزام مکان از nodeSelector یا affinity استفاده کنید؛ نمونهٔ Module13 شرط `disk=ssd` دارد.
35. **cordon و drain:** cordon زمان‌بندی جدید را می‌بندد؛ drain پادهای قابل تخلیه را با درنظرگرفتن محدودیت‌ها جابه‌جا می‌کند. روی خوشهٔ آزمایشی چندگره‌ای تمرین کنید و ظرفیت، PodDisruptionBudget و دادهٔ محلی را قبل از اجرای واقعی بسنجید.

## ۵. توسعهٔ API، بسته‌بندی و امنیت (۳۶ تا ۴۳)

36. **مرور توسعه‌پذیری:** ابتدا با منابع داخلی مسئله را حل کنید؛ اگر مدل دامنهٔ جدید لازم است، CRD و controller را بررسی کنید.
37. **CRD:** نوع منبع جدید به API می‌افزاید. نمونهٔ Module14 نوع `Apple` را تعریف می‌کند؛ صرف ثبت Apple هیچ برنامه‌ای را اجرا نمی‌کند.
38. **Operator:** کنترلری است که منابع سفارشی را می‌خواند و وضعیت واقعی را با منطق دامنه تطبیق می‌دهد؛ مثلاً مدیریت replica و backup پایگاه داده. CRD بدون چنین کنترلری بیشتر محل ذخیرهٔ دادهٔ ساختاریافته است.
39. **مرور بسته‌بندی:** چند محیط را با تغییرهای کوچک نگه دارید؛ از کپی‌کردن فایل‌های متعدد که به‌مرور واگرا می‌شوند دوری کنید.
40. **Kustomize:** روی base، patch و overlay اعمال می‌کند؛ `kubectl kustomize <dir>` خروجی نهایی را قبل از apply نشان می‌دهد. برای تغییر namespace، image یا replica بین محیط‌ها مناسب است.
41. **Helm:** chart قالب منابع و values پیکربندی آن است. پیش از نصب `helm template` و `helm lint` را اجرا کنید؛ chart شخص ثالث را مثل کد اجرایی بررسی کنید.
42. **RBAC:** Role مجوز را در namespace و ClusterRole در سطح خوشه تعریف می‌کند؛ Binding آن را به User/Group/ServiceAccount وصل می‌کند. نمونهٔ Module16 به bob فقط get/list/watch روی Pod می‌دهد؛ `kubectl auth can-i` را برای بررسی به‌کار ببرید.
43. **NetworkPolicy:** ورودی/خروجی پادها را محدود می‌کند، اگر CNI از آن پشتیبانی کند. policy با انتخاب پادها کار می‌کند؛ پیش از default-deny مسیر DNS و پایش را برنامه‌ریزی کنید.

## ۶. مقیاس، مشاهده و ادارهٔ خوشه (۴۴ تا ۵۸)

44. **مرور عملیات:** بین سلامت برنامه، سلامت خوشه و تجربهٔ کاربر تفاوت بگذارید؛ تنها Ready بودن پاد نشانهٔ پاسخ درست برنامه نیست.
45. **Metrics Server و HPA:** Metrics Server API مصرف منابع را می‌دهد و HPA بر اساس معیارها replica را تغییر می‌دهد. برای هدف CPU باید request CPU تعیین شود؛ در محیط محلی نصب Metrics Server را بررسی کنید.
46. **Prometheus stack:** جمع‌آوری metric، query و alerting را می‌آورد. cardinality بالای label هزینه‌ساز است؛ retention و حجم storage را برنامه‌ریزی کنید.
47. **OpenTelemetry، Loki و Jaeger:** trace مسیر درخواست، log رویداد و metric روند عددی را نشان می‌دهد. Collector داده را دریافت/پردازش/ارسال می‌کند؛ نمونهٔ Module17 به CRD اپراتور و سرویس‌های بیرونی وابسته است و بدون نصب آن‌ها اجرا نمی‌شود.
48. **Service mesh:** قابلیت‌هایی مانند سیاست ترافیک و mTLS می‌دهد، اما سربار عملیاتی دارد. نیاز واقعی را با قابلیت‌های ساده‌تر Ingress/Service مقایسه کنید.
49. **Managed Kubernetes:** ارائه‌دهنده معمولاً بخش‌هایی از control plane را اداره می‌کند؛ patch گره‌ها، مجوز، storage، هزینه و پشتیبان‌گیری همچنان مسئولیت طراحی شماست.
50. **Rancher:** ابزار مدیریت چندخوشه‌ای و دسترسی است؛ نقش و نسخهٔ دقیق آن را در استقرار خود بررسی کنید.
51. **kubeadm:** ابزاری برای راه‌اندازی خوشهٔ خودمدیر است. شبکه، گواهی، ارتقا، etcd و بازیابی را باید خودتان طراحی و آزمایش کنید.
52. **مرور ابزارهای تکمیلی:** ابزارها را پس از فهم API انتخاب کنید؛ هر ابزار فقط نمای دیگری بر منابع خوشه است.
53. **cert-manager و Let's Encrypt:** Certificate و Issuer درخواست و تمدید گواهی را مدیریت می‌کنند. DNS و challenge باید از بیرون قابل تأیید باشند؛ محیط محلیِ بدون دامنهٔ عمومی برای گواهی عمومی مناسب نیست.
54. **kubectx/kubens:** میانبر تغییر context و namespace هستند. بعد از هر تغییر `kubectl config current-context` و namespace فعال را تأیید کنید.
55. **Kubernetes Dashboard:** رابط وب است و باید پشت احراز هویت و RBAC محدود باشد؛ توکن مدیریتی عمومی نسازید.
56. **registry authentication:** `imagePullSecrets` به Pod اجازهٔ دریافت image خصوصی می‌دهد. scope، چرخش اعتبارنامه و عدم commit آن را رعایت کنید؛ خطای ImagePullBackOff را از رخدادهای Pod بررسی کنید.
57. **jq و خروجی kubectl:** `kubectl get pods -o json | jq '.items[].metadata.name'` فیلد ساختاریافته را می‌خواند. در PowerShell برای اسکریپت ساده `ConvertFrom-Json` هم گزینه‌ای است؛ به خروجی متنیِ جدول تکیه نکنید.
58. **جمع‌بندی:** یک برنامه را از image تا Deployment/Service، config، probe، resource، log و محدودیت دسترسی بسازید؛ سپس خرابیِ عمدی ایجاد و با describe/events/log علت را پیدا کنید.

## مثال‌های دوره، بازشده به زبان ساده

- **Module5 Deployment:** `selector.matchLabels.app=nginx` باید با `template.metadata.labels.app=nginx` برابر باشد. `replicas: 2` دو پاد مطلوب است، نه دو Node. برای دیدن زنجیره `kubectl get deployment,rs,pods -n my-namespace`.
- **Module6 Service:** `NodePort: 30000` روی گره در دسترس می‌شود، `port: 80` آدرس داخلی Service است و `targetPort: 8080` به برنامه می‌رسد. در kind دسترسی NodePort از میزبان نیازمند تنظیم شبکه/port mapping است؛ برای شروع از port-forward استفاده کنید.
- **Module8 ConfigMap:** دو Deployment با labelهای `version: env-example` و `volume-example` دارد؛ Service فقط نسخهٔ env را انتخاب می‌کند. عوض کردن selector مسیر ترافیک را عوض می‌کند، ولی نیاز به آماده بودن مقصد دارد.
- **Module9 CronJob:** `* * * * *` هر دقیقه Job جدید می‌سازد. اگر کار بیش از یک دقیقه طول بکشد، سیاست concurrency اهمیت دارد؛ کار باید تکرارپذیر و بی‌خطر باشد.
- **Module11 StatefulSet:** `volumeClaimTemplates` برای هر replica یک PVC جدا می‌سازد. حذف Pod همان شناسه را برمی‌گرداند، اما نباید بدون backup نتیجه گرفت داده همیشه امن است.
- **Module14 Apple CRD:** `Apple` یک رکورد API با schema است؛ برای تبدیل آن به عملیات واقعی، controller لازم است.

## چهار تمرین را دقیق بفهمیم

### تمرین ۱: از Deployment تا پاسخ HTTP

در [01-web.yaml](../../labs/01-web.yaml)، `Namespace` محدودهٔ نام‌ها را جدا می‌کند. Deployment با `replicas: 2` دو Pod می‌خواهد. `selector.matchLabels.app: web` و label الگوی Pod برابرند؛ اگر برابر نباشند Deployment نمی‌تواند پادهای خود را درست مدیریت کند. هر Pod یک nginx روی پورت ۸۰ دارد. Service نیز `app: web` را انتخاب می‌کند و نام پایدار `web.learn-k8s.svc.cluster.local` می‌سازد. `port-forward` فقط از لپ‌تاپ به این Service تونل موقت می‌زند. بعد از `scale --replicas=3`، سه Pod می‌بینید، اما نام Service همان می‌ماند. اگر `kubectl get endpointslice -n learn-k8s` مقصدی نشان نداد، ابتدا selector و readiness را بررسی کنید.

### تمرین ۲: چرا ConfigMap و Job جدا هستند؟

در [02-config-job.yaml](../../labs/02-config-job.yaml)، ConfigMap کلید `GREETING` را نگه می‌دارد. Job از `configMapKeyRef` همان کلید را به متغیر محیطی کانتینر تبدیل می‌کند. فرمان shell آن را چاپ می‌کند؛ `kubectl logs job/print-message` خروجی را نشان می‌دهد. چون Job محدود است، پس از پایان Pod در حالت Completed قرار می‌گیرد. اگر Job را دوباره با همان نام apply کنید، لزوماً اجرای تازه‌ای رخ نمی‌دهد: برای اجرای دوباره، Job تازه با نام تازه بسازید. این مثال برای secret مناسب نیست، چون مقدار ConfigMap محرمانه نیست.

### تمرین ۳: سه probe را با خرابی فرضی مقایسه کنیم

در [03-probes.yaml](../../labs/03-probes.yaml) هر probe به `GET /` روی پورت ۸۰ درخواست می‌دهد. اگر برنامه هنوز بالا نیامده باشد، startup probe فرصت می‌دهد و liveness/readiness تا موفقیت آن فعال نمی‌شوند. اگر بعداً readiness رد شود، پاد از مقصدهای Service کنار می‌رود؛ اگر liveness مکرر رد شود، kubelet کانتینر را restart می‌کند. انتخاب همان `/` برای nginx فقط برای آموزش است؛ در API واقعی مسیر readiness باید توان پاسخ‌گویی را و مسیر liveness سلامت داخلی فرایند را بسنجد.

### تمرین ۴: PVC چه چیزی را تضمین می‌کند؟

در [04-storage.yaml](../../labs/04-storage.yaml)، PVC صد مگابایت فضا می‌خواهد و Job آن را در `/data` mount می‌کند. فایل `created.txt` در volume نوشته می‌شود، نه در لایهٔ موقتی کانتینر. پایان Job PVC را حذف نمی‌کند. با این حال اگر StorageClass وجود نداشته باشد PVC در Pending می‌ماند؛ اگر دیسک یا خوشهٔ محلی از دست برود، داده هم ممکن است از دست برود. برای آزمایش ماندگاری، یک Pod خواننده با همان PVC و روی گرهٔ سازگار بسازید؛ برای محیط واقعی، سیاست backup و بازیابی جداگانه لازم است.

## مسیر عیب‌یابی سریع

| نشانه | ابتدا چه ببینم؟ | علت‌های رایج |
|---|---|---|
| Pod در Pending | `kubectl describe pod`، PVC، منابع Node | CPU/RAM ناکافی، taint، PVC بدون provisioner |
| ImagePullBackOff | بخش Events در `describe pod` | نام image اشتباه، registry یا credential |
| CrashLoopBackOff | `kubectl logs --previous` و `describe pod` | خطای برنامه، فرمان اشتباه، liveness سخت‌گیر |
| Service بی‌پاسخ | selector، label، EndpointSlice، readiness | هیچ Pod آماده‌ای انتخاب نشده |
| Ingress با 404/503 | host/path، controller، Service، endpoints | قانون نامنطبق یا backend ناموجود |
| HPA بدون metric | `kubectl describe hpa`، Metrics Server، CPU request | API معیار نصب نیست یا request تعیین نشده |

همیشه namespace و context فعال را در همان فرمان مشخص کنید. این جدول نقطهٔ شروع است؛ علت نهایی را از Events، log و وضعیت منبع ثابت کنید.

## مرور یادگیری

1. اگر Pod سالم است ولی Service پاسخی ندارد، کدام labelها و EndpointSlice را بررسی می‌کنید؟
2. چرا liveness برای وابستگی کند بیرونی می‌تواند مشکل‌ساز شود؟
3. برای یک کار هرشب از Deployment استفاده می‌کنید یا CronJob؟ چرا؟
4. چرا Secret به‌تنهایی برای امنیت دادهٔ حساس کافی نیست؟
5. تفاوت «toleration» و «node affinity» در انتخاب گره چیست؟

**پاسخ کوتاه:** ۱) selector سرویس و label پاد/آمادگی؛ ۲) restartهای بی‌مورد؛ ۳) CronJob برای زمان‌بندی کار محدود؛ ۴) نیاز به RBAC و رمزنگاری/مدیریت چرخهٔ عمر؛ ۵) اولی مانع taint را برمی‌دارد، دومی محل را ترجیح یا الزام می‌کند.

**منابع بیشتر:** [مفاهیم Kubernetes](https://kubernetes.io/docs/concepts/)، [Workloads](https://kubernetes.io/docs/concepts/workloads/)، [Services](https://kubernetes.io/docs/concepts/services-networking/service/)، [Security checklist](https://kubernetes.io/docs/concepts/security/security-checklist/)، [HPA](https://kubernetes.io/docs/concepts/workloads/autoscaling/horizontal-pod-autoscale/).
