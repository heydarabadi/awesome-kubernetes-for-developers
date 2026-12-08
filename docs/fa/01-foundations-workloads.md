<div dir="rtl" align="right">

# فصل ۱: از فرمان kubectl تا Pod سالم

**کد مرجع:** `Module4/Kubectl/*.ps1` و پوشه‌های `Module5/Section1...`, `Section4...`, `Section5...`, `Section6...`. **هدف:** بتوانید یک برنامه را اعلانی مستقر کنید و فرق «در حال اجرا»، «آمادهٔ دریافت ترافیک» و «سالم» را تشخیص دهید.

**پیاده‌سازی مرتبط:** [دو API با Deployment، Service و probe](../../examples/01-greetings/README.fa.md).

## ۱. Context، namespace و فرمان دستوری؛ Module4

`Contexts.ps1` یک برگهٔ مرجع است و بالایش صریحاً نوشته اجرا نشود. دستور `kubectl config get-contexts` فهرست مقصدها را می‌دهد و `current-context` مقصد فعال را. هر context از cluster، user و namespace پیش‌فرض ساخته می‌شود. تغییر namespace پیش‌فرض با `set-context --current` روی kubeconfig شما اثر می‌گذارد؛ پس بعد از کار آن را بررسی کنید. اگر در یک فرمان `-n my-namespace` بدهید، همان فرمان namespace مشخص‌شده را هدف می‌گیرد.

`ImperativeCommands.ps1` namespace، Deployment با سه replica و Service را با فرمان می‌سازد. `kubectl expose deployment my-website --port=80` از selector استقرار برای Service استفاده می‌کند. `rollout status` منتظر آماده‌شدن نسخهٔ استقرار است؛ `port-forward service/my-website 8080:80` راهی موقت از پورت ۸۰۸۰ لپ‌تاپ به پورت ۸۰ سرویس می‌سازد. نکتهٔ مهم: این اسکریپت context را تعیین نمی‌کند؛ اگر context اشتباه باشد همهٔ منابع در خوشهٔ دیگری ساخته می‌شوند. آخرین خطِ حذف namespace کامنت است و اگر فعال شود، تمام منابع آن namespace را پاک می‌کند.

**تمرین:** پیش از اجرای هر فرمان، حاصل `kubectl config current-context` و `kubectl config view --minify` را بخوانید؛ سپس با [lab 1](../../labs/README.md) نسخهٔ اعلانی همان ایده را اجرا کنید. چرا نگهداری YAML برای بازبینی تغییرات آسان‌تر است؟

## ۲. Deployment و ReplicaSet؛ Module5/Section1

در `Deployment.yaml`، `apiVersion: apps/v1` و `kind: Deployment` نوع شیء را مشخص می‌کنند. `metadata.namespace: my-namespace` نیازمند وجود Namespace است. `spec.replicas: 2` وضعیت مطلوب را تعریف می‌کند. `selector.matchLabels.app: nginx` باید با `template.metadata.labels.app: nginx` برابر باشد؛ کنترلر از این برچسب برای یافتن پادهای خود استفاده می‌کند. `template.spec.containers` image و پورت توصیفی کانتینر را می‌دهد. **`containerPort` به‌تنهایی دسترسی شبکه را باز نمی‌کند**؛ Service یا port-forward لازم است.

Deployment برای هر نسخهٔ template یک ReplicaSet می‌سازد. با تغییر image، ReplicaSet جدید ساخته و پادها به‌تدریج جایگزین می‌شوند. `kubectl get deploy,rs,pods -n my-namespace` این زنجیره را نشان می‌دهد. پاک‌کردن دستی یک Pod آزمایشِ کنترلر است: شمار مطلوب همچنان دو می‌ماند و Pod جایگزین می‌شود. برای برگشت rollout از تاریخچه و `kubectl rollout undo deployment/my-website -n my-namespace` استفاده می‌شود، اما برگشت فقط وقتی مفید است که نسخهٔ قبلی و وابستگی‌هایش هنوز کار کنند.

## ۳. probeها و کد برنامه؛ Module5/Section4

