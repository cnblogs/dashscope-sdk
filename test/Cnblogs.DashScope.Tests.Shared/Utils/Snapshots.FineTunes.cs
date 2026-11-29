using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class FineTunes
    {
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
