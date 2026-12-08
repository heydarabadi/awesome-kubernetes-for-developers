<div dir="rtl" align="right">

# نمونهٔ ۱: دو API واقعی و مسیر یک درخواست

**ارجاع کد اصلی:** `Module6/HelloApi`, `Module6/NameApi`, `Module8/HelloApi`, `Module15/KustomizeDemo`. این پیاده‌سازی مستقل، همان مسئلهٔ آموزشی را با دو برنامهٔ .NET 8 و پیکربندی روشن حل می‌کند.

## معماری و خواندن کد

<div dir="ltr" align="left">

```text
کاربر -> port-forward -> Service hello-api:80 -> HelloApi Pod:8080
                                         -> Service name-api:8080 -> NameApi Pod:8080
```

</div>

`NameApi/Program.cs` در `/` مقدار JSON مانند `{"name":"Ada"}` می‌دهد. `HelloApi/Program.cs` با `IHttpClientFactory` آن را می‌خواند و `{"message":"Hello, Ada!","pod":"..."}` می‌سازد. آدرس NameApi از کلید .NET به نام `NameApi:BaseUrl` می‌آید؛ Kubernetes آن را با متغیر محیطی `NameApi__BaseUrl` از ConfigMap می‌دهد. دو خط زیر را کنار هم پیدا کنید: خواندن `builder.Configuration["NameApi:BaseUrl"]` در C# و مقدار `NameApi__BaseUrl` در `k8s/base/hello-api.yaml`. دو زیرخط در نام env به `:` در پیکربندی .NET تبدیل می‌شوند.

هر API مسیرهای `/live` و `/ready` دارد. اینجا هر دو فقط سالم‌بودن خود فرایند را می‌سنجند؛ در نتیجه اگر NameApi قطع باشد، HelloApi ممکن است Ready بماند ولی `/` پاسخ ۵۰۲ بدهد. این تفاوت عمدی است تا بفهمید probe انتخابی چه چیزی را **تضمین نمی‌کند**. Timeout فراخوانی NameApi سه ثانیه است و خطای شبکه با ۵۰۲ گزارش می‌شود. در برنامهٔ واقعی سیاست retry، circuit breaker و معیار سلامت را بر اساس نیاز سرویس طراحی کنید.

## اجرای محلی بدون Kubernetes

در ترمینال اول:

<div dir="ltr" align="left">

```powershell
$env:ASPNETCORE_URLS='http://localhost:5001'
dotnet run --project examples/01-greetings/NameApi/NameApi.csproj --no-launch-profile
```

</div>

در ترمینال دوم:

<div dir="ltr" align="left">

```powershell
$env:ASPNETCORE_URLS='http://localhost:5000'
dotnet run --project examples/01-greetings/HelloApi/HelloApi.csproj --no-launch-profile
```

</div>

در ترمینال سوم `curl.exe http://localhost:5000/` را بزنید؛ `Hello, Ada!` انتظار می‌رود. هر فرایند را با Ctrl+C متوقف کنید. اگر پورت‌ها اشغال‌اند، URLها و مقدار `NameApi__BaseUrl` را هماهنگ تغییر دهید.

## اجرای خوشه‌ای

Docker daemon باید روشن باشد. یک خوشهٔ دورریختنی بسازید یا از `kind-awesome-k8s` موجود استفاده کنید. از **ریشهٔ همین مخزن**:

<div dir="ltr" align="left">

```powershell
kind create cluster --name awesome-k8s
kubectl config current-context                 # kind-awesome-k8s
docker build -f examples/01-greetings/NameApi/Dockerfile -t learn/name-api:1 .
docker build -f examples/01-greetings/HelloApi/Dockerfile -t learn/hello-api:1 .
kind load docker-image learn/name-api:1 learn/hello-api:1 --name awesome-k8s
kubectl kustomize examples/01-greetings/k8s/overlays/dev
kubectl apply -k examples/01-greetings/k8s/overlays/dev
kubectl -n greetings-dev rollout status deployment/name-api
kubectl -n greetings-dev rollout status deployment/hello-api
kubectl -n greetings-dev get pods,svc,endpointslice
kubectl -n greetings-dev port-forward service/hello-api 8080:80
```

</div>

در ترمینال دیگر `curl.exe http://localhost:8080/` را بزنید. `Service` با labelها Podها را پیدا می‌کند؛ `targetPort: http` به پورت نام‌دار ۸۰۸۰ می‌رود. `imagePullPolicy: IfNotPresent` اجازه می‌دهد kind از image بارگذاری‌شده استفاده کند. اگر image تغییر کرد، tag را عوض یا rollout را restart کنید؛ صرف build دوباره با همان tag، Pod جاری را تغییر نمی‌دهد.

## dev در برابر prod

`k8s/base` منابع مشترک را نگه می‌دارد. overlay dev namespace `greetings-dev` و هر API یک replica می‌دهد؛ prod namespace `greetings-prod`، HelloApi سه و NameApi دو replica و برای HelloApi `minReadySeconds: 5` می‌گذارد. برای دیدن تفاوت‌ها، **رندر** کنید:

<div dir="ltr" align="left">

```powershell
kubectl kustomize examples/01-greetings/k8s/overlays/dev
kubectl kustomize examples/01-greetings/k8s/overlays/prod
```

</div>

در این تمرین prod فقط نام محیط است؛ manifestهای آن به‌تنهایی زیرساخت تولیدی، TLS، backup یا امنیت کامل فراهم نمی‌کنند. هر دو overlay از نام کوتاه `name-api` استفاده می‌کنند که داخل همان namespace حل می‌شود.

## خرابی کنترل‌شده و عیب‌یابی

1. از یک ترمینال دیگر `kubectl -n greetings-dev scale deployment/name-api --replicas=0` را اجرا کنید. درخواست به HelloApi بعد از خطای فراخوانی باید ۵۰۲ بدهد، ولی `/ready` هنوز ۲۰۰ است. با `kubectl -n greetings-dev logs deployment/hello-api` علت را ببینید. با `--replicas=1` برگردانید.
2. selector سرویس را در یک کپی آزمایشی به label اشتباه عوض کنید. `kubectl -n greetings-dev get endpointslice` مقصدی برای آن سرویس نشان نمی‌دهد. سپس manifest درست را دوباره apply کنید.
3. در ConfigMap آدرس `name-api` را اشتباه کنید؛ پس از تغییر، `kubectl -n greetings-dev rollout restart deployment/hello-api` لازم است، چون env Pod جاری تازه نمی‌شود. سپس آدرس درست را برگردانید.

**پاک‌سازی:** port-forward را با Ctrl+C ببندید؛ فقط در خوشهٔ دورریختنی خودتان `kubectl delete namespace greetings-dev` را بزنید. حذف namespace همهٔ منابع آن را پاک می‌کند.

</div>
