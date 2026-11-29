using System.Globalization;
using Cnblogs.DashScope.Core;

namespace Cnblogs.DashScope.Tests.Shared.Utils;

public static partial class Snapshots
{
    public static class HappyOyster
    {
        // The captures come from one Adventure world (cn-beijing): created for the capture, entered
        // once and deleted afterwards. The ids stay as captured, they are not credentials.
        public const string WorldId = "GmLRTp19vAvvn0tI54DO45PfYDD8oIEAiFdEIsPYJpseXZFiVk889HrvHtCxWWeB";
        public const string TravelId = "GmLRTp19vAvvn0tI54DO483VW0cjhxDJzx6SaOeErWrvYWx9jdVEIlPMdelwsS6b";

        private const string FirstFrame =
            "https://cdn8.aorizon.com/user-uploads/9000000000001/8adaad4edada45eca557548bbdff3dc6.png?v=2&image_process=resize,h_480";

        private const string Prompt =
            "第三人称跟拍：一名身穿黑色防寒服、头戴黑色头盔的骑手骑着黑色雪地摩托驶向远方，履带扬起细雪。前方是积雪覆盖的针叶林，更远处是日照岩壁的陡峭雪山与蓝天白云。冬日晴空，雪地高光强烈，开阔冷冽。";

        public static readonly RequestSnapshot<HappyOysterCreateWorldInput, HappyOysterResponse<HappyOysterWorldBuildStatus>>
            AdventureCreateWorldNoSse = new(
                "happyoyster-adventure-create-world",
                new HappyOysterCreateWorldInput
                {
                    Async = true,
                    Perspective = "third_person",
                    Prompt = Prompt,
                    FirstFrameImage = new HappyOysterImage
                    {
                        Url = "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/images/6a4b3c2d1e0f9fc6.png"
                    }
                },
                // the world is built in the background, the call only returns its id
                new HappyOysterResponse<HappyOysterWorldBuildStatus>(
                    "47fb7878-a129-9190-94bd-777b2451061f",
                    new HappyOysterWorldBuildStatus(WorldId, "generating")));

        // The perspective is required by Adventure, the service rejects the request before a world is created.
        public static readonly RequestSnapshot<HappyOysterCreateWorldInput, DashScopeError> AdventureCreateWorldInvalidNoSse =
            new(
                "happyoyster-adventure-create-world-invalid",
                new HappyOysterCreateWorldInput
                {
                    Async = true,
                    Prompt = Prompt,
                    FirstFrameImage = new HappyOysterImage
                    {
                        Url = "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/images/6a4b3c2d1e0f9fc6.png"
                    }
                },
                new DashScopeError
                {
                    Code = "400000",
                    Message = "perspective is required",
                    RequestId = "95ef28b1-51b2-95ac-a72c-dc3547465c70"
                });

        public static readonly RequestSnapshot<HappyOysterResponse<HappyOysterWorldBuildStatus>> AdventureGetWorldBuildStatusReadyNoSse =
            new(
                "happyoyster-adventure-get-world-build-status-ready",
                new HappyOysterResponse<HappyOysterWorldBuildStatus>(
                    "e600a362-9550-9d1d-8ad0-3515e48a9f59",
                    // the first frame is the uploaded image, resized by the service
                    new HappyOysterWorldBuildStatus(
                        WorldId,
                        "ready",
                        FirstFrame: FirstFrame,
                        Name: "霜岭",
                        Mode: 1,
                        Resolution: "480p")));

        public static readonly RequestSnapshot<DashScopeError> AdventureGetWorldBuildStatusInvalidIdNoSse = new(
            "happyoyster-adventure-get-world-build-status-invalid-id",
            new DashScopeError
            {
                Code = "400000",
                Message = "invalid encryptedWorldId",
                RequestId = "65d4a659-6b1b-9c72-8e76-ec350f6ef373"
            });

        public static readonly RequestSnapshot<HappyOysterResponse<HappyOysterWorldDetail>> AdventureGetWorldDetailNoSse = new(
            "happyoyster-adventure-get-world-detail",
            new HappyOysterResponse<HappyOysterWorldDetail>(
                "2cfbad00-ef4d-97c9-8ae1-7f93f2a7dc72",
                new HappyOysterWorldDetail(
                    WorldId,
                    "ready",
                    Mode: 1,
                    Name: "霜岭",
                    Prompt: Prompt,
                    CreationModel: "simple",
                    Perspective: "third_person",
                    UploadMode: "first_frame",
                    Resolution: "480p",
                    // the service never returns the base64 content, and echoes the upload mode as the reference type
                    FirstFrameImage: new HappyOysterImage { Url = FirstFrame, ReferenceType = "first_frame" },
                    CreatedAt: ParseTime("2026-11-29T03:27:33.221+00:00"),
                    UpdatedAt: ParseTime("2026-11-29T03:27:45.952+00:00"))));

