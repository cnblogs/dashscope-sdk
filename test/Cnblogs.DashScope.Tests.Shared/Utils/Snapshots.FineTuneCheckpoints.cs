using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class FineTuneCheckpoints
    {
        private const string FaceChainJobId = "ft-202611211737-8a9a";
        private const string TextLoRaJobId = "ft-202611291620-3f11";
        private const string TextSftJobId = "ft-202611291620-0c17";
        private const string ImageJobId = "ft-202611291639-892f";
        private const string UnknownJobId = "ft-000000000000-0000";

        // The single checkpoint of a succeeded facechain job, published as its tuned model. The
        // service joins the job id and the checkpoint name with a hyphen in the full name, and
        // answers neither the checkpoint id nor the model display name the documentation lists.
        public static readonly RequestSnapshot<DashScopeFineTuneCheckpointList> FaceChainNoSse = new(
            "list-fine-tune-checkpoints",
            new DashScopeFineTuneCheckpointList(
                "6c7118de-29af-9fab-b2e2-641c5ed78823",
                new List<DashScopeFineTuneCheckpoint>
                {
                    new()
                    {
                        FullName = FaceChainJobId + "-checkpoint-1",
                        Checkpoint = "checkpoint-1",
                        JobId = FaceChainJobId,
                        Step = 1,
                        Status = "SUCCEEDED",
                        ModelName = FaceChainJobId,
                        CreateTime = new DateTime(2026, 11, 21, 17, 42, 14),
                        ExpireTime = new DateTime(2026, 12, 6, 17, 42, 14)
                    }
                }));

        // The checkpoint of a succeeded LoRA text generation job, published as its tuned model.
        // Unlike the facechain job it carries the checkpoint id and the model display name, and
        // its step is the number of training steps.
        public static readonly RequestSnapshot<DashScopeFineTuneCheckpointList> TextLoRaNoSse = new(
            "get-fine-tune-lora-checkpoints",
            new DashScopeFineTuneCheckpointList(
                "d21ae901-818b-9082-b2de-3741a899f72a",
                new List<DashScopeFineTuneCheckpoint>
                {
                    new()
                    {
                        CheckpointId = TextLoRaJobId + ":checkpoint-11",
                        FullName = TextLoRaJobId + ":checkpoint-11",
                        Checkpoint = "checkpoint-11",
                        JobId = TextLoRaJobId,
                        Step = 11,
                        Status = "SUCCEEDED",
                        ModelName = "qwen3-8b-ft-202611291620-3f11",
                        ModelDisplayName = "sdk-text-lora",
                        CreateTime = new DateTime(2026, 11, 29, 16, 38, 27),
                        ExpireTime = new DateTime(2026, 12, 14, 16, 38, 27),
                        OutputModelDeleted = false
                    }
                }));

        // The single checkpoint of a succeeded full parameter job on qwen3.5-flash, published as
        // its tuned model. The model family names its checkpoints after the training iteration
        // instead of the step: `iter_0000001` for step 1, where qwen3-8b answers `checkpoint-11`.
        public static readonly RequestSnapshot<DashScopeFineTuneCheckpointList> TextFlashNoSse = new(
            "get-fine-tune-flash-checkpoints",
            new DashScopeFineTuneCheckpointList(
                "b68e81ab-06b0-99e0-9d49-9bdef4e8b7ad",
                new List<DashScopeFineTuneCheckpoint>
                {
                    new()
                    {
                        CheckpointId = "ft-202611291803-8ffb:iter_0000001",
                        FullName = "ft-202611291803-8ffb:iter_0000001",
                        Checkpoint = "iter_0000001",
                        JobId = "ft-202611291803-8ffb",
                        Step = 1,
                        Status = "SUCCEEDED",
                        ModelName = "qwen3.5-flash-2026-02-23-ft-202611291803-8ffb",
                        ModelDisplayName = "sdk-text-flash",
                        CreateTime = new DateTime(2026, 11, 29, 18, 21, 39),
                        ExpireTime = new DateTime(2026, 12, 14, 18, 21, 39),
                        OutputModelDeleted = false
                    }
                }));

        // The full parameter SFT job, which ran two epochs, while it ran: the checkpoint of the
        // first epoch is saved but not ready yet, so it has no model.
        public static readonly RequestSnapshot<DashScopeFineTuneCheckpointList> TextSftRunningNoSse = new(
            "get-fine-tune-sft-checkpoints-running",
            new DashScopeFineTuneCheckpointList(
                "b0658480-aea9-9d61-b39e-5fb3d9896891",
                new List<DashScopeFineTuneCheckpoint> { EpochOneCheckpoint() }));

        // The same job once it succeeded: the final checkpoint is published as the tuned model
        // and ordered first, while the checkpoint of the first epoch still waits to be exported.
        public static readonly RequestSnapshot<DashScopeFineTuneCheckpointList> TextSftNoSse = new(
            "get-fine-tune-sft-checkpoints",
            new DashScopeFineTuneCheckpointList(
                "02f49907-167e-9301-b486-47f0acd4a138",
                new List<DashScopeFineTuneCheckpoint> { FinalCheckpoint(), EpochOneCheckpoint() }));

        // Exporting the checkpoint of the first epoch: the export was accepted, the checkpoint is
        // processing and has its model already, named by the requested display name.
        public static readonly RequestSnapshot<DashScopeFineTuneCheckpointList> TextSftExportingNoSse = new(
            "get-fine-tune-sft-checkpoints-exporting",
            new DashScopeFineTuneCheckpointList(
                "32d7b980-f4f1-9be7-99cd-50b214cd33a5",
                new List<DashScopeFineTuneCheckpoint>
                {
                    FinalCheckpoint(),
                    EpochOneCheckpoint() with
                    {
                        Status = "PROCESSING",
                        ModelName = "qwen3-8b-sdkcnb-ft-202611291620-0c17-c12",
                        ModelDisplayName = "sdk-text-sft-epoch-1"
                    }
                }));

        // The same list 31 minutes after the export was accepted: the checkpoint of the first
        // epoch succeeded and is published under its own model, the list is unchanged otherwise.
        public static readonly RequestSnapshot<DashScopeFineTuneCheckpointList> TextSftExportedNoSse = new(
            "get-fine-tune-sft-checkpoints-exported",
            new DashScopeFineTuneCheckpointList(
                "c6214cd0-5e92-962d-9186-7271fe4d624d",
                new List<DashScopeFineTuneCheckpoint>
                {
                    FinalCheckpoint(),
                    EpochOneCheckpoint() with
                    {
                        Status = "SUCCEEDED",
                        ModelName = "qwen3-8b-sdkcnb-ft-202611291620-0c17-c12",
                        ModelDisplayName = "sdk-text-sft-epoch-1"
                    }
                }));

        // The export of the checkpoint of the first epoch was accepted.
        public static readonly RequestSnapshot<DashScopeFineTuneCheckpointExport> ExportNoSse = new(
            "export-fine-tune-checkpoint",
            new DashScopeFineTuneCheckpointExport("3503ee4a-8707-9e1a-abf7-7e0fb97fd9a7", true));

        // The same export again: the model name is taken. The service answers with status 200
        // and the code in the body, not with the false the documentation announces.
        public static readonly RequestSnapshot<DashScopeError> ExportAgainNoSse = new(
            "export-fine-tune-checkpoint-again",
            new DashScopeError
            {
                Code = "Conflict",
                Message = "Model name already exists",
                RequestId = "95cb5419-1025-9540-a8f9-8d6d6d4a6f33"
            });

        // A checkpoint that does not exist: once the job published its maximum number of models,
        // the export is rejected for that reason.
        public static readonly RequestSnapshot<DashScopeError> ExportUnknownCheckpointNoSse = new(
            "export-fine-tune-checkpoint-unknown",
            new DashScopeError
            {
                Code = "InvalidParameter",
                Message = "Cannot publish more models: maximum limit reached.",
                RequestId = "be188567-8ad0-9995-afbb-032498d4c67f"
            });

        // An unknown job is answered differently per route: the checkpoint list and the export
        // with status 200 and the NotFound code in the body, the validation routes with status 404.
        public static readonly RequestSnapshot<DashScopeError> ListUnknownNoSse = new(
            "list-fine-tune-checkpoints-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "job ft-000000000000-0000 not found.",
                RequestId = "15818ca6-4b21-9743-970a-028952a3c472"
            });

        public static readonly RequestSnapshot<DashScopeError> ExportUnknownJobNoSse = new(
            "export-fine-tune-checkpoint-unknown-job",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "job ft-000000000000-0000 not found.",
                RequestId = "14381541-c786-96a3-af37-efa23c960425"
            });

        // The image generation job validated its checkpoints after every epoch: two checkpoints
        // produced a preview for the validation dataset, answered while the job was still running.
        public static readonly RequestSnapshot<DashScopeFineTuneValidationResultList> ImageValidationResultsNoSse
            = new(
                "get-fine-tune-image-validation-results-running",
                new DashScopeFineTuneValidationResultList(
                    "a2c29eb3-5a9b-999f-8c95-8c24b48e12c1",
                    new List<DashScopeFineTuneValidationResult> { new("checkpoint-3"), new("checkpoint-6") }));

        // The facechain model has no validation previews: an empty list.
        public static readonly RequestSnapshot<DashScopeFineTuneValidationResultList> ValidationResultsEmptyNoSse
            = new(
                "list-fine-tune-validation-results",
                new DashScopeFineTuneValidationResultList(
                    "5630baee-3fa1-9d98-80b5-e13c2e93281b",
                    new List<DashScopeFineTuneValidationResult>()));

        // The previews of the first validated checkpoint: one image per validation data, with
        // the generation details. Unlike the documentation, which describes the previews of the
        // video models, the image models answer the image url and its size.
        public static readonly RequestSnapshot<DashScopeFineTuneValidationDetails> ImageValidationDetailsNoSse = new(
            "get-fine-tune-validation-details",
            new DashScopeFineTuneValidationDetails(
                "b1eb705c-28fe-968c-961d-41e49115b52f",
                new DashScopeFineTuneValidationDetailPage(1, 10, 2, new List<DashScopeFineTuneValidationDetail>
                {
                    new()
                    {
                    Prompt = "s86b5p, 人物在拥挤的早高峰地铁车厢内，抓着扶手，背景是模糊的乘客和车窗外的隧道灯光，身穿普通的上班族白衬衫和黑色西裤，人物站立面向镜头，半身照，写实抓拍感。",
                    ImgPath = "https://finetune-swap-wulanchabu.oss-cn-wulanchabu.aliyuncs.com/datasets/artifacts/cognitive/result/ft-202611291639-892f/checkpoint-3/image_00000000.png?Expires=1796029794&OSSAccessKeyId=LTAI5tDAubSHmnPEoxJ7o5EF&Signature=JMBU5dnFk%2FYJ%2F6lw1ys98Teu9nM%3D",
                    Width = 1024,
                    Height = 1024,
                    Step = 3,
                    Epoch = 1,
                    Seed = 0,
                    Idx = 0,
                    EvalInferenceMode = "acc",
                    EvalBackend = "diffsynth_engine",
                    EvalModel = "/tuatara-repo/artifacts/cognitive/models/modelscope/models/Qwen-Image/qwen-image2-dev-acc-edit-0227",
                    },
                    new()
                    {
                    Prompt = "s86b5p, 人物在游艇的甲板上，背景是湛蓝的深海和白色的海鸥，阳光直射，带着墨镜反射出光芒，身穿度假风的亚麻衬衫和沙滩裤，人物站立面向镜头，全身照，奢华度假风。",
                    ImgPath = "https://finetune-swap-wulanchabu.oss-cn-wulanchabu.aliyuncs.com/datasets/artifacts/cognitive/result/ft-202611291639-892f/checkpoint-3/image_00000001.png?Expires=1796029794&OSSAccessKeyId=LTAI5tDAubSHmnPEoxJ7o5EF&Signature=gadBMRNAp6mVDDEBLS5r2RFtPEo%3D",
                    Width = 1024,
                    Height = 1024,
                    Step = 3,
                    Epoch = 1,
                    Seed = 0,
                    Idx = 1,
                    EvalInferenceMode = "acc",
                    EvalBackend = "diffsynth_engine",
                    EvalModel = "/tuatara-repo/artifacts/cognitive/models/modelscope/models/Qwen-Image/qwen-image2-dev-acc-edit-0227",
                    },
                })));

        // The second page of the previews of the other checkpoint, with a page size of one: the
        // second validation data.
        public static readonly RequestSnapshot<DashScopeFineTuneValidationDetails> ImageValidationDetailsPagedNoSse
            = new(
                "get-fine-tune-validation-details-paged",
                new DashScopeFineTuneValidationDetails(
                    "8e3f56c3-764b-90a7-bb1d-e5e79439ec30",
                    new DashScopeFineTuneValidationDetailPage(2, 1, 2, new List<DashScopeFineTuneValidationDetail>
                    {
                        new()
                        {
                        Prompt = "s86b5p, 人物在游艇的甲板上，背景是湛蓝的深海和白色的海鸥，阳光直射，带着墨镜反射出光芒，身穿度假风的亚麻衬衫和沙滩裤，人物站立面向镜头，全身照，奢华度假风。",
                        ImgPath = "https://finetune-swap-wulanchabu.oss-cn-wulanchabu.aliyuncs.com/datasets/artifacts/cognitive/result/ft-202611291639-892f/checkpoint-6/image_00000001.png?Expires=1796029794&OSSAccessKeyId=LTAI5tDAubSHmnPEoxJ7o5EF&Signature=Il9MTyjOTsSmKkYBUzr%2FKQYpXM8%3D",
                        Width = 1024,
                        Height = 1024,
                        Step = 6,
                        Epoch = 2,
                        Seed = 0,
                        Idx = 1,
                        EvalInferenceMode = "acc",
                        EvalBackend = "diffsynth_engine",
                        EvalModel = "/tuatara-repo/artifacts/cognitive/models/modelscope/models/Qwen-Image/qwen-image2-dev-acc-edit-0227",
                        },
                    })));

        public static readonly RequestSnapshot<DashScopeError> ValidationResultsUnknownNoSse = new(
            "list-fine-tune-validation-results-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "job ft-000000000000-0000 not found.",
                RequestId = "c4cd2131-76d3-9ba9-a75d-43356e8dfe9b"
            });

        public static readonly RequestSnapshot<DashScopeError> ValidationDetailsUnknownNoSse = new(
            "get-fine-tune-validation-details-unknown",
            new DashScopeError
            {
                Code = "NotFound",
                Message = "job ft-000000000000-0000 not found.",
                RequestId = "b017a6ff-6b19-9fcd-9283-798f268a563a"
            });

        // The validation details of a model without validation previews are not supported, the
        // service fails with an internal error instead of answering an empty page.
        public static readonly RequestSnapshot<DashScopeError> ValidationDetailsUnsupportedNoSse = new(
            "get-fine-tune-validation-details-unsupported",
            new DashScopeError
            {
                Code = "InternalError",
                Message = "Internal server error.",
                RequestId = "8722f3c8-43a9-92c5-8a5d-37ece5062986"
            });

        // The final checkpoint of the full parameter SFT job: published as the tuned model, the
        // display name is the name of the job.
        private static DashScopeFineTuneCheckpoint FinalCheckpoint()
        {
            return new DashScopeFineTuneCheckpoint
            {
                CheckpointId = TextSftJobId + ":checkpoint-24",
                FullName = TextSftJobId + ":checkpoint-24",
                Checkpoint = "checkpoint-24",
                JobId = TextSftJobId,
                Step = 24,
                Status = "SUCCEEDED",
                ModelName = "qwen3-8b-sdkcnb-ft-202611291620-0c17",
                ModelDisplayName = "sdk-text-sft",
                CreateTime = new DateTime(2026, 11, 29, 16, 40, 47),
                ExpireTime = new DateTime(2026, 12, 14, 16, 40, 47),
                OutputModelDeleted = false
            };
        }

        // The checkpoint of the first epoch of the full parameter SFT job: saved after 12 steps,
        // not published until it is exported.
        private static DashScopeFineTuneCheckpoint EpochOneCheckpoint()
        {
            return new DashScopeFineTuneCheckpoint
            {
                CheckpointId = TextSftJobId + ":checkpoint-12",
                FullName = TextSftJobId + ":checkpoint-12",
                Checkpoint = "checkpoint-12",
                JobId = TextSftJobId,
                Step = 12,
                Status = "PENDING",
                CreateTime = new DateTime(2026, 11, 29, 16, 39, 38),
                ExpireTime = new DateTime(2026, 12, 14, 16, 39, 38),
                OutputModelDeleted = false
            };
        }
    }
}
