using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class FineTunes
    {
        private const string CostMessage = "任务提交成功。此任务训练费用不支持预估，请阅读文档谨慎评估。";
        private const string TextLoRaJobId = "ft-202611291620-3f11";
        private static readonly DateTime TextLoRaCreated = new(2026, 11, 29, 16, 20, 57);
        private const string TextCancelJobId = "ft-202611291700-cac5";
        private static readonly DateTime TextCancelCreated = new(2026, 11, 29, 17, 0, 11);

        // The first page with a page size of one: the account holds the two facechain portrait
        // jobs of the FaceChain cases.
        public static readonly RequestSnapshot<DashScopeFineTuneJobList> FirstNoSse = new(
            "list-fine-tunes",
            new DashScopeFineTuneJobList(
                "bbf0716a-ed65-9401-921c-be6577beaf0c",
                new DashScopeFineTuneJobPage(
                    1,
                    1,
                    2,
                    new List<DashScopeFineTuneJobOutput>
                    {
                        FaceChainJob(
                            "ft-202611211737-8a9a",
                            new DateTime(2026, 11, 21, 17, 37, 44),
                            new DateTime(2026, 11, 21, 17, 42, 14))
                    })));

        // The model filter of the official docs example with the default paging: both jobs.
        public static readonly RequestSnapshot<DashScopeFineTuneJobList> ByModelNoSse = new(
            "list-fine-tunes-by-model",
            new DashScopeFineTuneJobList(
                "58abb1b4-61d2-95da-ac7e-d957206e7be8",
                new DashScopeFineTuneJobPage(
                    1,
                    10,
                    2,
                    new List<DashScopeFineTuneJobOutput>
                    {
                        FaceChainJob(
                            "ft-202611211737-8a9a",
                            new DateTime(2026, 11, 21, 17, 37, 44),
                            new DateTime(2026, 11, 21, 17, 42, 14)),
                        FaceChainJob(
                            "ft-202611211731-c724",
                            new DateTime(2026, 11, 21, 17, 31, 2),
                            new DateTime(2026, 11, 21, 17, 35, 33))
                    })));

        // The training log of a succeeded facechain job, read without paging: the five lines of
        // the log.
        public static readonly RequestSnapshot<DashScopeFineTuneJobLogs> LogsNoSse = new(
            "get-fine-tune-logs",
            new DashScopeFineTuneJobLogs(
                "73af3d7f-4ce3-9de9-a611-df2c654f7bb2",
                new DashScopeFineTuneJobLogOutput(
                    5,
                    new List<string>
                    {
                        "2026-11-21 17:37:44,578 - INFO - The job is queuing.",
                        "2026-11-21 17:37:44,639 - INFO - job dequeued, start to fine-tune",
                        "2026-11-21 17:42:12,823 - INFO - finetune-job succeeded",
                        "2026-11-21 17:42:13,241 - INFO - training usage 1",
                        "2026-11-21 17:42:13,306 - INFO - ##FT_COMPLETE##"
                    })));

        // The same log read from the second line on, two lines at a time: the total still counts
        // every line of the log.
        public static readonly RequestSnapshot<DashScopeFineTuneJobLogs> LogsPagedNoSse = new(
            "get-fine-tune-logs-paged",
            new DashScopeFineTuneJobLogs(
                "8545abbe-ac08-98ad-bcc5-992619b04174",
                new DashScopeFineTuneJobLogOutput(
                    5,
                    new List<string>
                    {
                        "2026-11-21 17:37:44,639 - INFO - job dequeued, start to fine-tune",
                        "2026-11-21 17:42:12,823 - INFO - finetune-job succeeded"
                    })));

        // An unknown job is answered with status 404 on every route of the resource.
        public static readonly RequestSnapshot<DashScopeError> GetUnknownNoSse = new(
            "get-fine-tune-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "job ft-000000000000-0000 not found.",
                RequestId = "3e35c39c-fbf6-9367-84aa-54b2d6145a5b"
            });

        public static readonly RequestSnapshot<DashScopeError> CancelUnknownNoSse = new(
            "cancel-fine-tune-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "job ft-000000000000-0000 not found.",
                RequestId = "00e3be6b-c9ca-908e-bbc4-40818beb5009"
            });

        public static readonly RequestSnapshot<DashScopeError> DeleteUnknownNoSse = new(
            "delete-fine-tune-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "job ft-000000000000-0000 not found.",
                RequestId = "5111e8bb-6646-9598-93dd-bb27d13e5d25"
            });

        // The dataset file of the request does not exist: the service resolves the datasets when
        // the job is created and rejects it with status 400, no training starts.
        public static readonly RequestSnapshot<DashScopeCreateFineTuneJobRequest, DashScopeError>
            CreateUnknownDatasetNoSse = new(
                "create-fine-tune-unknown-dataset",
                UnknownDatasetRequest(),
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "Retrieve file 00000000-0000-0000-0000-000000000000 failed cause File not found.",
                    RequestId = "41cc3a4e-e3e0-9529-9542-30b006e29bdb"
                });

        // The create route is rate limited: the seventh request of a burst within a second was
        // answered with status 429, about two minutes later the same request got its 400. The
        // throttling error carries no request id.
        public static readonly RequestSnapshot<DashScopeCreateFineTuneJobRequest, DashScopeError>
            CreateRateLimitedNoSse = new(
                "create-fine-tune-rate-limited",
                UnknownDatasetRequest(),
                new DashScopeError
                {
                    Code = "Throttling.RateQuota",
                    Message = "Route requests rate limit exceeded, please try again later.",
                    RequestId = string.Empty
                });

        // A full parameter SFT job on qwen3.5-flash: the model needs a batch size of at least
        // 64, the request with 8 was rejected before any training started.
        public static readonly RequestSnapshot<DashScopeCreateFineTuneJobRequest, DashScopeError>
            CreateTextFlashInvalidBatchSizeNoSse = new(
                "create-fine-tune-text-flash-invalid-batch-size",
                FlashJobRequest(8),
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "Hyper parameters: batch_size need to be in range [64, 32768].",
                    RequestId = "9e22eabf-5232-93f8-a43e-29a57360369d"
                });

        // The same job with a valid batch size. The service filled more defaults into the hyper
        // parameters it echoes than for qwen3-8b: the learning rate, the modality and the
        // reasoning mode.
        public static readonly RequestSnapshot<DashScopeCreateFineTuneJobRequest, DashScopeFineTuneJob>
            CreateTextFlashNoSse = new(
                "create-fine-tune-text-flash",
                FlashJobRequest(64),
                new DashScopeFineTuneJob(
                    "3121a512-d6cb-9d2f-a945-aa0c009b3365",
                    FlashJob(
                        DashScopeTaskStatus.Pending,
                        "任务提交成功。此任务训练费用不支持预估，请阅读文档谨慎评估。")));

        // The flash job once it succeeded, 50 minutes after it was created and 32 minutes after
        // its single training step: 5,349 tokens, one checkpoint. The lookups echo one more hyper
        // parameter than the create answer, `is_vl`, and no start time was ever answered.
        public static readonly RequestSnapshot<DashScopeFineTuneJob> GetTextFlashSucceededNoSse = new(
            "get-fine-tune-text-flash-succeeded",
            new DashScopeFineTuneJob(
                "921693c2-f02b-913c-9ef6-fbaf019e044e",
                FlashJob(DashScopeTaskStatus.Running, null) with
                {
                    Status = DashScopeTaskStatus.Succeeded,
                    HyperParameters = LookedUpFlashHyperParameters(),
                    EndTime = new DateTime(2026, 11, 29, 18, 54, 18),
                    Usage = 5349,
                    OutputCnt = 1
                }));

        // The complete log of the flash job: the data processing twice, the dataset info, its
        // single training step with the evaluation, and the final accounting. The last three
        // lines are logged out of order by the service.
        public static readonly RequestSnapshot<DashScopeFineTuneJobLogs> GetTextFlashLogsNoSse = new(
            "get-fine-tune-text-flash-logs",
            new DashScopeFineTuneJobLogs(
                "eba79a3e-4f3a-9303-99bf-6995ca21b58b",
                new DashScopeFineTuneJobLogOutput(
                    11,
                    new List<string>
                    {
                        "2026-11-29 18:06:48,147 - INFO - data process succeeded, start to fine-tune",
                        "2026-11-29 18:12:41,724 - INFO - data process succeeded, start to fine-tune",
                        " Fine-tune started",
                        " dataset info: {'train_dataset': {'total': 7516, 'mean': 83.5111111111111, 'std': 6.344279040459198, 'min': 72, 'max': 104, 'size': 90}, 'val_dataset': {'total': 799, 'mean': 79.9, 'std': 4.158124577258358, 'min': 75, 'max': 87, 'size': 10}, 'final_dataset': {'total': 7516, 'mean': 83.5111111111111, 'std': 6.344279040459198, 'min': 72, 'max': 104, 'size': 90}, 'total_token': 7516}",
                        " {'step': 1, 'learning_rate': 0.0, 'consumed_train_samples': 64, 'global_step/max_steps': '1/1', 'grad_norm': 34.41797256, 'loss': 1.8948, 'consumed_train_tokens': 5349}",
                        " {'step': 1, 'eval_loss': 1.9558, 'eval_acc': 0.5551}",
                        " Actual number of consumed tokens is 5349!",
                        " Fine-tune succeeded!",
                        "2026-11-29 18:54:18,530 - INFO - training usage 5349",
                        "2026-11-29 18:54:18,046 - INFO - finetune-job succeeded",
                        "2026-11-29 18:54:18,547 - INFO - ##FT_COMPLETE##"
                    })));

        // A full parameter SFT job on an uploaded dataset, answered in the pending status when it
        // was created and in the running status a few seconds later. The job was named when it was
        // created, the suffix went into the id of the tuned model, and the service filled the
        // default learning rate into the hyper parameters it echoes.
        public static readonly RequestSnapshot<DashScopeCreateFineTuneJobRequest, DashScopeFineTuneJob>
            CreateTextSftNoSse = new(
                "create-fine-tune-text-sft",
                new DashScopeCreateFineTuneJobRequest
                {
                    Model = "qwen3-8b",
                    TrainingType = "sft",
                    TrainingDatasets = new List<DashScopeFineTuneDataset> { FineTuneDataset() },
                    HyperParameters = new Dictionary<string, object?>
                    {
                        ["n_epochs"] = 2,
                        ["batch_size"] = 8,
                        ["max_length"] = 2048
                    },
                    JobName = "sdk-text-sft",
                    FinetunedOutputSuffix = "sdkcnb"
                },
                new DashScopeFineTuneJob(
                    "d461622a-ca0b-9f34-8db6-dd5245af2548",
                    TextSftJob(DashScopeTaskStatus.Pending, "任务提交成功。此任务训练费用不支持预估，请阅读文档谨慎评估。")));

        public static readonly RequestSnapshot<DashScopeFineTuneJob> GetTextSftRunningNoSse = new(
            "get-fine-tune-text-running",
            new DashScopeFineTuneJob(
                "d112399f-0ac2-9927-abdf-d9b02ac910a4",
                TextSftJob(DashScopeTaskStatus.Running, null)));

        // The SFT job once it succeeded, 50 minutes after it was created: 100 samples over two
        // epochs consumed 16,860 tokens, and it saved two checkpoints.
        public static readonly RequestSnapshot<DashScopeFineTuneJob> GetTextSftSucceededNoSse = new(
            "get-fine-tune-sft-succeeded",
            new DashScopeFineTuneJob(
                "4fc9d73c-1fc5-9ed4-bc8d-a3ca9457b3eb",
                TextSftJob(DashScopeTaskStatus.Running, null) with
                {
                    Status = DashScopeTaskStatus.Succeeded,
                    EndTime = new DateTime(2026, 11, 29, 17, 10, 41),
                    Usage = 16860,
                    OutputCnt = 2
                }));

        // The complete log of the succeeded SFT job: the data processing twice, the dataset
        // info, one line per training step, two evaluations and the final accounting.
        public static readonly RequestSnapshot<DashScopeFineTuneJobLogs> GetTextSftLogsNoSse = new(
            "get-fine-tune-sft-logs",
            new DashScopeFineTuneJobLogs(
                "f5e13c40-9aa6-9dcf-a2fc-4469b144ff6a",
                new DashScopeFineTuneJobLogOutput(
                    37,
                    new List<string>
                    {
                        "2026-11-29 16:22:53,261 - INFO - data process succeeded, start to fine-tune",
                        "2026-11-29 16:36:23,163 - INFO - data process succeeded, start to fine-tune",
                        " Fine-tune started",
                        " dataset info: {'train_dataset': {'total': 8249, 'mean': 91.65555555555555, 'std': 6.630168610410231, 'min': 79, 'max': 114, 'size': 90}, 'val_dataset': {'total': 876, 'mean': 87.6, 'std': 4.31740662898458, 'min': 82, 'max': 96, 'size': 10}, 'final_dataset': {'total': 8249, 'mean': 91.65555555555555, 'std': 6.630168610410231, 'min': 79, 'max': 114, 'size': 90}, 'total_token': 8249}",
                        "{'loss': 3.796875, 'grad_norm': 104.47632995037512, 'learning_rate': 9.957224306869053e-06, 'epoch': 0.08695652173913043, 'consumed_train_tokens': 1454, 'step': 1}",
                        "{'loss': 2.220703125, 'grad_norm': 41.87653624605657, 'learning_rate': 9.829629131445342e-06, 'epoch': 0.17391304347826086, 'consumed_train_tokens': 2908, 'step': 2}",
                        "{'loss': 1.29345703125, 'grad_norm': 20.73365588570872, 'learning_rate': 9.619397662556434e-06, 'epoch': 0.2608695652173913, 'consumed_train_tokens': 4364, 'step': 3}",
                        "{'loss': 1.033203125, 'grad_norm': 11.753876225575599, 'learning_rate': 9.330127018922195e-06, 'epoch': 0.34782608695652173, 'consumed_train_tokens': 5870, 'step': 4}",
                        "{'loss': 0.802734375, 'grad_norm': 11.393835156261614, 'learning_rate': 8.966766701456177e-06, 'epoch': 0.43478260869565216, 'consumed_train_tokens': 7342, 'step': 5}",
                        "{'loss': 0.94378662109375, 'grad_norm': 15.583482378046744, 'learning_rate': 8.535533905932739e-06, 'epoch': 0.5217391304347826, 'consumed_train_tokens': 8850, 'step': 6}",
                        "{'loss': 0.43170166015625, 'grad_norm': 8.757842569233734, 'learning_rate': 8.043807145043604e-06, 'epoch': 0.6086956521739131, 'consumed_train_tokens': 10326, 'step': 7}",
                        "{'loss': 0.447235107421875, 'grad_norm': 12.995561727190765, 'learning_rate': 7.500000000000001e-06, 'epoch': 0.6956521739130435, 'consumed_train_tokens': 11794, 'step': 8}",
                        "{'loss': 0.33599853515625, 'grad_norm': 12.8506880308416, 'learning_rate': 6.913417161825449e-06, 'epoch': 0.782608695652174, 'consumed_train_tokens': 13266, 'step': 9}",
                        "{'loss': 0.07863330841064453, 'grad_norm': 4.977670736145953, 'learning_rate': 6.294095225512604e-06, 'epoch': 0.8695652173913043, 'consumed_train_tokens': 14696, 'step': 10}",
                        "{'loss': 0.15213775634765625, 'grad_norm': 42.222635845354496, 'learning_rate': 5.65263096110026e-06, 'epoch': 0.9565217391304348, 'consumed_train_tokens': 16142, 'step': 11}",
                        "{'loss': 0.1396484375, 'grad_norm': 8.30031775402968, 'learning_rate': 5e-06, 'epoch': 1.0, 'consumed_train_tokens': 16860, 'step': 12}",
                        "{'eval_loss': 0.1213938370347023, 'eval_runtime': 1.1463, 'eval_samples_per_second': 8.723, 'eval_steps_per_second': 1.745, 'epoch': 1.0, 'eval_acc': 0.9848484848484849, 'step': 12}",
                        "{'loss': 0.029745101928710938, 'grad_norm': 2.6068523857984403, 'learning_rate': 4.347369038899744e-06, 'epoch': 1.0869565217391304, 'consumed_train_tokens': 18340, 'step': 13}",
                        "{'loss': 0.023084640502929688, 'grad_norm': 3.5725656742600385, 'learning_rate': 3.705904774487396e-06, 'epoch': 1.1739130434782608, 'consumed_train_tokens': 19780, 'step': 14}",
                        "{'loss': 0.0450592041015625, 'grad_norm': 5.39264704746813, 'learning_rate': 3.0865828381745515e-06, 'epoch': 1.2608695652173914, 'consumed_train_tokens': 21210, 'step': 15}",
                        "{'loss': 0.007412850856781006, 'grad_norm': 2.2042606002780873, 'learning_rate': 2.5000000000000015e-06, 'epoch': 1.3478260869565217, 'consumed_train_tokens': 22616, 'step': 16}",
                        "{'loss': 0.038468360900878906, 'grad_norm': 6.50470660230645, 'learning_rate': 1.956192854956397e-06, 'epoch': 1.434782608695652, 'consumed_train_tokens': 24068, 'step': 17}",
                        "{'loss': 0.0006837248802185059, 'grad_norm': 0.1466837826042895, 'learning_rate': 1.4644660940672628e-06, 'epoch': 1.5217391304347827, 'consumed_train_tokens': 25530, 'step': 18}",
                        "{'loss': 0.0004773139953613281, 'grad_norm': 0.09486478610088188, 'learning_rate': 1.0332332985438248e-06, 'epoch': 1.608695652173913, 'consumed_train_tokens': 26954, 'step': 19}",
                        "{'loss': 0.0006508827209472656, 'grad_norm': 0.11269968744939675, 'learning_rate': 6.698729810778065e-07, 'epoch': 1.6956521739130435, 'consumed_train_tokens': 28444, 'step': 20}",
                        "{'loss': 0.0010013580322265625, 'grad_norm': 0.20685130554931946, 'learning_rate': 3.8060233744356634e-07, 'epoch': 1.7826086956521738, 'consumed_train_tokens': 29946, 'step': 21}",
                        "{'loss': 0.0007879734039306641, 'grad_norm': 0.2355023837376522, 'learning_rate': 1.7037086855465902e-07, 'epoch': 1.8695652173913042, 'consumed_train_tokens': 31462, 'step': 22}",
                        "{'loss': 0.0005872249603271484, 'grad_norm': 0.12135724177396166, 'learning_rate': 4.2775693130948094e-08, 'epoch': 1.9565217391304348, 'consumed_train_tokens': 32942, 'step': 23}",
                        "{'loss': 0.00029397010803222656, 'grad_norm': 0.05375337521708037, 'learning_rate': 0.0, 'epoch': 2.0, 'consumed_train_tokens': 33720, 'step': 24}",
                        "{'eval_loss': 0.0017465153941884637, 'eval_runtime': 1.1494, 'eval_samples_per_second': 8.7, 'eval_steps_per_second': 1.74, 'epoch': 2.0, 'eval_acc': 1.0, 'step': 24}",
                        "{'eval_loss': 0.0017465153941884637, 'eval_runtime': 1.1959, 'eval_samples_per_second': 8.362, 'eval_steps_per_second': 1.672, 'epoch': 2.0, 'eval_acc': 1.0, 'step': 24}",
                        "{'train_runtime': 178.1526, 'train_samples_per_second': 1.01, 'train_steps_per_second': 0.135, 'train_loss': 0.49268194536368054, 'epoch': 2.0, 'consumed_train_tokens': 33720, 'step': 24}",
                        " Actual number of consumed tokens is 16860!",
                        " Fine-tune succeeded!",
                        "2026-11-29 17:10:41,685 - INFO - finetune-job succeeded",
                        "2026-11-29 17:10:42,156 - INFO - training usage 16860",
                        "2026-11-29 17:10:42,169 - INFO - ##FT_COMPLETE##",
                    })));

        // The log of the running job is still empty.
        public static readonly RequestSnapshot<DashScopeFineTuneJobLogs> GetTextSftLogsRunningNoSse = new(
            "get-fine-tune-text-logs-running",
            new DashScopeFineTuneJobLogs(
                "f2db5fd2-b798-934b-b04d-8e811e08ca12",
                new DashScopeFineTuneJobLogOutput(0, new List<string>())));

        // A LoRA job on the same dataset. It was created while the SFT job above was running and
        // was running itself a few seconds later: the service trains several jobs of an account at
        // the same time.
        public static readonly RequestSnapshot<DashScopeCreateFineTuneJobRequest, DashScopeFineTuneJob>
            CreateTextLoraNoSse = new(
                "create-fine-tune-text-lora",
                new DashScopeCreateFineTuneJobRequest
                {
                    Model = "qwen3-8b",
                    TrainingType = "efficient_sft",
                    TrainingDatasets = new List<DashScopeFineTuneDataset> { FineTuneDataset() },
                    HyperParameters = LoRaHyperParameters(),
                    JobName = "sdk-text-lora"
                },
                new DashScopeFineTuneJob(
                    "321715eb-4fb8-9f35-898c-a88fc34ffae7",
                    LoRaJob(TextLoRaJobId, "sdk-text-lora", TextLoRaCreated, CostMessage)));

        public static readonly RequestSnapshot<DashScopeFineTuneJob> GetTextLoraRunningNoSse = new(
            "get-fine-tune-lora-running",
            new DashScopeFineTuneJob(
                "f4698bf3-689a-9d09-b95c-f7ad563ae24d",
                LoRaJob(TextLoRaJobId, "sdk-text-lora", TextLoRaCreated, null) with
                {
                    Status = DashScopeTaskStatus.Running
                }));

        // The LoRA job once it succeeded, 34 minutes after it was created: the tokens it
        // consumed, the end time, and the upper bound of checkpoints lowered from two to one
        // while it ran.
        public static readonly RequestSnapshot<DashScopeFineTuneJob> GetTextLoraSucceededNoSse = new(
            "get-fine-tune-lora-succeeded",
            new DashScopeFineTuneJob(
                "4921e935-8599-9bec-af39-9510de8018ca",
                SucceededLoRaJob()));

        // The complete log of the succeeded LoRA job: the data processing twice, the dataset
        // info, one line per training step, the evaluation and the final accounting.
        public static readonly RequestSnapshot<DashScopeFineTuneJobLogs> GetTextLoraLogsNoSse = new(
            "get-fine-tune-lora-logs",
            new DashScopeFineTuneJobLogs(
                "fd9583e1-a702-9e8c-bf92-fa9b7b9fc0ed",
                new DashScopeFineTuneJobLogOutput(
                    23,
                    new List<string>
                    {
                        "2026-11-29 16:23:22,507 - INFO - data process succeeded, start to fine-tune",
                        "2026-11-29 16:36:23,162 - INFO - data process succeeded, start to fine-tune",
                        " Fine-tune started",
                        " dataset info: {'train_dataset': {'total': 8249, 'mean': 91.65555555555555, 'std': 6.630168610410231, 'min': 79, 'max': 114, 'size': 90}, 'val_dataset': {'total': 876, 'mean': 87.6, 'std': 4.31740662898458, 'min': 82, 'max': 96, 'size': 10}, 'final_dataset': {'total': 8249, 'mean': 91.65555555555555, 'std': 6.630168610410231, 'min': 79, 'max': 114, 'size': 90}, 'total_token': 8249}",
                        "{'loss': 3.664743423461914, 'grad_norm': 6.586299896240234, 'learning_rate': 0.0002939239460421746, 'epoch': 0.09090909090909091, 'consumed_train_tokens': 739, 'step': 1}",
                        "{'loss': 2.671271800994873, 'grad_norm': 4.165641784667969, 'learning_rate': 0.0002761880299246772, 'epoch': 0.18181818181818182, 'consumed_train_tokens': 1488, 'step': 2}",
                        "{'loss': 1.4444711208343506, 'grad_norm': 1.465734601020813, 'learning_rate': 0.00024822911009179276, 'epoch': 0.2727272727272727, 'consumed_train_tokens': 2243, 'step': 3}",
                        "{'loss': 1.5133696794509888, 'grad_norm': 6.063532829284668, 'learning_rate': 0.00021231225195028297, 'epoch': 0.36363636363636365, 'consumed_train_tokens': 2957, 'step': 4}",
                        "{'loss': 1.3806474208831787, 'grad_norm': 1.0320614576339722, 'learning_rate': 0.00017134722574099276, 'epoch': 0.45454545454545453, 'consumed_train_tokens': 3673, 'step': 5}",
                        "{'loss': 1.1043405532836914, 'grad_norm': 0.9492678046226501, 'learning_rate': 0.00012865277425900724, 'epoch': 0.5454545454545454, 'consumed_train_tokens': 4391, 'step': 6}",
                        "{'loss': 0.9738863706588745, 'grad_norm': 0.9274200201034546, 'learning_rate': 8.768774804971705e-05, 'epoch': 0.6363636363636364, 'consumed_train_tokens': 5114, 'step': 7}",
                        "{'loss': 0.7764739990234375, 'grad_norm': 0.9531168341636658, 'learning_rate': 5.1770889908207245e-05, 'epoch': 0.7272727272727273, 'consumed_train_tokens': 5856, 'step': 8}",
                        "{'loss': 0.9377356767654419, 'grad_norm': 1.1040377616882324, 'learning_rate': 2.38119700753228e-05, 'epoch': 0.8181818181818182, 'consumed_train_tokens': 6609, 'step': 9}",
                        "{'loss': 0.7238532304763794, 'grad_norm': 1.015437126159668, 'learning_rate': 6.076053957825411e-06, 'epoch': 0.9090909090909091, 'consumed_train_tokens': 7357, 'step': 10}",
                        "{'loss': 0.8693017959594727, 'grad_norm': 1.2446600198745728, 'learning_rate': 0.0, 'epoch': 1.0, 'consumed_train_tokens': 8055, 'step': 11}",
                        "{'eval_loss': 0.7851127982139587, 'eval_runtime': 0.3781, 'eval_samples_per_second': 26.447, 'eval_steps_per_second': 7.934, 'epoch': 1.0, 'eval_acc': 0.7936170212765957, 'step': 11}",
                        "{'eval_loss': 0.7851127982139587, 'eval_runtime': 0.3764, 'eval_samples_per_second': 26.567, 'eval_steps_per_second': 7.97, 'epoch': 1.0, 'eval_acc': 0.7936170212765957, 'step': 11}",
                        "{'train_runtime': 15.7277, 'train_samples_per_second': 5.722, 'train_steps_per_second': 0.699, 'train_loss': 1.4600086428902366, 'epoch': 1.0, 'consumed_train_tokens': 8055, 'step': 11}",
                        " Actual number of consumed tokens is 8055!",
                        " Fine-tune succeeded!",
                        "2026-11-29 16:55:08,481 - INFO - finetune-job succeeded",
                        "2026-11-29 16:55:08,968 - INFO - ##FT_COMPLETE##",
                        "2026-11-29 16:55:08,952 - INFO - training usage 8055",
                    })));

        // A third job, a second LoRA job, cancelled while it ran. Twelve seconds after it was
        // created it was running already, the cancel was accepted, and the job spent about three
        // minutes in the canceling status. No training happened: the usage is zero.
        public static readonly RequestSnapshot<DashScopeCreateFineTuneJobRequest, DashScopeFineTuneJob>
            CreateTextCancelNoSse = new(
                "create-fine-tune-text-cancel",
                new DashScopeCreateFineTuneJobRequest
                {
                    Model = "qwen3-8b",
                    TrainingType = "efficient_sft",
                    TrainingDatasets = new List<DashScopeFineTuneDataset> { FineTuneDataset() },
                    HyperParameters = LoRaHyperParameters(),
                    JobName = "sdk-text-cancel"
                },
                new DashScopeFineTuneJob(
                    "82304cbe-dd6c-977c-8424-cf871cbc40ff",
                    LoRaJob(TextCancelJobId, "sdk-text-cancel", TextCancelCreated, CostMessage)));

        public static readonly RequestSnapshot<DashScopeFineTuneJob> GetTextCancelRunningNoSse = new(
            "get-fine-tune-cancel-running",
            new DashScopeFineTuneJob(
                "6d30b015-4ab2-91e0-95fe-f69eb8b76f6c",
                LoRaJob(TextCancelJobId, "sdk-text-cancel", TextCancelCreated, null) with
                {
                    Status = DashScopeTaskStatus.Running
                }));

        // The cancel of the running job was accepted.
        public static readonly RequestSnapshot<DashScopeFineTuneJobActionResult> CancelNoSse = new(
            "cancel-fine-tune",
            new DashScopeFineTuneJobActionResult(
                "31159aae-d147-9274-90c5-f12f19ac58aa",
                new DashScopeFineTuneJobActionOutput("success")));

        public static readonly RequestSnapshot<DashScopeFineTuneJob> GetTextCancelingNoSse = new(
            "get-fine-tune-canceling",
            new DashScopeFineTuneJob(
                "59ccbf61-4ad7-947d-b847-ff4feefbfdd1",
                LoRaJob(TextCancelJobId, "sdk-text-cancel", TextCancelCreated, null) with
                {
                    Status = DashScopeTaskStatus.Canceling
                }));

        public static readonly RequestSnapshot<DashScopeFineTuneJob> GetTextCanceledNoSse = new(
            "get-fine-tune-canceled",
            new DashScopeFineTuneJob(
                "ab4f9856-d107-96c7-97b5-4e14926ad1c4",
                CanceledJob()));

        // The log of the cancelled job holds the final accounting only.
        public static readonly RequestSnapshot<DashScopeFineTuneJobLogs> GetTextCanceledLogsNoSse = new(
            "get-fine-tune-canceled-logs",
            new DashScopeFineTuneJobLogs(
                "75aa2d21-a180-9c91-94d4-a52ceb4d4675",
                new DashScopeFineTuneJobLogOutput(
                    2,
                    new List<string>
                    {
                        "2026-11-29 17:03:32,464 - INFO - training usage 0",
                        "2026-11-29 17:03:32,494 - INFO - ##FT_COMPLETE##"
                    })));

        // A job that reached a final status cannot be cancelled again.
        public static readonly RequestSnapshot<DashScopeError> CancelCanceledNoSse = new(
            "cancel-fine-tune-canceled",
            new DashScopeError
            {
                Code = "UnsupportedOperation",
                Message = "The fine-tune job can not be canceled because it is succeeded or failed",
                RequestId = "59a5a024-185f-9660-b352-a015c6cb021a"
            });

        // A cancelled job can be deleted.
        public static readonly RequestSnapshot<DashScopeFineTuneJobActionResult> DeleteNoSse = new(
            "delete-fine-tune",
            new DashScopeFineTuneJobActionResult(
                "d0e0b7f2-a0e0-9fae-a195-c970f6125606",
                new DashScopeFineTuneJobActionOutput("success")));

        // The deletion takes the job out of the list at once and empties its checkpoints, but
        // the lookup by id kept answering it: this is the capture of a minute later, unchanged.
        public static readonly RequestSnapshot<DashScopeFineTuneJob> GetAfterDeleteNoSse = new(
            "get-fine-tune-after-delete",
            new DashScopeFineTuneJob("d8784e63-474e-9cf2-98e9-2ccd0063cf4d", CanceledJob()));

        // The jobs of the account, the newest first, right after the cancelled job was deleted:
        // the image job and the SFT job are running, carrying the estimated end time and the
        // number of checkpoints saved so far, and the LoRA job succeeded.
        public static readonly RequestSnapshot<DashScopeFineTuneJobList> AccountNoSse = new(
            "list-fine-tunes-account",
            new DashScopeFineTuneJobList(
                "568af7d4-2f90-9b9b-9991-520448a14ca9",
                new DashScopeFineTuneJobPage(
                    1,
                    20,
                    5,
                    new List<DashScopeFineTuneJobOutput>
                    {
                        ImageJob(DashScopeTaskStatus.Running, null),
                        SucceededLoRaJob(),
                        TextSftJob(DashScopeTaskStatus.Running, null) with
                        {
                            EndTime = new DateTime(2026, 11, 29, 16, 51, 47),
                            OutputCnt = 2
                        },
                        FaceChainJob(
                            "ft-202611211737-8a9a",
                            new DateTime(2026, 11, 21, 17, 37, 44),
                            new DateTime(2026, 11, 21, 17, 42, 14)),
                        FaceChainJob(
                            "ft-202611211731-c724",
                            new DateTime(2026, 11, 21, 17, 31, 2),
                            new DateTime(2026, 11, 21, 17, 35, 33))
                    })));

        // An image generation job: the training set and the validation set are two zips uploaded
        // with the purpose fine-tune, passed as file ids. The service echoes every hyper
        // parameter and answers both dataset lists as empty.
        public static readonly RequestSnapshot<DashScopeCreateFineTuneJobRequest, DashScopeFineTuneJob>
            CreateImageNoSse = new(
                "create-fine-tune-image",
                new DashScopeCreateFineTuneJobRequest
                {
                    Model = "qwen-image-2.0",
                    TrainingType = "efficient_sft",
                    TrainingFileIds = new List<string> { "7ed05ae9-fd84-40bb-9e8f-a62bf8a5d09e" },
                    ValidationFileIds = new List<string> { "7a0e86ae-a534-48a3-b7e0-4235d52ca54e" },
                    HyperParameters = new Dictionary<string, object?>
                    {
                        ["n_epochs"] = 2,
                        ["eval_epochs"] = 1,
                        ["batch_size"] = 8,
                        ["learning_rate"] = 5E-05,
                        ["generation_type"] = "t2i",
                        ["max_pixels"] = "1k",
                        ["val_img_size"] = "1k",
                        ["gradient_clip"] = 0.5,
                        ["weight_decay"] = 0.02,
                        ["lora_rank"] = 32,
                        ["save_total_limit"] = 10
                    },
                    JobName = "sdk-image-lora"
                },
                new DashScopeFineTuneJob(
                    "f78ee8ef-c93f-9629-bb18-5b20082f9ad6",
                    ImageJob(DashScopeTaskStatus.Pending, "任务提交成功。此任务训练费用不支持预估，请阅读文档谨慎评估。")));

        public static readonly RequestSnapshot<DashScopeFineTuneJob> GetImageRunningNoSse = new(
            "get-fine-tune-image-running",
            new DashScopeFineTuneJob(
                "1f82af33-e71b-95aa-b469-22039d1a5de0",
                ImageJob(DashScopeTaskStatus.Running, null)));

        // The image job once it succeeded, 37 minutes after it was created: 24 images over two
        // epochs consumed 198,912 tokens, and it produced two validated checkpoints.
        public static readonly RequestSnapshot<DashScopeFineTuneJob> GetImageSucceededNoSse = new(
            "get-fine-tune-image-succeeded",
            new DashScopeFineTuneJob(
                "915db9c7-aa86-9d83-89bb-3735ca281133",
                ImageJob(DashScopeTaskStatus.Running, null) with
                {
                    Status = DashScopeTaskStatus.Succeeded,
                    EndTime = new DateTime(2026, 11, 29, 17, 17, 38),
                    Usage = 198912,
                    OutputCnt = 2
                }));

        // The last four lines of the image job's log of 72 lines, read from the 69th line on:
        // the validation of the last checkpoint, the training totals, the success.
        public static readonly RequestSnapshot<DashScopeFineTuneJobLogs> GetImageLogsPagedNoSse = new(
            "get-fine-tune-image-logs",
            new DashScopeFineTuneJobLogs(
                "117451f8-3d93-9ceb-a029-38a153593487",
                new DashScopeFineTuneJobLogOutput(
                    72,
                    new List<string>
                    {
                        " {\"step\":6,\"epoch\":2,\"results_path\":\"/tuatara-repo/artifacts/cognitive/models/qwen-image-2.0-ft-202611291639-892f/lora_part/validation/checkpoint-6\",\"event\":\"eval_done\"}",
                        " {\"total_steps\":6,\"consumed_train_tokens\":198912,\"checkpoint_dir\":\"/tuatara-repo/artifacts/cognitive/models/qwen-image-2.0-ft-202611291639-892f/lora_part/checkpoints\",\"training_result_path\":\"/mnt/datasets/artifacts/cognitive/result/ft-202611291639-892f/training_result.jsonl\",\"validation_dir\":\"/tuatara-repo/artifacts/cognitive/models/qwen-image-2.0-ft-202611291639-892f/lora_part/validation\",\"event\":\"done\"}",
                        "2026-11-29 17:17:38,850 - INFO - finetune-job succeeded",
                        "2026-11-29 17:17:39,382 - INFO - ##FT_COMPLETE##",
                    })));

        // The image generation job. The cost message is only answered when the job is created.
        private static DashScopeFineTuneJobOutput ImageJob(DashScopeTaskStatus status, string? costMessage)
        {
            return new DashScopeFineTuneJobOutput
            {
                JobId = "ft-202611291639-892f",
                JobName = "sdk-image-lora",
                Status = status,
                FinetunedOutput = "qwen-image-2.0-ft-202611291639-892f",
                Model = "qwen-image-2.0",
                BaseModel = "qwen-image-2.0",
                TrainingFileIds = new List<string> { "7ed05ae9-fd84-40bb-9e8f-a62bf8a5d09e" },
                ValidationFileIds = new List<string> { "7a0e86ae-a534-48a3-b7e0-4235d52ca54e" },
                TrainingDatasets = new List<DashScopeFineTuneDataset>(),
                ValidationDatasets = new List<DashScopeFineTuneDataset>(),
                EvaluationDatasets = new List<string>(),
                HyperParameters = new Dictionary<string, object?>
                {
                    ["n_epochs"] = 2,
                    ["eval_epochs"] = 1,
                    ["batch_size"] = 8,
                    ["learning_rate"] = 5E-05,
                    ["generation_type"] = "t2i",
                    ["max_pixels"] = "1k",
                    ["val_img_size"] = "1k",
                    ["gradient_clip"] = 0.5,
                    ["weight_decay"] = 0.02,
                    ["lora_rank"] = 32,
                    ["save_total_limit"] = 10
                },
                CostMessage = costMessage,
                TrainingType = "efficient_sft",
                CreateTime = new DateTime(2026, 11, 29, 16, 39, 55),
                UserIdentity = "1493478651020171",
                Modifier = "1493478651020171",
                Creator = "1493478651020171",
                Group = "llm",
                ModelName = "sdk-image-lora",
                MaxOutputCnt = 10,
                ChargeType = "token",
                Priority = "L3"
            };
        }

        // The dataset of the text generation jobs: a file uploaded with the purpose fine-tune.
        private static DashScopeFineTuneDataset FineTuneDataset()
            => new("file_id", FileId: "e19f1c02-7571-412e-8da6-91bdf672af67");

        // The same dataset as the service echoes it: the undeclared mount source is answered
        // explicitly, while it is left out of the request.
        private static List<DashScopeFineTuneDataset> EchoedFineTuneDataset()
            => new() { FineTuneDataset() with { DeclaredMountSource = false } };

        // The request of a full parameter SFT job on qwen3.5-flash, one epoch on the dataset.
        private static DashScopeCreateFineTuneJobRequest FlashJobRequest(int batchSize)
        {
            return new DashScopeCreateFineTuneJobRequest
            {
                Model = "qwen3.5-flash-2026-02-23",
                TrainingType = "sft",
                TrainingDatasets = new List<DashScopeFineTuneDataset> { FineTuneDataset() },
                HyperParameters = new Dictionary<string, object?>
                {
                    ["n_epochs"] = 1,
                    ["batch_size"] = batchSize,
                    ["max_length"] = 2048
                },
                JobName = "sdk-text-flash"
            };
        }

        // The full parameter SFT job on qwen3.5-flash. The cost message is only answered when
        // the job is created.
        private static DashScopeFineTuneJobOutput FlashJob(DashScopeTaskStatus status, string? costMessage)
        {
            return new DashScopeFineTuneJobOutput
            {
                JobId = "ft-202611291803-8ffb",
                JobName = "sdk-text-flash",
                Status = status,
                FinetunedOutput = "qwen3.5-flash-2026-02-23-ft-202611291803-8ffb",
                Model = "qwen3.5-flash-2026-02-23",
                BaseModel = "qwen3.5-flash-2026-02-23",
                TrainingFileIds = new List<string>(),
                ValidationFileIds = new List<string>(),
                TrainingDatasets = EchoedFineTuneDataset(),
                ValidationDatasets = new List<DashScopeFineTuneDataset>(),
                EvaluationDatasets = new List<string>(),
                HyperParameters = new Dictionary<string, object?>
                {
                    ["n_epochs"] = 1,
                    ["batch_size"] = 64,
                    ["max_length"] = 2048,
                    ["learning_rate"] = "1e-5",
                    ["modality"] = "text",
                    ["reasoning_mode"] = "instruct"
                },
                CostMessage = costMessage,
                ChargeType = "token",
                Priority = "L3",
                TrainingType = "sft",
                CreateTime = new DateTime(2026, 11, 29, 18, 3, 54),
                UserIdentity = "1493478651020171",
                Modifier = "1493478651020171",
                Creator = "1493478651020171",
                Group = "llm",
                ModelName = "sdk-text-flash",
                MaxOutputCnt = 1
            };
        }

        // The hyper parameters of the flash job as its lookups echo them: one more default than
        // the create answer carries, `is_vl`.
        private static Dictionary<string, object?> LookedUpFlashHyperParameters()
        {
            var parameters = FlashJob(DashScopeTaskStatus.Running, null).HyperParameters!;
            parameters["is_vl"] = "false";
            return parameters;
        }

        // The full parameter SFT job. The cost message is only answered when the job is created.
        private static DashScopeFineTuneJobOutput TextSftJob(DashScopeTaskStatus status, string? costMessage)
        {
            return new DashScopeFineTuneJobOutput
            {
                JobId = "ft-202611291620-0c17",
                JobName = "sdk-text-sft",
                Status = status,
                FinetunedOutput = "qwen3-8b-sdkcnb-ft-202611291620-0c17",
                Model = "qwen3-8b",
                BaseModel = "qwen3-8b",
                TrainingFileIds = new List<string>(),
                ValidationFileIds = new List<string>(),
                TrainingDatasets = EchoedFineTuneDataset(),
                ValidationDatasets = new List<DashScopeFineTuneDataset>(),
                EvaluationDatasets = new List<string>(),
                HyperParameters = new Dictionary<string, object?>
                {
                    ["n_epochs"] = 2,
                    ["batch_size"] = 8,
                    ["max_length"] = 2048,
                    ["learning_rate"] = "1e-5"
                },
                CostMessage = costMessage,
                ChargeType = "token",
                Priority = "L3",
                TrainingType = "sft",
                CreateTime = new DateTime(2026, 11, 29, 16, 20, 24),
                UserIdentity = "1493478651020171",
                Modifier = "1493478651020171",
                Creator = "1493478651020171",
                Group = "llm",
                ModelName = "sdk-text-sft",
                MaxOutputCnt = 2
            };
        }

        // The hyper parameters of the LoRA requests: the service fills the learning rate in.
        private static Dictionary<string, object?> LoRaHyperParameters()
        {
            return new Dictionary<string, object?>
            {
                ["n_epochs"] = 1,
                ["batch_size"] = 8,
                ["max_length"] = 2048,
                ["lora_rank"] = 16
            };
        }

        // The LoRA job once it succeeded, 34 minutes after it was created: the tokens it
        // consumed, the end time, and the upper bound of checkpoints lowered from two to one
        // while it ran.
        private static DashScopeFineTuneJobOutput SucceededLoRaJob()
        {
            return LoRaJob(TextLoRaJobId, "sdk-text-lora", TextLoRaCreated, null) with
            {
                Status = DashScopeTaskStatus.Succeeded,
                EndTime = new DateTime(2026, 11, 29, 16, 55, 8),
                Usage = 8055,
                MaxOutputCnt = 1,
                OutputCnt = 1
            };
        }

        // The cancelled job in its final status.
        private static DashScopeFineTuneJobOutput CanceledJob()
        {
            return LoRaJob(TextCancelJobId, "sdk-text-cancel", TextCancelCreated, null) with
            {
                Status = DashScopeTaskStatus.Canceled,
                EndTime = new DateTime(2026, 11, 29, 17, 3, 32),
                Usage = 0,
                OutputCnt = 0
            };
        }

        // A LoRA job on the dataset in the pending status. No suffix was requested, so the id
        // of the tuned model is the base model name and the job id, and the job name is echoed
        // as the model name.
        private static DashScopeFineTuneJobOutput LoRaJob(
            string jobId,
            string jobName,
            DateTime createTime,
            string? costMessage)
        {
            return new DashScopeFineTuneJobOutput
            {
                JobId = jobId,
                JobName = jobName,
                Status = DashScopeTaskStatus.Pending,
                FinetunedOutput = "qwen3-8b-ft-" + jobId.Substring(3),
                Model = "qwen3-8b",
                BaseModel = "qwen3-8b",
                TrainingFileIds = new List<string>(),
                ValidationFileIds = new List<string>(),
                TrainingDatasets = EchoedFineTuneDataset(),
                ValidationDatasets = new List<DashScopeFineTuneDataset>(),
                EvaluationDatasets = new List<string>(),
                HyperParameters = new Dictionary<string, object?>
                {
                    ["n_epochs"] = 1,
                    ["batch_size"] = 8,
                    ["max_length"] = 2048,
                    ["lora_rank"] = 16,
                    ["learning_rate"] = "3e-4"
                },
                CostMessage = costMessage,
                ChargeType = "token",
                Priority = "L3",
                TrainingType = "efficient_sft",
                CreateTime = createTime,
                UserIdentity = "1493478651020171",
                Modifier = "1493478651020171",
                Creator = "1493478651020171",
                Group = "llm",
                ModelName = jobName,
                MaxOutputCnt = 2
            };
        }

        // A text generation job on a dataset that was never uploaded, every new member of the
        // request is set: the training type, both dataset lists, the hyper parameters and the
        // suffix of the tuned model. The file ids of the training and the validation dataset
        // differ, the service reports the training dataset first.
        private static DashScopeCreateFineTuneJobRequest UnknownDatasetRequest()
        {
            return new DashScopeCreateFineTuneJobRequest
            {
                Model = "qwen3-8b",
                TrainingType = "sft",
                TrainingDatasets = new List<DashScopeFineTuneDataset>
                {
                    new("file_id", FileId: "00000000-0000-0000-0000-000000000000")
                },
                ValidationDatasets = new List<DashScopeFineTuneDataset>
                {
                    new("file_id", FileId: "00000000-0000-0000-0000-000000000001")
                },
                HyperParameters = new Dictionary<string, object?>
                {
                    ["n_epochs"] = 1,
                    ["batch_size"] = 8,
                    ["max_length"] = 2048,
                    ["learning_rate"] = "1.6e-5"
                },
                FinetunedOutputSuffix = "sdktest"
            };
        }

        // A facechain portrait job that succeeded, as the list of the account answers it. The job
        // was trained on image urls, so its dataset lists are empty.
        private static DashScopeFineTuneJobOutput FaceChainJob(string jobId, DateTime createTime, DateTime endTime)
        {
            return new DashScopeFineTuneJobOutput
            {
                JobId = jobId,
                JobName = jobId,
                Status = DashScopeTaskStatus.Succeeded,
                FinetunedOutput = "facechain-finetune-" + jobId,
                Model = "facechain-finetune",
                BaseModel = "facechain-finetune",
                TrainingFileIds = new List<string>
                {
                    "https://dashscope.oss-cn-beijing.aliyuncs.com/samples/fine-tune/facechain/sample1.jpg",
                    "https://dashscope.oss-cn-beijing.aliyuncs.com/samples/fine-tune/facechain/sample2.jpg"
                },
                ValidationFileIds = new List<string>(),
                TrainingDatasets = new List<DashScopeFineTuneDataset>(),
                ValidationDatasets = new List<DashScopeFineTuneDataset>(),
                EvaluationDatasets = new List<string>(),
                HyperParameters = new Dictionary<string, object?>(),
                TrainingType = "sft",
                CreateTime = createTime,
                UserIdentity = "1493478651020171",
                Modifier = "1493478651020171",
                Creator = "1493478651020171",
                EndTime = endTime,
                Group = "facechain",
                Usage = 1,
                ModelName = jobId,
                MaxOutputCnt = 1,
                OutputCnt = 1,
                ChargeType = "token",
                Priority = "L3"
            };
        }
    }
}