        // The world was deleted right before: the detail of a world that does not exist (anymore) is a business failure.
        public static readonly RequestSnapshot<DashScopeError> AdventureGetWorldDetailDeletedNoSse = new(
            "happyoyster-adventure-get-world-detail-deleted",
            new DashScopeError
            {
                Code = "403001",
                Message = "World does not belong to the current developer.",
                RequestId = "c9afa88d-38e9-9353-ad6e-af7f5e33e6c0"
            });

        public static readonly RequestSnapshot<HappyOysterResponse<HappyOysterWorldList>> AdventureListWorldsNoSse = new(
            "happyoyster-adventure-list-worlds",
            new HappyOysterResponse<HappyOysterWorldList>(
                "e7e3fc03-7181-90ea-801d-779a926d9b36",
                new HappyOysterWorldList(
                    new List<HappyOysterWorldListItem>
                    {
                        new(
                            WorldId,
                            "ready",
                            Name: "霜岭",
                            Mode: 1,
                            CreatedAt: ParseTime("2026-11-29T03:27:33.221+00:00"),
                            Perspective: "third_person",
                            CreationModel: "simple",
                            UploadMode: "first_frame",
                            Resolution: "480p")
                    },
                    new HappyOysterPagination(1, 20, 1, false))));

        // The ticket is a one-time credential, the captured value is redacted in the raw file by hand.
        public static readonly RequestSnapshot<HappyOysterResponse<HappyOysterTravelCredential>> AdventureGetTravelCredentialNoSse =
            new(
                "happyoyster-adventure-get-travel-credential",
                new HappyOysterResponse<HappyOysterTravelCredential>(
                    "55480757-a1a7-909f-af5e-7ba567e5ceca",
                    new HappyOysterTravelCredential("tk_<redacted>", 1800, WorldId)));

        public static readonly RequestSnapshot<HappyOysterResponse<HappyOysterWorldDeletion>> AdventureDeleteWorldNoSse = new(
            "happyoyster-adventure-delete-world",
            new HappyOysterResponse<HappyOysterWorldDeletion>(
                "e404b1b0-cff8-9beb-b559-6e4659d5df3e",
                new HappyOysterWorldDeletion(WorldId, true)));

        // Deleting the world a second time is not an error, the service reports that nothing was deleted.
        public static readonly RequestSnapshot<HappyOysterResponse<HappyOysterWorldDeletion>> AdventureDeleteWorldAgainNoSse =
            new(
                "happyoyster-adventure-delete-world-again",
                new HappyOysterResponse<HappyOysterWorldDeletion>(
                    "46a3c72c-5396-97f5-a4a3-131e21f73fc7",
                    new HappyOysterWorldDeletion(WorldId, false)));

        public static readonly RequestSnapshot<HappyOysterResponse<HappyOysterTravelStatus>> AdventureGetTravelStatusNoSse = new(
            "happyoyster-adventure-get-travel-status",
            new HappyOysterResponse<HappyOysterTravelStatus>(
                "e23ab2d3-a5b9-9df9-8cb9-411c6381e3b0",
                new HappyOysterTravelStatus(
                    TravelId,
                    "running",
                    RtcStatus: "STREAMING",
                    UpdateTime: ParseTime("2026-11-29T03:28:54.940Z"),
                    UserInstructions: new List<HappyOysterUserInstruction>(),
                    CharacterActions: new List<string> { "dash", "jump", "crouch", "attack" },
                    EnvironmentActions: new List<string>(),
                    Resolution: "480p")));

        public static readonly RequestSnapshot<HappyOysterResponse<HappyOysterTravelStatus>> AdventureGetTravelStatusCompletedNoSse =
            new(
                "happyoyster-adventure-get-travel-status-completed",
                new HappyOysterResponse<HappyOysterTravelStatus>(
                    "c64c00a1-d082-9a0b-bf28-84d04616847f",
                    new HappyOysterTravelStatus(
                        TravelId,
                        "completed",
                        UpdateTime: ParseTime("2026-11-29T03:29:50.235Z"),
                        UserInstructions: new List<HappyOysterUserInstruction>(),
                        CharacterActions: new List<string> { "dash", "jump", "crouch", "attack" },
                        EnvironmentActions: new List<string>(),
                        Resolution: "480p")));

        // The playing status a client reports goes to the query string, the answer is the status as above.
        public static readonly RequestSnapshot<HappyOysterResponse<HappyOysterTravelStatus>> AdventureGetTravelStatusHeartbeatNoSse =
            new(
                "happyoyster-adventure-get-travel-status-heartbeat",
                new HappyOysterResponse<HappyOysterTravelStatus>(
                    "ddd072f1-50b4-9de1-b6f8-22a9e272a050",
                    new HappyOysterTravelStatus(
                        TravelId,
                        "completed",
                        UpdateTime: ParseTime("2026-11-29T03:29:50.235Z"),
                        UserInstructions: new List<HappyOysterUserInstruction>(),
                        CharacterActions: new List<string> { "dash", "jump", "crouch", "attack" },
                        EnvironmentActions: new List<string>(),
                        Resolution: "480p")));

