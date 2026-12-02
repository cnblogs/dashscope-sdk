using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class ModelImport
    {
        // The jobs of the captures were deleted afterwards, their lookups answer 404 now.
        // How to capture such a case again is in CONTRIBUTING ("Replaying existing cases"),
        // what an import needs in docs/probe-notes.md.
        public const string SucceededJobId = "8c717d47-7def-4ec2-9792-6cebb7989481";
        public const string SucceededModelId = "qwen3-8b-offline-202611292254-61b3";

        // A second job the delete was tried on while it was running, it failed later.
        public const string RunningDeleteJobId = "a9adcce8-0dc4-4f1d-afb2-7d7bf418dbbb";

        private const string DeletedSucceededJobId = "9a56d992-bfee-4829-81aa-42e79d927465";
        private const string DeletedSucceededModelId = "qwen3-8b-offline-202611292254-e6e1";

        // The first import of the adapter: its tensor keys carried no base_model.model. prefix,
        // so it failed the structure validation of the service.
        private const string InvalidLoraJobId = "9822497f-6a5a-4e1e-84a4-17c6d6065b13";
        private const string InvalidLoraModelId = "qwen3-8b-offline-202611292244-2ebc";

        // A directory that holds an adapter config only, no weights.
        private const string FailedJobId = "bb3b7a73-15da-4a04-8595-f0c5a7c7be31";
        private const string FailedModelId = "qwen3-8b-offline-202611292245-7bee";

        // The bucket of the captures holds a no-op LoRA adapter of qwen3-8b (rank 16) in
        // models/qwen3-8b-lora/, it is tagged bailian-datahub-access=read.
        private const string Bucket = "ike-dashscope";
        private const string AdapterPath = "models/qwen3-8b-lora/";

        private static DashScopeCreateModelImportJobRequest ImportRequest(
            string displayName,
            string weightType = "lora",
            string modelName = "qwen3-8b",
            string objectKey = AdapterPath,
            string bucket = Bucket,
            string source = "oss")
            => new()
            {
                ModelName = modelName,
                DisplayName = displayName,
                Source = source,
                WeightType = weightType,
                StorageInfo = new DashScopeModelImportStorage(bucket, objectKey)
            };

        // Every job of the captures was created on the 29th of November 2026, after 14:00 UTC.
        private static DateTimeOffset Utc(int minute, int second, int millisecond = 0)
            => new(2026, 11, 29, 14, minute, second, millisecond, TimeSpan.Zero);

        private static DashScopeModelImportJobOutput Job(
            string jobId,
            string modelId,
            string displayName,
            string objectKey,
            int minute,
            int second,
            string status = "SUCCESSED",
            string? errorCode = null)
            => new()
            {
                JobId = jobId,
                ModelName = modelId,
                DisplayName = displayName,
                Source = "OSS",
                StorageInfo = new DashScopeModelImportStorage(Bucket, objectKey),
                Status = status,
                ErrorCode = errorCode,
                GmtCreate = Utc(minute, second)
            };

        private static DashScopeModelImportJobOutput SucceededJob()
            => Job(SucceededJobId, SucceededModelId, "sdk-import-lora", AdapterPath, 54, 16);

        private static DashScopeModelImportJobOutput FailedJob()
            => Job(
                FailedJobId,
                FailedModelId,
                "sdk-import-missing",
                "models/qwen3-8b-missing/",
                45,
                39,
                "FAILED",
                "Import.NoWeightFound");

        private static DashScopeModelImportJobOutput InvalidLoraJob()
            => Job(InvalidLoraJobId, InvalidLoraModelId, "sdk-import-lora", AdapterPath, 44, 28, "FAILED", "Import.LoraValidFail");

        // Every list of the captures asked for the first page of 10 jobs.
        private static DashScopeModelImportJobList Page(string requestId, int total, params DashScopeModelImportJobOutput[] jobs)
            => new(requestId, new DashScopeModelImportJobPage(total, 1, 10, new List<DashScopeModelImportJobOutput>(jobs)));

        // The creation answers the pending job with its weight type and a creation time that
        // carries milliseconds.
        public static readonly RequestSnapshot<DashScopeCreateModelImportJobRequest, DashScopeModelImportJob> CreateNoSse = new(
            "create-model-import",
            ImportRequest("sdk-import-lora"),
            new DashScopeModelImportJob(
                "575064eb-e022-986a-968e-756f982aa936",
                SucceededJob() with { WeightType = "lora", Status = "PENDING", GmtCreate = Utc(54, 15, 875) }));

        // The bucket of the request does not exist: the service checks its access to the source
        // bucket when the job is created and rejects it, no job is created.
        public static readonly RequestSnapshot<DashScopeCreateModelImportJobRequest, DashScopeError>
            CreateInaccessibleBucketNoSse = new(
                "create-model-import-inaccessible-bucket",
                ImportRequest("sdk-import-probe", objectKey: "models/probe/", bucket: "sdk-probe-bucket-does-not-exist"),
                new DashScopeError
                {
                    Code = "InternalError",
                    Message = "Failed to access source OSS",
                    RequestId = "f6493d24-7b0d-9834-8067-18aec5e3517d"
                });

        // The documentation names full as a weight type, the service answers as if the base
        // model could not be imported this way: only LoRA models can be imported.
        public static readonly RequestSnapshot<DashScopeCreateModelImportJobRequest, DashScopeError> CreateFullNoSse = new(
            "create-model-import-full",
            ImportRequest("sdk-import-full", "full"),
            new DashScopeError
            {
                Code = "AccessDenied",
                Message = "No import access for base model: qwen3-8b",
                RequestId = "5fc78840-b1a4-961d-ac31-e46fc55fdbf8"
            });

        // A base model that cannot be imported, although it can be tuned.
        public static readonly RequestSnapshot<DashScopeCreateModelImportJobRequest, DashScopeError>
            CreateUnsupportedModelNoSse = new(
                "create-model-import-unsupported-model",
                ImportRequest("sdk-import-flash", modelName: "qwen3.5-flash-2026-02-23"),
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "Model import is not supported for base model: qwen3.5-flash-2026-02-23",
                    RequestId = "0b454d57-4f7a-9859-b4cf-f32bbbc68e11"
                });

        public static readonly RequestSnapshot<DashScopeCreateModelImportJobRequest, DashScopeError>
            CreateNoTrailingSlashNoSse = new(
                "create-model-import-no-trailing-slash",
                ImportRequest("sdk-import-noslash", objectKey: "models/qwen3-8b-lora"),
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "OSS path must end with a trailing slash, e.g. your-model-directory/",
                    RequestId = "da6890a2-ecd4-9ff8-a534-1551b9a2e46a"
                });

        public static readonly RequestSnapshot<DashScopeCreateModelImportJobRequest, DashScopeError>
            CreateInvalidSourceNoSse = new(
                "create-model-import-invalid-source",
                ImportRequest("sdk-import-badsource", source: "huggingface"),
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "Unsupported import source",
                    RequestId = "fba5d0a1-8577-9c67-ac50-4f4b51b07ada"
                });

        // An unknown weight type is an invalid parameter, full is not: it passes the
        // validation and is denied later.
        public static readonly RequestSnapshot<DashScopeCreateModelImportJobRequest, DashScopeError>
            CreateInvalidWeightTypeNoSse = new(
                "create-model-import-invalid-weight-type",
                ImportRequest("sdk-import-badweight", "qlora"),
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "Invalid weight type",
                    RequestId = "6a260551-e54b-9bf2-8640-ed82334baf0d"
                });

        // A job is running within a second after its creation; the import of the adapter took
        // about seven minutes. The lookup answers whole seconds and no weight type.
        public static readonly RequestSnapshot<DashScopeModelImportJob> GetRunningNoSse = new(
            "get-model-import-job-running",
            new DashScopeModelImportJob(
                "1cfd3e57-da67-9ec9-aa6e-ae0c7c4319d9",
                Job(InvalidLoraJobId, InvalidLoraModelId, "sdk-import-lora", AdapterPath, 44, 28, "RUNNING")));

        public static readonly RequestSnapshot<DashScopeModelImportJob> GetSucceededNoSse = new(
            "get-model-import-job-succeeded",
            new DashScopeModelImportJob("e6621347-cbff-9b5d-baa4-fc78bffc3b4f", SucceededJob()));

        // The directory of the request holds no weights: the job is created and fails later.
        public static readonly RequestSnapshot<DashScopeModelImportJob> GetFailedNoSse = new(
            "get-model-import-job-failed",
            new DashScopeModelImportJob("d646b510-2241-95bf-8fab-c7119fa2d6de", FailedJob()));

        // The same job as the running lookup, after the structure validation rejected its adapter.
        public static readonly RequestSnapshot<DashScopeModelImportJob> GetInvalidLoraNoSse = new(
            "get-model-import-job-invalid-lora",
            new DashScopeModelImportJob("ba0faa14-c060-9ec4-8566-8f451b2eaedb", InvalidLoraJob()));

        // An unknown job is answered with status 404 on the lookup and the delete route.
        public static readonly RequestSnapshot<DashScopeError> GetUnknownNoSse = new(
            "get-model-import-job-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "Job: 00000000-0000-0000-0000-000000000000 not found!",
                RequestId = "36c01a63-c62c-92c7-ad47-7c5fad2ac450"
            });

        // The newest job comes first.
        public static readonly RequestSnapshot<DashScopeModelImportJobList> ListNoSse = new(
            "list-model-import-jobs",
            Page("da6f9677-5a53-9e6d-af4d-fc9fa18baa5a", 2, SucceededJob(), FailedJob()));

        // The workspace held no import job: an empty first page.
        public static readonly RequestSnapshot<DashScopeModelImportJobList> ListEmptyNoSse = new(
            "list-model-import-jobs-empty",
            Page("0c77aebf-b158-941a-8d82-ea71401646db", 0));

        public static readonly RequestSnapshot<DashScopeModelImportJobList> ListSucceededNoSse = new(
            "list-model-import-jobs-succeeded",
            Page("20a9bde2-c9f4-93ad-a876-af0c3e227e14", 1, SucceededJob()));

        // The model filter matches the generated model id, not the display name.
        public static readonly RequestSnapshot<DashScopeModelImportJobList> ListByModelNoSse = new(
            "list-model-import-jobs-model",
            Page("af47838e-d74b-9ce1-9acd-cdc218adf526", 1, SucceededJob()));

        // A succeeded job, a second import of the same adapter in float16 that was deleted.
        public static readonly RequestSnapshot<DashScopeModelImportJob> DeleteNoSse = new(
            "delete-model-import-job",
            new DashScopeModelImportJob(
                "6fdfe1fc-9d28-943f-9238-94b79510c1e8",
                Job(
                    DeletedSucceededJobId,
                    DeletedSucceededModelId,
                    "sdk-import-lora-f16",
                    "models/qwen3-8b-lora-f16/",
                    54,
                    17)));

        // A failed job is deleted with its error code.
        public static readonly RequestSnapshot<DashScopeModelImportJob> DeleteFailedNoSse = new(
            "delete-model-import-job-failed",
            new DashScopeModelImportJob("c16239c7-8c18-9a8f-b0b4-c01cd6087b30", InvalidLoraJob()));

        // A job that did not finish cannot be deleted.
        public static readonly RequestSnapshot<DashScopeError> DeleteRunningNoSse = new(
            "delete-model-import-job-running",
            new DashScopeError
            {
                Code = "OperationDenied",
                Message = "Only jobs in SUCCESS or FAILED status can be deleted, current status: RUNNING",
                RequestId = "837b60ea-b1ca-9064-bcc3-4158ac50f689"
            });

        public static readonly RequestSnapshot<DashScopeError> DeleteUnknownNoSse = new(
            "delete-model-import-job-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "Job: 00000000-0000-0000-0000-000000000000 not found!",
                RequestId = "f23ee8eb-398f-9de3-9807-5648839b3fdd"
            });
    }
}
