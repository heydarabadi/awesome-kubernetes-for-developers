<div dir="rtl" align="right">

# نمونهٔ ۳: RBAC، سیاست شبکه و HPA روی برنامهٔ قبلی

**ارجاع کد اصلی:** `Module16/RBAC`, `Module16/NetworkPolicies`, `Module17/MetricsServerAndHPAs`. این مثال به namespace `greetings-dev` از [نمونهٔ ۱](../01-greetings/README.fa.md) متصل می‌شود. خودش برنامهٔ تازه نمی‌سازد؛ سه رفتار مستقل را به همان دو API اضافه می‌کند.

## ۱. مجوز API: RBAC

`k8s/rbac.yaml` یک ServiceAccount به نام `greetings-reader`، یک Role با فعل‌های `get/list/watch` فقط برای Pod و RoleBinding آن را می‌سازد. این مجوز **در namespace `greetings-dev`** است. نه حذف Pod مجاز است، نه خواندن Secret. این ServiceAccount به Podهای HelloApi/NameApi وصل نشده؛ برای آزمایش هویت جداست. از یک حساب آزمایشی دارای حق impersonation:

<div dir="ltr" align="left">

```powershell
kubectl apply -f examples/03-policy/k8s/rbac.yaml
kubectl auth can-i list pods -n greetings-dev --as=system:serviceaccount:greetings-dev:greetings-reader
kubectl auth can-i delete pods -n greetings-dev --as=system:serviceaccount:greetings-dev:greetings-reader
kubectl auth can-i list secrets -n greetings-dev --as=system:serviceaccount:greetings-dev:greetings-reader
```

</div>

پاسخ مورد انتظار به‌ترتیب `yes`, `no`, `no` است. اگر حتی فرمان impersonation رد شد، حساب فعلی شما حق `impersonate` ندارد؛ این خطا را با نتیجهٔ Role اشتباه نگیرید. این مثال به‌عمد ClusterRoleBinding و دسترسی گسترده نمی‌دهد.

## ۲. ارتباط Podها: NetworkPolicy

`k8s/networkpolicy.yaml` پادهای `app: name-api` را برای ingress انتخاب می‌کند. فقط پادهای دارای `app: hello-api` **در همان namespace** اجازهٔ TCP به پورت ۸۰۸۰ NameApi را دارند. policy به خروجی (egress) دست نمی‌زند؛ بنابراین DNS و خروجی HelloApi محدود نشده‌اند. این قانون تنها زمانی اجرا می‌شود که CNI خوشه NetworkPolicy را پشتیبانی کند. `kubectl apply` موفق به‌تنهایی اثبات enforcement نیست. برای آزمون، از یک Pod موقت با label متفاوت به `name-api:8080` درخواست بزنید و نتیجه را با فراخوانی از HelloApi مقایسه کنید. در kind پیش‌فرض ممکن است نیاز به CNI سازگار جداگانه داشته باشید؛ وضعیت آن را پیش از نتیجه‌گیری بررسی کنید.

## ۳. تعداد Podها: HPA

`k8s/hpa.yaml` Deployment `hello-api` را بین یک تا چهار replica با هدف ۵۰٪ مصرف CPU نسبت به `requests.cpu: 50m` کنترل می‌کند. HPA برای metric منبع به Metrics Server نیاز دارد. `kubectl -n greetings-dev describe hpa hello-api` علت وضعیت را نشان می‌دهد. بار کم ممکن است هیچ افزایشی ایجاد نکند؛ برای دیدن scale واقعی باید بار کافی و metric سالم داشته باشید. اگر بار مصنوعی می‌سازید، آن را فقط در خوشهٔ آزمایشی انجام دهید. بعد از فعال‌سازی HPA، apply مجدد overlay که `replicas: 1` دارد ممکن است با کنترلر HPA بر سر شمار مطلوب رقابت کند؛ در استقرار واقعی مالکیت replica را مشخص کنید.

## ترتیب اجرا و پاک‌سازی

<div dir="ltr" align="left">

```powershell
kubectl config current-context
kubectl -n greetings-dev get deployment hello-api
kubectl kustomize examples/03-policy/k8s
kubectl apply -k examples/03-policy/k8s
kubectl -n greetings-dev get role,rolebinding,serviceaccount,networkpolicy,hpa
```

</div>

برای حذف فقط افزونه‌های این مثال: `kubectl delete -k examples/03-policy/k8s`. این فرمان namespace و برنامهٔ نمونهٔ ۱ را حذف نمی‌کند. اگر CNI یا Metrics Server ندارید، بخش RBAC را مستقل انجام دهید و policy/HPA را تا آماده‌شدن افزونه‌ها صرفاً رندر و مطالعه کنید.

## پرسش‌های سنجش

1. چرا RoleBinding بر ترافیک HTTP اثری ندارد؟ چون RBAC دسترسی به **API کوبرنتیز** است؛ NetworkPolicy ترافیک شبکهٔ Podها را کنترل می‌کند.
2. چرا داشتن policy در API الزاماً به معنی قطع اتصال نیست؟ چون اجرای آن به CNI وابسته است.
3. ۵۰٪ CPU در HPA برابر چه مقدار است؟ برای request برابر ۵۰m، هدف حدود ۲۵m در هر Pod است، نه نصف CPU Node.

</div>