        public static readonly RequestSnapshot<DashScopeError> AdventureGetTravelStatusInvalidIdNoSse = new(
            "happyoyster-adventure-get-travel-status-invalid-id",
            new DashScopeError
            {
                Code = "400000",
                Message = "invalid encryptedTravelId",
                RequestId = "22f5b912-3307-9a5a-990a-aa4207fe6476"
            });

        // The travel had ended by itself before the capture, ending it again returns its final state.
        public static readonly RequestSnapshot<HappyOysterResponse<HappyOysterTravelEndResult>> AdventureEndTravelNoSse = new(
            "happyoyster-adventure-end-travel",
            new HappyOysterResponse<HappyOysterTravelEndResult>(
                "0c4eb782-7252-9665-8b82-64eb53cdbe66",
                new HappyOysterTravelEndResult(
                    TravelId,
                    "completed",
                    EndedAt: ParseTime("2026-11-29T03:29:09Z"),
                    DurationSec: 12)));

        public static readonly RequestSnapshot<DashScopeError> AdventureEndTravelInvalidIdNoSse = new(
            "happyoyster-adventure-end-travel-invalid-id",
            new DashScopeError
            {
                Code = "400000",
                Message = "invalid encryptedTravelId",
                RequestId = "3f3635f5-e2eb-9332-b672-f2ab48a5ac7a"
            });

        public static readonly RequestSnapshot<HappyOysterResponse<HappyOysterTravelList>> AdventureListTravelsNoSse = new(
            "happyoyster-adventure-list-travels",
            new HappyOysterResponse<HappyOysterTravelList>(
                "ad506ff7-561d-9007-839b-4508b05e3d34",
                new HappyOysterTravelList(
                    new List<HappyOysterTravelListItem>
                    {
                        new(
                            TravelId,
                            "completed",
                            WorldId,
                            Mode: 1,
                            BillingDurationSec: 13,
                            CreatedAt: ParseTime("2026-11-29T03:28:52.505+00:00"),
                            EndedAt: ParseTime("2026-11-29T03:29:09.973+00:00"))
                    },
                    new HappyOysterPagination(1, 20, 1, false))));

        public static readonly RequestSnapshot<HappyOysterResponse<HappyOysterTravelArtifacts>> AdventureGetTravelArtifactsNoSse =
            new(
                "happyoyster-adventure-get-travel-artifacts",
                new HappyOysterResponse<HappyOysterTravelArtifacts>(
                    "0e75c63d-ae2d-9d3c-8dba-c5277119ecb2",
                    new HappyOysterTravelArtifacts(
                        TravelId,
                        "ready",
                        new HappyOysterArtifactVideos(
                            new HappyOysterArtifactVideo(
                                "https://cdn8.aorizon.com/record/delta-stream_rtc/2728ff96-cce2-47a3-9c0a-04bc8d08cbc2_1000000000549003_user_2_camera/2026-11-29-11-28-56_2026-11-29-11-29-07.mp4?v=2",
                                "ready",
                                Resolution: "480p",
                                DurationSec: 12,
                                BillingDurationSec: 13),
                            new HappyOysterArtifactVideo(
                                "https://cdn8.aorizon.com/uploads/media-process/compose_travel_playback/2026-11-29/f96caa68-bfb7-401e-b619-2d920d3272f9.mp4?v=2",
                                "ready",
                                Resolution: "480p",
                                DurationSec: 12,
                                BillingDurationSec: 13),
                            new HappyOysterArtifactVideo(
                                "https://cdn8.aorizon.com/uploads/media-process/compose_travel_playback/2026-11-29/c924d9a0-29d4-41ec-8d3f-83a21de7b4cc.mp4?v=2",
                                "ready",
                                Resolution: "480p",
                                DurationSec: 12,
                                BillingDurationSec: 13),
                            new HappyOysterArtifactVideo(
                                "https://cdn8.aorizon.com/uploads/media-process/compose_travel_playback/2026-11-29/28fd21f4-9f48-4d2b-b9c2-7ca20058d310.mp4?v=2",
                                "ready",
                                Resolution: "480p",
                                DurationSec: 12,
                                BillingDurationSec: 13)),
                        Resolution: "480p")));

        // The documentation serves Directing and Acting in ap-southeast-1 and us-east-1 only: the
        // gateway of cn-beijing denies the access before the request reaches the service.
        public static readonly RequestSnapshot<DashScopeError> DirectingListWorldsNoSse = new(
            "happyoyster-directing-list-worlds",
            new DashScopeError
            {
                Code = "AccessDenied",
                Message = "Access denied",
                RequestId = "e05e6ed0-e6e1-9929-9231-7d72bd473563"
            });

        public static readonly RequestSnapshot<DashScopeError> ActingListWorldsNoSse = new(
            "happyoyster-acting-list-worlds",
            new DashScopeError
            {
                Code = "AccessDenied",
                Message = "Access denied",
                RequestId = "fa5744c5-73aa-9059-a622-00f54da2b2a2"
            });

        private static DateTimeOffset ParseTime(string value) => DateTimeOffset.Parse(value, CultureInfo.InvariantCulture);
    }
}
