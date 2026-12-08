# Example 2: Job, CronJob, PVC and repeatable work

**Related supplied source:** `Module9/JobDemoConsoleApp`, `Module9/Yaml`, `Module10/Yaml`, `Module11/StatefulSets`. The new `ReportWorker/Program.cs` writes a text report for one date. It is a finite process, so a Job is appropriate; a Deployment would try to keep restarting it after completion.

## Code behavior

`REPORT_DATE` uses `yyyy-MM-dd`; when absent, the worker uses the current UTC date. `REPORT_OUTPUT_DIR` specifies the destination. `FileMode.CreateNew` creates `report-<date>.txt` only if absent. A second run for the same date prints `Already exists` and exits successfully without duplicating output. This demonstrates simple **idempotency on a shared volume**. Distributed concurrent writers or consequential external actions need stronger coordination and unique operation IDs.

Run locally from the repository root:

```powershell
$env:REPORT_DATE='2026-01-01'
$env:REPORT_OUTPUT_DIR='examples/02-report-worker/reports'
dotnet run --project examples/02-report-worker/ReportWorker/ReportWorker.csproj
dotnet run --project examples/02-report-worker/ReportWorker/ReportWorker.csproj
Get-Content examples/02-report-worker/reports/report-2026-01-01.txt
```

Expect `Created` once and `Already exists` on the second run. `reports/` is ignored by Git. Try an invalid date and observe exit code 2.

## Kubernetes objects

`k8s/storage.yaml` requests a 100Mi PVC named `reports`. A default StorageClass is needed; check `kubectl get storageclass`. `k8s/job.yaml` runs a Job with `backoffLimit: 2` and a fixed training date. The PVC is mounted at `/data`. `fsGroup: 1654` helps the non-root .NET container write to provisioned storage, depending on the storage driver. The separate `reader-job.yaml` mounts the same claim after the writer completes and prints its file. A PVC remains after Job completion, but is **not a backup**.

`k8s/cronjob.yaml` schedules daily at 02:00 UTC. `concurrencyPolicy: Forbid` prevents overlap among Jobs from that CronJob; it does not replace application idempotency or block an unrelated manually created Job. Its `timeZone` makes the schedule explicit. Learn the one-shot Job before enabling the CronJob.

## Run in a disposable cluster

Start Docker and use a `kind-awesome-k8s` cluster. Verify context and storage first:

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

The reader should print `Report for 2026-01-01`. A Pending PVC calls for `kubectl -n report-demo describe pvc reports`. For `Permission denied`, inspect fsGroup and the driver's behavior. For an image pull failure, confirm image loading and cluster name.

**Optional CronJob:** apply `examples/02-report-worker/k8s/cronjob.yaml`, then inspect `kubectl -n report-demo get cronjob,jobs`. To test immediately, run `kubectl -n report-demo create job report-now --from=cronjob/daily-report`. That Job produces a report for today's UTC date.

**Cleanup:** only on the disposable cluster, `kubectl delete namespace report-demo` removes the claim and potentially its underlying data.