در `MyApi/Program.cs` سه پرچم داخل حافظه شروع‌شان `false` است. endpointهای `/liveness`، `/readiness` و `/startup` در حالت عادی ۲۰۰ و در حالت خطا پاسخ مسئله می‌دهند. `POST /faults` پرچم‌ها را عوض می‌کند. این حالت فقط در همان **فرایند/Pod** ذخیره می‌شود؛ اگر دو replica دارید، درخواست POST به یک Pod الزاماً Pod دیگر را تغییر نمی‌دهد. از این نکته برای فهم Service load balancing استفاده کنید.

`Yaml/Deployment.yaml` به `/readiness` و `/liveness` روی پورت ۸۰۸۰ probe می‌زند. readiness ناموفق، Pod را از EndpointSlice سرویس کنار می‌گذارد؛ liveness ناموفقِ تکراری، کانتینر را restart می‌کند و پرچم‌های حافظه دوباره false می‌شوند. `startupProbe` در این فایل کامنت است؛ برای آزمایش واقعیِ آن باید آن بخش را فعال کنید. `initialDelaySeconds`, `periodSeconds`, `timeoutSeconds` و thresholdها تعیین می‌کنند چه زمانی و چند بار probe اجرا شود. `SetFakeFaults.ps1` با Pod موقت curl به سرویس `my-service` درخواست می‌زند؛ پیش از اجرا نام سرویس و namespace را از YAML بررسی کنید.

**پیش‌بینی کنید:** اگر readiness خراب و liveness سالم باشد، آیا Pod restart می‌شود؟ خیر؛ ترافیک سرویس از آن برداشته می‌شود. اگر liveness خراب شود، چه سرنخی می‌بینید؟ شمار restart و Events مربوط به probe.

## ۴. منابع و sidecar؛ Module5/Section5–6

در نمونهٔ منابع، هر کانتینر `requests: cpu 250m, memory 64Mi` و `limits: cpu 500m, memory 128Mi` دارد. `250m` یک‌چهارم هسته است. scheduler با requests تصمیم می‌گیرد Pod روی کدام Node جا شود؛ مصرف CPU بالاتر از limit می‌تواند throttling و عبور حافظه از limit می‌تواند OOMKilled بدهد. در همین فایل `containerPort: 8080` نوشته شده، ولی image استاندارد nginx معمولاً روی ۸۰ گوش می‌دهد؛ این فیلد توصیفی است و به‌تنهایی nginx را به ۸۰۸۰ منتقل نمی‌کند. برای probe یا Service باید پورت واقعی را بدانید.

در نمونهٔ sidecar، nginx و `log-sidecar` یک Pod و volume از نوع `emptyDir` با نام `shared-logs` دارند. nginx فایل access log را در volume می‌نویسد و sidecar با `tail -f` آن را می‌خواند. `emptyDir` با عمر Pod گره خورده است، پس جای ذخیرهٔ پایدار log نیست. اگر فایل هنوز ایجاد نشده باشد، فرمان tail می‌تواند فوراً خطا دهد و sidecar دوباره راه‌اندازی شود؛ رخدادها و log کانتینر دوم را جداگانه بررسی کنید: `kubectl logs <pod> -c log-sidecar -n sidecar-demo`.

## تمرین و پاسخ

1. چرا Deployment با `replicas: 2` لزوماً روی دو Node قرار نمی‌گیرد؟ **پاسخ:** replica شمار Pod است؛ زمان‌بندی گره قاعدهٔ جدا دارد.
2. Service روی پورت ۸۰ تعریف شده اما Pod آماده نیست؛ چه چیزی را می‌بینید؟ **پاسخ:** readiness و EndpointSlice را، سپس selector/label را.
3. کدام probe برای «وابستگی بیرونی موقتاً قطع شده» مناسب‌تر است؟ **پاسخ:** معمولاً readiness، چون restart کردن فرایند سالم مشکل بیرونی را حل نمی‌کند.

**منابع تکمیلی:** [Deployments](https://kubernetes.io/docs/concepts/workloads/controllers/deployment/)، [probes](https://kubernetes.io/docs/concepts/configuration/liveness-readiness-startup-probes/)، [resource management](https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/).

</div>
