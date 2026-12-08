<div dir="rtl" align="right">

# فصل ۴: زمان‌بندی، گسترش API، بسته‌بندی و امنیت

**کد مرجع:** `Module13` تا `Module16`. این فصل را با یک پرسش بخوانید: چه کسی/چه چیزی تصمیم می‌گیرد Pod کجا اجرا شود، چه منبعی به API افزوده شود، و چه ترافیک یا عملی مجاز باشد؟

**پیاده‌سازی‌های مرتبط:** [overlayهای Kustomize](../../examples/01-greetings/README.fa.md) و [RBAC/NetworkPolicy](../../examples/03-policy/README.fa.md).

## ۱. گره مناسب را انتخاب کنید؛ Module13

`NodeSelectionDemo.yaml` با `nodeSelector: {disk: ssd}` فقط گره‌های دارای آن label را قبول می‌کند. اگر هیچ گره‌ای label ندارد، ده Pod مطلوب در Pending می‌مانند؛ `kubectl describe pod` علت زمان‌بندی را نشان می‌دهد. `NodeAffinityDemo.yaml` همان شرط را با `requiredDuringSchedulingIgnoredDuringExecution` بیان می‌کند: هنگام زمان‌بندی الزامی است، ولی اگر label بعداً تغییر کند، Pod جاری صرفاً به‌خاطر آن از گره بیرون رانده نمی‌شود. affinity شکل‌های ترجیحی و قواعد پیچیده‌تر هم دارد.

`NodeTolerationsDemo.yaml` به Pod اجازه می‌دهد taint `region-only=uk:NoSchedule` را تحمل کند؛ **اجازهٔ ورود، الزام قرارگیری نیست**. برای قرارگرفتن دقیق در گره، آن را با selector/affinity ترکیب کنید. در `Examples.txt` فرمان‌های taint/label، `cordon`, `uncordon` و `drain` آمده است. `cordon` برنامه‌ریزی Pod جدید را می‌بندد؛ `drain` پادهای قابل تخلیه را بیرون می‌آورد و در نمونه با `--delete-emptydir-data` دادهٔ موقت را از دست می‌دهد. این فرمان‌ها را فقط روی خوشهٔ دورریختنی و با ظرفیت جایگزین تمرین کنید. سه Deployment نمونهٔ Module13 همگی selector سادهٔ `app: nginx` دارند؛ اگر هم‌زمان در یک namespace نصب شوند، برای مطالعهٔ مستقل بهتر است labelهای یکتا بگذارید تا مشاهدهٔ هر آزمایش مبهم نشود.

## ۲. CRD و Operator؛ Module14

`Yaml/CRD.yaml` نوع `Apple` را در گروه `fruit.com`، نسخهٔ `v1` و scope از نوع Namespaced تعریف می‌کند. نام CRD از جمع و گروه ساخته شده: `apples.fruit.com`. `Yaml/Apple.yaml` یک شیء از این نوع می‌سازد. schema فقط شکل داده را تعریف می‌کند؛ ثبت Apple به‌تنهایی برنامه، کنترلر یا محصولی را اجرا نمی‌کند. Operator کنترلری است که Appleها را watch کند و بر اساس `spec` کار عملی انجام دهد. برای یادگیری، پس از ثبت CRD از `kubectl explain apple.spec` و `kubectl get apples -A` استفاده کنید؛ حذف CRD تمام نمونه‌های آن نوع را نیز تحت‌تأثیر قرار می‌دهد، پس در خوشهٔ مشترک مراقب باشید.

## ۳. یک base، چند محیط؛ Module15/KustomizeDemo

در `base/kustomization.yaml`، منابع Namespace، HelloApi و NameApi گرد آمده‌اند. پوشه‌های `dev` و `prod` از base استفاده می‌کنند و namespace، replicaها، hostname Ingress و ConfigMap تولیدشده را تغییر می‌دهند. Dev یک replica و Prod سه replica برای هر API می‌خواهد. `configMapGenerator` مقدار `NameApiUri` را می‌سازد؛ Kustomize معمولاً نام تولیدی را با hash محتوا می‌سازد و ارجاع‌های شناخته‌شده را بازنویسی می‌کند. به‌جای حدس، خروجی واقعی را ببینید:

<div dir="ltr" align="left">

```powershell
kubectl kustomize Module15/KustomizeDemo/dev
kubectl kustomize Module15/KustomizeDemo/prod
```

</div>

این فرمان‌ها را از **پوشهٔ مادر** اجرا کنید و خروجی namespaceها، replicaها، host و نام ConfigMap را مقایسه کنید. در همین منبع، Namespace پایه به `kustomize-demo-dev` و `kustomize-demo-prod` تبدیل می‌شود؛ ConfigMap نیز به‌ترتیب نام hashدار جدا می‌گیرد و ارجاع Deployment بازنویسی می‌شود. پیش از apply هر overlay، خروجی نهایی را بازبینی کنید.

## ۴. Chart و values؛ Module15/HelmDemo

