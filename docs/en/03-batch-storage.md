# Chapter 3: finite work, durable storage and special Pods

**Source:** `Module9/JobDemoConsoleApp`, `Module9/Yaml`, `Module10/Yaml`, `Module11/StatefulSets`, `Module11/DaemonSets`. **Goal:** choose a controller for the job and understand the limits of persistence.

**Implementation:** [report worker with Job, CronJob and PVC](../../examples/02-report-worker/README.en.md).

## 1. Job versus Deployment (Module9)

`JobDemoConsoleApp/Program.cs` prints a start message, waits ten seconds and prints completion. Argument `simulateError` throws. If `JOB_COMPLETION_INDEX` exists, it prints the index. A Deployment tries to keep a process running; a Job wants finite work to **finish**. `Yaml/Job.yaml` uses `restartPolicy: Never`, so a failed run is visible as a failed Pod and the Job controller may retry according to backoff. Uncomment `completions`, `parallelism`, `backoffLimit` or `ttlSecondsAfterFinished` one at a time; watch `kubectl get jobs,pods -n job-demo`. Indexed completion is useful when work is partitioned by index.

`Yaml/Cronjob.yaml` schedules a Job every minute, but the CronJob itself has no `metadata.namespace`. The Namespace object earlier in the file does not change the namespace of later documents. It can therefore land in `default`. Detect it with `kubectl get cronjob -A`; set `metadata.namespace: job-demo` or apply with `-n job-demo`. Scheduled jobs may overlap or repeat, so external side effects must be idempotent. For an email sender, use an operation ID to prevent duplicates.

## 2. PVCs and mounted volumes (Module10)

`PVC.yaml` requests 100Mi with `ReadWriteOnce` and StorageClass `standard`. `Busybox.yaml` attaches that claim as volume `storage` and mounts it at `/data`. `sleep infinity` keeps the Pod available for interactive file writes. Trace PVC → provisioner/volume → Pod volume → container mountPath. Without a StorageClass named `standard`, the claim stays Pending and the Pod cannot run. Inspect `kubectl get storageclass,pv,pvc -A` and `kubectl describe pvc busybox-pvc -n storage-demo`.

ReadWriteOnce is a node access mode, not a strict one-Pod rule; exact behavior depends on the driver. A PVC separates data from one Pod's lifetime but does not replace backups against disk loss, volume deletion or removal of a local cluster. [Lab 4](../../labs/README.md) is a new independent version of this idea.

## 3. StatefulSet and DaemonSet (Module11)

`StatefulSetDemo.yaml` defines a headless Service (`clusterIP: None`) and a three-replica StatefulSet. Pods receive ordered stable names `nginx-0` to `nginx-2`. `volumeClaimTemplates` produces a distinct claim for each Pod, so a recreated `nginx-1` can mount its own volume again. A Deployment instead manages interchangeable Pods without stable identities. Check `standard` StorageClass before applying, then `kubectl get pods,pvc -n statefulset-demo`.

`DaemonSetDemo.yaml` wants a Fluentd Pod on every eligible node. Its desired count follows eligible nodes rather than a fixed replica number. DaemonSets suit logging or networking agents. The sample's external image is old; verify availability and compatibility before running it. The manifest defines collectors, not a complete log delivery path to Elasticsearch.

## Choose the controller

| Work | Controller | Reason |
|---|---|---|
| Always-serving API | Deployment | replaceable replicas |
| One-time report | Job | completion matters |
| Nightly report | CronJob | scheduled Jobs |
| Database with stable per-replica volume | StatefulSet | identity and claim |
| Agent on each node | DaemonSet | node coverage |

**Question:** Can a Job guarantee an external payment happens exactly once? **No.** Retries and failures require an operation ID and idempotent application logic.

Read more: [Jobs](https://kubernetes.io/docs/concepts/workloads/controllers/job/), [CronJobs](https://kubernetes.io/docs/concepts/workloads/controllers/cron-jobs/), [persistent volumes](https://kubernetes.io/docs/concepts/storage/persistent-volumes/), [StatefulSets](https://kubernetes.io/docs/concepts/workloads/controllers/statefulset/).
