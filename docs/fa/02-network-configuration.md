<div dir="rtl" align="right">

# فصل ۲: مسیر یک درخواست میان دو API

**کد مرجع:** `Module6/HelloApi`, `Module6/NameApi`, `Module6/Yaml`, `Module7/Yaml*`, `Module7/TLS`, `Module8/HelloApi`, `Module8/Yaml`. **هدف:** بتوانید درخواست را از کاربر تا سرویس داخلی دنبال کنید و خطای DNS، برچسب، پورت و تنظیمات را جدا کنید.

**پیاده‌سازی مرتبط:** [دو API واقعی و ConfigMap](../../examples/01-greetings/README.fa.md).

## ۱. چرا دو API داریم؟ Module6

`NameApi/Program.cs` به `GET /` نام «Dan» را برمی‌گرداند. `HelloApi/Program.cs` با `HttpClient` به `http://name-api.services-demo.svc.cluster.local` درخواست می‌زند و «Hello Dan» می‌سازد. این نام از چهار بخش `service.namespace.svc.cluster.local` تشکیل شده است. در همان namespace معمولاً `http://name-api` کافی است؛ نام کامل نشان می‌دهد مقصد دقیق کجاست. اگر NameApi پاسخ ندهد، `GetStringAsync` استثنا می‌دهد و HelloApi هم خطا می‌کند؛ در کد نمونه retry، timeout مشخص یا fallback دیده نمی‌شود.

`Yaml/NameApi.yaml` هم Service و هم Deployment دارد. Service روی پورت ۸۰ است و به `targetPort: 8080` پاد می‌فرستد؛ label `app: name-api` باید با selector یکی باشد. `Yaml/HelloApi.yaml` نوع `NodePort` و `nodePort: 30000` دارد. در kind، دسترسی به NodePort از خود میزبان به تنظیم شبکه/port mapping وابسته است؛ `kubectl -n services-demo port-forward service/hello-api 8080:80` برای شروع ساده‌تر است. ابتدا Namespace و هر دو API را اعمال کنید؛ تنها نصب HelloApi بدون NameApi به پاسخ سالم نمی‌رسد.

**تشخیص:** `kubectl -n services-demo get pods,svc,endpointslice`، سپس log هر دو برنامه. DNS درست ولی EndpointSlice خالی یعنی Service هیچ Pod آمادهٔ مطابق selector ندارد. EndpointSlice پر ولی پاسخ خطا یعنی خود برنامه، پورت یا وابستگی بعدی را بررسی کنید.

## ۲. Ingress و TLS؛ Module7

در `Yaml/HelloApi.yaml`، Ingress برای host `my-domain.com` و path `/` به Service `hello-api:80` اشاره می‌کند. Ingress فقط قانون است؛ `ingress-nginx` controller باید نصب باشد. فایل‌های `NginxIngressController/DeployIntoKind.yaml` و `Kind/KindCluster.yaml` به تنظیم خاص kind وابسته‌اند. نام DNS یا نگاشت hosts نیز باید به نقطهٔ ورودی برسد. مسیر واقعی: مرورگر → controller → Service → پاد HelloApi → Service داخلی NameApi → پاد NameApi.

در مثال TLS، `Yaml-TlsExample/HelloApi.yaml` از Secret به نام `my-tls-secret` استفاده می‌کند، اما `TLS/CreateCert.ps1` Secret را با نام `mydomain-tls` می‌سازد. در وضعیت فعلی این دو به هم وصل نیستند؛ نام را یکسان کنید و وجود Secret در namespace `services-demo` را بررسی کنید. گواهی self-signed برای تمرین است و مرورگر به‌طور پیش‌فرض به آن اعتماد نمی‌کند. این تمرین برای production گواهی معتبر، DNS واقعی و مدیریت تمدید نیاز دارد. کلید خصوصی تولیدشده را commit نکنید.

## ۳. تنظیمات برنامه و خطای عمدی؛ Module8

`HelloApi/Program.cs` مقدار `NameApiUri` را از پیکربندی .NET می‌خواند؛ بنابراین image یکی است و مقصد را می‌توان از بیرون عوض کرد. در `Yaml/HelloApi.yaml` دو Deployment وجود دارد. نسخهٔ `env-example` با `envFrom.configMapRef` کلیدهای ConfigMap را هنگام شروع کانتینر به environment می‌برد. نسخهٔ `volume-example` فایل `appsettings.json` را از ConfigMap mount می‌کند؛ چون `subPath` دارد، انتظار تازه‌سازی خودکار فایل mount شده نداشته باشید. Service فقط پادهای دارای `version: env-example` را انتخاب می‌کند.

ConfigMap نسخهٔ env آدرس `http://name-api.services-demo.svc.cluster.local` دارد، اما NameApi همین ماژول در `configmap-demo` است؛ این اختلاف **عمدی** است. روی خوشه‌ای که namespace `services-demo` از تمرین قبلی هنوز وجود دارد، ممکن است خطا پنهان شود و به برنامهٔ قبلی وصل شوید؛ روی خوشهٔ تمیز، احتمالاً DNS مقصد یافت نمی‌شود. اصلاح درست، `configmap-demo` در نام DNS و سپس restart نسخهٔ env است؛ متغیر محیطی Pod جاری با تغییر ConfigMap عوض نمی‌شود. در نسخهٔ volume، آدرس از ابتدا `configmap-demo` است، اما برای دیدن آن از مسیر Service باید selector را به `version: volume-example` تغییر دهید.

## ۴. Secret کجا قرار می‌گیرد؟

فایل Module8 نمونهٔ Secret مستقلی ندارد. برای گذرواژه یا token، ConfigMap مناسب نیست. Secret یک منبع جداست و می‌تواند مشابه env یا volume به Pod برسد؛ base64 در manifest رمزنگاری محسوب نمی‌شود. در محیط واقعی دسترسی RBAC، رمزنگاری در حالت سکون، چرخش و عدم ثبت مقدار واقعی در Git لازم است. از Secret ساختگی برای تمرین استفاده کنید.

## پرسش‌های مرور

1. `port: 80` و `targetPort: 8080` هر کدام کجای مسیرند؟ **پاسخ:** اولی سمت Service، دومی سمت Pod.
2. چرا Host اشتباه معمولاً 404 از Ingress می‌دهد؟ **پاسخ:** قانون host/path با درخواست منطبق نمی‌شود؛ controller ممکن است پاسخ پیش‌فرض بدهد.
3. چرا تغییر ConfigMap مشکل نسخهٔ env را بلافاصله رفع نمی‌کند؟ **پاسخ:** env هنگام شروع فرایند خوانده شده است.
4. چرا ساخت Secret با نام دیگر از نام Ingress کافی نیست؟ **پاسخ:** Ingress دقیقاً Secret مشخص‌شده در `secretName` را جست‌وجو می‌کند.

**منابع:** [Services](https://kubernetes.io/docs/concepts/services-networking/service/)، [Ingress](https://kubernetes.io/docs/concepts/services-networking/ingress/)، [ConfigMap](https://kubernetes.io/docs/concepts/configuration/configmap/)، [Secrets](https://kubernetes.io/docs/concepts/configuration/secret/).

</div>
