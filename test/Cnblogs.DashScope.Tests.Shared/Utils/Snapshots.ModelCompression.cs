using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class ModelCompression
    {
        private const string UnknownJobId = "quant-000000000000-0000";
        private const string FlashModelId = "qwen3.5-flash-2026-02-23-ft-202611291803-8ffb";
        private const string FlashBaseModel = "qwen3.5-flash-2026-02-23";
        private const string LoRaModelId = "qwen3-8b-ft-202611291620-3f11";
        private const string UserId = "1493478651020171";

        // Every case but the two *-no-workspace cases was captured with the
        // X-DashScope-WorkSpace header: the compression routes only answer the custom models of
        // the workspace the header names, even for the default business space of the key.

        // The compressible models of the workspace: the flash model carries the NVFP4 template
        // with one adjustable parameter, the three qwen3-8b models, among them a LoRA model the
        // documentation excludes, the FP8 template without any.
        public static readonly RequestSnapshot<DashScopeModelCompressionTemplateList> TemplatesNoSse
            = new(
                "list-model-compression-templates",
                new DashScopeModelCompressionTemplateList(
                    "c4421b6b-4801-9151-8f1e-b267369e9ad4",
                    new DashScopeModelCompressionTemplateOutput(
                        new List<string>
                        {
                            "qwen3.6-plus-2026-04-02",
                            "qwen3.8-flash",
                            "qwen3.5-35b-a3b",
                            "qwen3.5-flash-2026-02-23",
                            "qwen3.5-4b",
                            "qwen3-8b"
                        },
                        new List<DashScopeCompressibleModel>
                        {
                            FlashModel("sdk-text-flash"),
                            QwenModel("qwen3-8b-sdkcnb-ft-202611291620-0c17-c12", "sdk-text-sft-epoch-1"),
                            QwenModel("qwen3-8b-sdkcnb-ft-202611291620-0c17", "sdk-text-sft"),
                            QwenModel(LoRaModelId, "sdk-text-lora")
                        })));

        // The model filter with a base model id: only this base model and its custom models.
        public static readonly RequestSnapshot<DashScopeModelCompressionTemplateList>
            TemplatesByFlashBaseModelNoSse = new(
                "list-model-compression-templates-flash",
                new DashScopeModelCompressionTemplateList(
                    "d9472e82-72b2-97ac-8b10-52895cc69673",
                    new DashScopeModelCompressionTemplateOutput(
                        new List<string> { FlashBaseModel },
                        new List<DashScopeCompressibleModel> { FlashModel("sdk-text-flash") })));

        public static readonly RequestSnapshot<DashScopeModelCompressionTemplateList> TemplatesByBaseModelNoSse
            = new(
                "list-model-compression-templates-base-model",
                new DashScopeModelCompressionTemplateList(
                    "5c0aa1bf-a65e-9c44-9dac-8e0d778054a8",
                    new DashScopeModelCompressionTemplateOutput(
                        new List<string> { "qwen3-8b" },
                        new List<DashScopeCompressibleModel>
                        {
                            QwenModel("qwen3-8b-sdkcnb-ft-202611291620-0c17-c12", "sdk-text-sft-epoch-1"),
                            QwenModel("qwen3-8b-sdkcnb-ft-202611291620-0c17", "sdk-text-sft"),
                            QwenModel(LoRaModelId, "sdk-text-lora")
                        })));

        // The model filter with the id of a custom model: only the model is answered, with its
        // id in place of the display name the unfiltered list carries.
        public static readonly RequestSnapshot<DashScopeModelCompressionTemplateList> TemplatesByTunedModelNoSse
            = new(
                "list-model-compression-templates-tuned-model",
                new DashScopeModelCompressionTemplateList(
                    "ed829e5d-c3db-9669-9358-67eb567a544f",
                    new DashScopeModelCompressionTemplateOutput(
                        new List<string>(),
                        new List<DashScopeCompressibleModel> { FlashModel(null) })));

        // The same lookup in English.
        public static readonly RequestSnapshot<DashScopeModelCompressionTemplateList> TemplatesInEnglishNoSse
            = new(
                "list-model-compression-templates-en",
                new DashScopeModelCompressionTemplateList(
                    "43653224-78c1-919b-8ff6-1ee20b23346e",
                    new DashScopeModelCompressionTemplateOutput(
                        new List<string>(),
                        new List<DashScopeCompressibleModel>
                        {
                            new DashScopeCompressibleModel(FlashModelId, FlashModelId, FlashBaseModel, new List<DashScopeCompressionTemplate> { Nvfp4TemplateInEnglish() })
                        })));

        // The same request without the workspace header: the base models are still answered,
        // the custom models of the workspace are not.
        public static readonly RequestSnapshot<DashScopeModelCompressionTemplateList>
            TemplatesNoWorkspaceNoSse = new(
                "list-model-compression-templates-no-workspace",
                new DashScopeModelCompressionTemplateList(
                    "9efbbce4-cf14-93c7-a3dc-43905ee3bc5f",
                    new DashScopeModelCompressionTemplateOutput(
                        new List<string>
                        {
                            "qwen3.6-plus-2026-04-02",
                            "qwen3.8-flash",
                            "qwen3.5-35b-a3b",
                            "qwen3.5-flash-2026-02-23",
                            "qwen3.5-4b",
                            "qwen3-8b"
                        },
                        new List<DashScopeCompressibleModel>())));

        // A compression job for the flash model. The service answers the id of the compressed
        // model and the pending status; a lookup a few seconds later already answered running.
        public static readonly RequestSnapshot<DashScopeCreateModelCompressionJobRequest, DashScopeModelCompressionJob>
            CreateNoSse = new(
                "create-model-compression-job",
                new DashScopeCreateModelCompressionJobRequest
                {
                    Model = FlashModelId,
                    TemplateId = "quant-flash-nvfp4-mlp-nomtp",
                    OutputModelSuffix = "sdk"
                },
                new DashScopeModelCompressionJob(
                    "eebf8109-c3df-960b-a8de-1e835843d75d",
                    FlashJobB("PENDING")));

        // Only custom models can be compressed, a base model is named in the rejection.
        public static readonly RequestSnapshot<DashScopeCreateModelCompressionJobRequest, DashScopeError>
            CreateBaseModelNoSse = new(
                "create-model-compression-job-base-model",
                new DashScopeCreateModelCompressionJobRequest
                {
                    Model = "qwen3-8b",
                    TemplateId = "quant-flash-nvfp4-mlp-nomtp",
                    OutputModelSuffix = "sdk"
                },
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "Base model quantization is not supported, only custom (fine-tuned) models are supported: qwen3-8b",
                    RequestId = "df32a33a-c4e5-9526-923a-bb44cb0d28a3"
                });

        // The same creation without the workspace header: the service does not see the model
        // and answers that it is not ready, the message the documentation lists for a model whose
        // job did not finish yet.
        public static readonly RequestSnapshot<DashScopeCreateModelCompressionJobRequest, DashScopeError>
            CreateNoWorkspaceNoSse = new(
                "create-model-compression-job-no-workspace",
                new DashScopeCreateModelCompressionJobRequest
                {
                    Model = "qwen3-8b-sdkcnb-ft-202611291620-0c17",
                    TemplateId = "quant-flash-nvfp4-mlp-nomtp",
                    OutputModelSuffix = "sdk"
                },
                new DashScopeError
                {
                    Code = "InvalidParameter",
                    Message = "Model qwen3-8b-sdkcnb-ft-202611291620-0c17 is not ready for compression. Only READY custom models can be compressed.",
                    RequestId = "553efb33-fd71-9bdb-9461-411cf21e92a7"
                });

        // The job a few seconds after its creation: running. The start time keeps moving while
        // the job runs.
        public static readonly RequestSnapshot<DashScopeModelCompressionJob> GetRunningNoSse = new(
            "get-model-compression-job-running",
            new DashScopeModelCompressionJob(
                "33cbbc80-669c-9525-b2bc-49caaec1593b",
                FlashJobB("RUNNING") with { StartTime = new DateTime(2026, 11, 29, 19, 35, 21) }));

        // A second job for the flash model while its cancel is under way, a minute after the
        // cancel was accepted.
        public static readonly RequestSnapshot<DashScopeModelCompressionJob> GetCancelingNoSse = new(
            "get-model-compression-job-canceling",
            new DashScopeModelCompressionJob(
                "d8ce6f3e-3856-9239-b648-74deacfac05f",
                FlashJobA("CANCELING") with { StartTime = new DateTime(2026, 11, 29, 19, 30, 57), Modifier = string.Empty }));

        // The same job once the cancel went through, four minutes after it was accepted: the
        // start time moved, the end time is set and no GPU time was consumed.
        public static readonly RequestSnapshot<DashScopeModelCompressionJob> GetCanceledNoSse = new(
            "get-model-compression-job-canceled",
            new DashScopeModelCompressionJob(
                "f205a1a0-b6bd-9dde-933d-39e300cf4e06",
                FlashJobA("CANCELED") with
                {
                    StartTime = new DateTime(2026, 11, 29, 19, 39, 0),
                    EndTime = new DateTime(2026, 11, 29, 19, 39, 12),
                    Usage = 0,
                    Modifier = string.Empty
                }));

        // A job for a LoRA model, which the documentation says is rejected: it succeeded. The
        // start time the service answered is twelve seconds before the end time, the job was
        // created ten minutes earlier, and no GPU time was consumed.
        public static readonly RequestSnapshot<DashScopeModelCompressionJob> GetLoRaSucceededNoSse = new(
            "get-model-compression-job-lora-succeeded",
            new DashScopeModelCompressionJob(
                "8a83697d-d04b-9b08-9623-0b2e32bdbdab",
                LoRaJobC("SUCCEEDED") with
                {
                    StartTime = new DateTime(2026, 11, 29, 19, 44, 3),
                    EndTime = new DateTime(2026, 11, 29, 19, 44, 15),
                    Usage = 0
                }));

        // The log of the succeeded job: the quantization and the final line.
        public static readonly RequestSnapshot<DashScopeFineTuneJobLogs> LoRaLogsNoSse = new(
            "get-model-compression-job-lora-logs",
            new DashScopeFineTuneJobLogs(
                "53c58ee8-c84a-9527-a838-f4041b4a98ea",
                new DashScopeFineTuneJobLogOutput(
                    3,
                    new List<string>
                    {
                        " quantization started",
                        " quantization finished",
                        "2026-11-29 19:44:15,231 - INFO - finetune-job succeeded"
                    })));

        // The flash job once it succeeded, two hours and eight minutes after its creation. The
        // start time the service answered is twelve seconds before the end time, it kept moving
        // while the job ran; no GPU time was consumed.
        public static readonly RequestSnapshot<DashScopeModelCompressionJob> GetSucceededNoSse = new(
            "get-model-compression-job-succeeded",
            new DashScopeModelCompressionJob(
                "d23cfb31-302e-9c3a-8972-4863925f962d",
                FlashJobB("SUCCEEDED") with
                {
                    StartTime = new DateTime(2026, 11, 29, 21, 43, 31),
                    EndTime = new DateTime(2026, 11, 29, 21, 43, 43),
                    Usage = 0
                }));

        // Its log, the same three lines as the one of the LoRA job.
        public static readonly RequestSnapshot<DashScopeFineTuneJobLogs> LogsNoSse = new(
            "get-model-compression-job-logs",
            new DashScopeFineTuneJobLogs(
                "4a87163e-b272-9111-aa09-94f2c3cec9eb",
                new DashScopeFineTuneJobLogOutput(
                    3,
                    new List<string>
                    {
                        " quantization started",
                        " quantization finished",
                        "2026-11-29 21:43:43,118 - INFO - finetune-job succeeded"
                    })));

        // The status filter and the page size of the quick start example once both jobs
        // succeeded: the flash job, created through the script, and the LoRA job.
        public static readonly RequestSnapshot<DashScopeModelCompressionJobList> ListSucceededNoSse = new(
            "list-model-compression-jobs",
            new DashScopeModelCompressionJobList(
                "6d3312d7-7730-9cf3-beca-e63e959457fd",
                new DashScopeModelCompressionJobPage(
                    2,
                    1,
                    20,
                    new List<DashScopeModelCompressionJobOutput>
                    {
                        FlashJobB("SUCCEEDED") with
                        {
                            StartTime = new DateTime(2026, 11, 29, 21, 43, 31),
                            EndTime = new DateTime(2026, 11, 29, 21, 43, 43),
                            Usage = 0
                        },
                        LoRaJobC("SUCCEEDED") with
                        {
                            StartTime = new DateTime(2026, 11, 29, 19, 44, 3),
                            EndTime = new DateTime(2026, 11, 29, 19, 44, 15),
                            Usage = 0
                        }
                    })));

        // A job that reached a final status cannot be cancelled, the message is the one of the
        // fine-tune jobs.
        public static readonly RequestSnapshot<DashScopeError> CancelSucceededNoSse = new(
            "cancel-model-compression-job-succeeded",
            new DashScopeError
            {
                Code = "UnsupportedOperation",
                Message = "The fine-tune job can not be canceled because it is succeeded or failed",
                RequestId = "887e4f44-a0a6-9107-9148-abbf32f503cf"
            });

        // A succeeded job can be deleted, the compressed model is kept.
        public static readonly RequestSnapshot<DashScopeModelCompressionJobActionResult> DeleteNoSse
            = new(
                "delete-model-compression-job",
                new DashScopeModelCompressionJobActionResult("8d4efb15-3961-94dc-8fc6-6f99897374ae", "success"));

        // The jobs of the workspace, the newest first, while three ran: the flash job of the
        // script, a job for a LoRA model and the flash job that was being cancelled.
        public static readonly RequestSnapshot<DashScopeModelCompressionJobList> ListAllNoSse = new(
            "list-model-compression-jobs-all",
            new DashScopeModelCompressionJobList(
                "7363a8a3-ac21-92b6-8464-5d4e7342b0ed",
                new DashScopeModelCompressionJobPage(
                    3,
                    1,
                    20,
                    new List<DashScopeModelCompressionJobOutput>
                    {
                        FlashJobB("RUNNING") with { StartTime = new DateTime(2026, 11, 29, 19, 35, 21) },
                        LoRaJobC("RUNNING") with { StartTime = new DateTime(2026, 11, 29, 19, 34, 3) },
                        FlashJobA("RUNNING") with { StartTime = new DateTime(2026, 11, 29, 19, 30, 57) }
                    })));

        // The log is empty while the job runs.
        public static readonly RequestSnapshot<DashScopeFineTuneJobLogs> LogsRunningNoSse = new(
            "get-model-compression-job-logs-running",
            new DashScopeFineTuneJobLogs("ba34889f-5822-91f9-9799-2374b7704bfc", new DashScopeFineTuneJobLogOutput(0, new List<string>())));

        // The cancel of a running job is accepted.
        public static readonly RequestSnapshot<DashScopeModelCompressionJobActionResult> CancelRunningNoSse
            = new(
                "cancel-model-compression-job-running",
                new DashScopeModelCompressionJobActionResult("a2ff4cbe-c363-9e64-9b6b-afddc9acad19", "success"));

        // A job that did not finish yet cannot be deleted, the message is the one of the
        // fine-tune jobs.
        public static readonly RequestSnapshot<DashScopeError> DeleteRunningNoSse = new(
            "delete-model-compression-job-running",
            new DashScopeError
            {
                Code = "UnsupportedOperation",
                Message = "The fine-tune job can not be deleted because it is not succeeded,failed or canceled.",
                RequestId = "a5461ca2-6c6f-9fd0-ad03-4da04519e1ff"
            });

        // A cancelled job can be deleted.
        public static readonly RequestSnapshot<DashScopeModelCompressionJobActionResult> DeleteCanceledNoSse
            = new(
                "delete-model-compression-job-canceled",
                new DashScopeModelCompressionJobActionResult("ed4ed360-e807-97bb-8672-f0c7dae448d1", "success"));

        // An unknown job is answered with status 404 on the lookup, the log, the cancel and the
        // delete route.
        public static readonly RequestSnapshot<DashScopeError> GetUnknownNoSse = new(
            "get-model-compression-job-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "Quantization job quant-000000000000-0000 not found",
                RequestId = "3a19b381-4ca9-9557-85e8-2f2f7eacef05"
            });

        public static readonly RequestSnapshot<DashScopeError> LogsUnknownNoSse = new(
            "get-model-compression-job-logs-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "job quant-000000000000-0000 not found.",
                RequestId = "8a438ce6-a8cd-9f16-a542-7d95fe1a2900"
            });

        public static readonly RequestSnapshot<DashScopeError> CancelUnknownNoSse = new(
            "cancel-model-compression-job-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "job quant-000000000000-0000 not found.",
                RequestId = "02c36113-89b4-925d-a7f8-ea27f7f55e9a"
            });

        public static readonly RequestSnapshot<DashScopeError> DeleteUnknownNoSse = new(
            "delete-model-compression-job-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "job quant-000000000000-0000 not found.",
                RequestId = "13c3c1b2-788d-99ed-8165-b1b788f6b40a"
            });

        // The sixth request of a burst within a second on the compression routes was throttled,
        // captured before the workspace header was known to matter. The error carries no
        // request id.
        public static readonly RequestSnapshot<DashScopeError> DeleteRateLimitedNoSse = new(
            "delete-model-compression-job-rate-limited",
            new DashScopeError
            {
                Code = "Throttling.RateQuota",
                Message = "Route requests rate limit exceeded, please try again later.",
                RequestId = string.Empty
            });

        // The flash model with the NVFP4 template.
        private static DashScopeCompressibleModel FlashModel(string? displayName)
            => new(FlashModelId, displayName ?? FlashModelId, FlashBaseModel, new List<DashScopeCompressionTemplate> { Nvfp4Template() });

        // A qwen3-8b model with the FP8 template, which has nothing to adjust.
        private static DashScopeCompressibleModel QwenModel(string model, string displayName)
            => new(model, displayName, "qwen3-8b", new List<DashScopeCompressionTemplate> { Fp8Template() });

        private static DashScopeCompressionTemplate Nvfp4Template()
            => new(
                "quant-flash-nvfp4-mlp-nomtp",
                "W4A4 NVFP4高性能压缩-MU5/MU8/MU9",
                "在更低比特压缩下兼顾高精度与高性能，进一步降低显存占用并提升推理吞吐。",
                "quantization",
                new List<DashScopeCompressionHyperParameter> { CalibrationInput() });

        private static DashScopeCompressionTemplate Nvfp4TemplateInEnglish()
            => new(
                "quant-flash-nvfp4-mlp-nomtp",
                "W4A4 NVFP4 High-Performance Compression - MU5/MU8/MU9",
                "Balances high accuracy and high performance under lower-bit compression, further reducing VRAM usage and improving inference throughput.",
                "quantization",
                new List<DashScopeCompressionHyperParameter>
                {
                    new DashScopeCompressionHyperParameter(
                        "calib_input",
                        "select",
                        "Calibration Input",
                        "Whether to enable calibration input",
                        DefaultValue: "true",
                        RecommendValue: "true",
                        Required: false,
                        SupportValues: new List<string> { "true" },
                        DataRange: new List<string>(),
                        Step: null)
                });

        private static DashScopeCompressionTemplate Fp8Template()
            => new(
                "quant-fp8-blockwise-w8a8",
                "FP8 Blockwise 量化（W8A8）",
                "以较小的精度损失，降低模型推理的显存占用。",
                "quantization",
                new List<DashScopeCompressionHyperParameter>());

        // The one adjustable parameter of the NVFP4 template. The service answers two more
        // members the documentation does not list, <c>advancedParameter</c> and
        // <c>is_advanced_parameter</c>, both true; they are not mapped.
        private static DashScopeCompressionHyperParameter CalibrationInput()
            => new(
                "calib_input",
                "select",
                "校准输入",
                "是否启用校准输入",
                DefaultValue: "true",
                RecommendValue: "true",
                Required: false,
                SupportValues: new List<string> { "true" },
                DataRange: new List<string>(),
                Step: null);

        // The compression job of the flash model created by the create case, the 29th of
        // November 2026 at 19:35. The creator and the modifier were answered empty.
        private static DashScopeModelCompressionJobOutput FlashJobB(string status)
            => CompressionJob(
                "quant-202611291935-0af4",
                status,
                FlashModelId,
                FlashBaseModel,
                Nvfp4Template(),
                new DateTime(2026, 11, 29, 19, 35, 16));

        // A second compression job of the flash model, created five minutes earlier and
        // cancelled while it ran.
        private static DashScopeModelCompressionJobOutput FlashJobA(string status)
            => CompressionJob(
                    "quant-202611291930-202a",
                    status,
                    FlashModelId,
                    FlashBaseModel,
                    Nvfp4Template(),
                    new DateTime(2026, 11, 29, 19, 30, 40))
                with { Creator = UserId, Modifier = UserId };

        // A compression job for a LoRA model, which the documentation says is rejected.
        private static DashScopeModelCompressionJobOutput LoRaJobC(string status)
            => CompressionJob(
                    "quant-202611291933-9a44",
                    status,
                    LoRaModelId,
                    "qwen3-8b",
                    Fp8Template(),
                    new DateTime(2026, 11, 29, 19, 33, 45))
                with { Creator = UserId, Modifier = UserId };

        // A compression job with the suffix sdk: the id of the compressed model is answered
        // from the creation on, the hyper parameters and the calibration datasets are empty.
        private static DashScopeModelCompressionJobOutput CompressionJob(
            string jobId,
            string status,
            string model,
            string baseModel,
            DashScopeCompressionTemplate template,
            DateTime created)
        {
            return new DashScopeModelCompressionJobOutput
            {
                JobId = jobId,
                JobName = jobId,
                Status = status,
                Model = model,
                BaseModel = baseModel,
                TemplateId = template.TemplateId,
                TemplateName = template.TemplateName,
                TemplateDescription = template.Description,
                TrainingType = "quantization",
                CompressType = "quantization",
                HyperParameters = new Dictionary<string, object?>(),
                CustomCalibrationFileIds = new List<string>(),
                QuantizedOutput = baseModel + "-sdk-" + jobId,
                CreateTime = created,
                WorkspaceId = "llm-lposod7dkhzvfgmy",
                UserIdentity = UserId,
                Creator = string.Empty,
                Modifier = string.Empty,
                Group = "quantization"
            };
        }
    }
}