`Greetings/Chart.yaml` metadata بسته را تعریف می‌کند. `values.yaml` مقدار پیش‌فرض namespace و replicaها را می‌دهد و `Values/values-dev.yaml`/`values-prod.yaml` فقط تفاوت‌ها را override می‌کنند. templateهای `HelloApi.yaml` و `NameApi.yaml` با `{{ .Values... }}` منابع را می‌سازند. `dev.ps1` و `prod.ps1` از `helm upgrade --install` استفاده می‌کنند: اگر release نباشد نصب و اگر باشد به‌روزرسانی می‌شود. قبل از نصب، از پوشهٔ مادر این خروجی را بخوانید:

<div dir="ltr" align="left">

```powershell
helm lint Module15/HelmDemo/Greetings
helm template greetings-dev Module15/HelmDemo/Greetings -f Module15/HelmDemo/Values/values-dev.yaml
```

</div>

در template HelloApi، `helloApi.imageTag` در values و اسکریپت set می‌شود، اما image به‌صورت ثابت `k8scourse/module8-hello-api:1` نوشته شده؛ تغییر آن value بر image این API اثر ندارد. برای NameApi برعکس، `nameApi.imageTag` واقعاً استفاده می‌شود. این تفاوت را از خروجی `helm template` ثابت کنید. `helm lint` روی chart موجود بدون خطا گذشت؛ WordPress مثال جدا با chart خارجی است و قبل از اجرا باید chart و storage/Ingress موردنیاز را بشناسید.

## ۵. چه کسی مجاز است؟ Module16/RBAC

`RoleAndBinding.yaml` به User به نام `bob` در namespace `rbac-demo` فقط `get/list/watch` روی Pod می‌دهد. `ClusterRoleAndBinding.yaml` همان کار را در سطح خوشه برای Pod و Service انجام می‌دهد؛ ClusterRoleBinding دامنهٔ اثر گسترده‌تری دارد. `ServiceAccountsDemo/ServiceAccount.yaml` مجوز Role را به ServiceAccount می‌دهد، اما در `kubectl.yaml` خط `serviceAccountName: kubectl-pod` کامنت است؛ Pod به‌طور پیش‌فرض از حساب `default` همان namespace استفاده می‌کند و انتظار دسترسی افزوده نباید داشت. `kubectl auth can-i list pods -n rbac-demo --as=bob` برای بررسی مجوز API مفید است؛ اینکه احراز هویت bob واقعاً چگونه انجام شود، موضوع جداگانه است.

## ۶. چه ترافیکی مجاز است؟ Module16/NetworkPolicies

دو namespace برای HelloApi و NameApi تعریف شده‌اند. `deny-all` در namespace NameApi با `podSelector: {}` همهٔ Podهای آن namespace را برای ingress و egress ایزوله می‌کند. policy دوم فقط ingress به Podهای `app: name-api` را از Podهای `app: hello-api` در namespace `netpol-demo-helloapi` مجاز می‌کند. کنار هم قرارگرفتن `namespaceSelector` و `podSelector` در **یک آیتم** یعنی هر دو شرط باید درست باشند. Policyها جمع‌شونده‌اند، نه ترتیب‌دار مثل firewall سنتی. این قواعد تنها وقتی اثر دارند که CNI از NetworkPolicy پشتیبانی کند؛ `Kind/KindCluster.yaml` شبکهٔ پیش‌فرض را غیرفعال می‌کند و اسکریپت ساخت خوشه Calico نصب می‌کند. بدون Calico یا CNI دیگر، پادها ممکن است اصلاً شبکه نداشته باشند. ابتدا وضعیت CNI را بررسی کنید، سپس از Pod curl در namespace دیگر تلاش کنید و تفاوت اتصال مجاز/غیرمجاز را ثبت کنید.

## پرسش‌های پایان فصل

1. چرا toleration به‌تنهایی پاد را روی گره taintشده نمی‌نشاند؟ **پاسخ:** فقط مانع taint را برمی‌دارد؛ scheduler هنوز سایر گزینه‌ها را دارد.
2. چرا CRD معادل Operator نیست؟ **پاسخ:** CRD نوع داده است؛ Operator حلقهٔ کنترل و رفتار را اضافه می‌کند.
3. چگونه بفهمید یک Helm value واقعاً مصرف شده است؟ **پاسخ:** template را بخوانید و دو خروجی `helm template` با مقدار متفاوت را مقایسه کنید.
4. چرا RoleBinding برای ServiceAccount نمونه هنوز کافی نیست؟ **پاسخ:** Pod باید همان ServiceAccount را انتخاب کند.

**منابع:** [Scheduling](https://kubernetes.io/docs/concepts/scheduling-eviction/)، [custom resources](https://kubernetes.io/docs/concepts/extend-kubernetes/api-extension/custom-resources/)، [Kustomize](https://kubernetes.io/docs/tasks/manage-kubernetes-objects/kustomization/)، [RBAC](https://kubernetes.io/docs/reference/access-authn-authz/rbac/)، [NetworkPolicy](https://kubernetes.io/docs/concepts/services-networking/network-policies/).

</div>
