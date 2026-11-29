using System.Text.Json.Nodes;
using Cnblogs.DashScope.Core;
using Cnblogs.DashScope.Tests.Shared.Utils;
using NSubstitute;

namespace Cnblogs.DashScope.Sdk.UnitTests;

public class HappyOysterSerializationTests
{
    [Fact]
    public async Task HappyOysterCreateWorld_Adventure_NoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureCreateWorldNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterCreateWorldAsync(HappyOysterMode.Adventure, testCase.RequestModel);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)
                                           && Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(false))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterCreateWorld_MissingPerspective_NoSse_ExceptionAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureCreateWorldInvalidNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var act = () => client.HappyOysterCreateWorldAsync(HappyOysterMode.Adventure, testCase.RequestModel);

        // Assert
        // the service answers with status 200 and a business code, the client has to turn it into
        // an exception that keeps the code
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(200, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)
                                           && Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(false))),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [MemberData(nameof(DirectingCreateWorldData))]
    public async Task HappyOysterCreateWorld_Directing_NoSse_RequestAsync(
        HappyOysterCreateWorldInput input,
        JsonObject expectedRequest)
    {
        // Arrange
        // only the request is of interest here: Directing is not served in the region of the
        // captures, the response is the captured one of the Adventure creation
        var (client, handler) = await Sut.GetTestClientAsync(
            await Snapshots.HappyOyster.AdventureCreateWorldNoSse.ToResponseMessageAsync(false));

        // Act
        await client.HappyOysterCreateWorldAsync(HappyOysterMode.Directing, input);

        // Assert
        var expectedJson = expectedRequest.ToJsonString();
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => m.Method == HttpMethod.Post
                                           && m.RequestUri!.PathAndQuery ==
                                           "/api/v2/apps/happyoyster-1.0-directing/openapi/v1/worlds"
                                           && Checkers.IsJsonEquivalent(m.Content!, expectedJson)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HappyOysterGetWorldBuildStatus_Ready_NoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureGetWorldBuildStatusReadyNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterGetWorldBuildStatusAsync(HappyOysterMode.Adventure, Snapshots.HappyOyster.WorldId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterGetWorldBuildStatus_InvalidId_NoSse_ExceptionAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureGetWorldBuildStatusInvalidIdNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var act = () => client.HappyOysterGetWorldBuildStatusAsync(HappyOysterMode.Adventure, "invalid-world-id");

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(200, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HappyOysterGetWorldDetail_Adventure_NoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureGetWorldDetailNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterGetWorldDetailAsync(HappyOysterMode.Adventure, Snapshots.HappyOyster.WorldId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterGetWorldDetail_DeletedWorld_NoSse_ExceptionAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureGetWorldDetailDeletedNoSse;
        var (client, _) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var act = () => client.HappyOysterGetWorldDetailAsync(HappyOysterMode.Adventure, Snapshots.HappyOyster.WorldId);

        // Assert
        // the world does not exist (anymore): a business failure with another code than an invalid id
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(200, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
    }

    [Fact]
    public async Task HappyOysterListWorlds_WithStatus_NoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureListWorldsNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterListWorldsAsync(HappyOysterMode.Adventure, 1, 20, "ready");

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterListWorlds_NoArguments_NoSse_NoQueryStringAsync()
    {
        // Arrange
        // the response is the captured one of another case, only the request matters here
        var (client, handler) = await Sut.GetTestClientAsync(
            await Snapshots.HappyOyster.AdventureListWorldsNoSse.ToResponseMessageAsync(false));

        // Act
        await client.HappyOysterListWorldsAsync(HappyOysterMode.Adventure);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => m.Method == HttpMethod.Get
                                           && m.RequestUri!.PathAndQuery ==
                                           "/api/v2/apps/happyoyster-1.0-adventure/openapi/v1/worlds"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HappyOysterGetTravelCredential_ReadyWorld_NoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureGetTravelCredentialNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterGetTravelCredentialAsync(HappyOysterMode.Adventure, Snapshots.HappyOyster.WorldId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)
                                           && Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(false))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterDeleteWorld_ExistingWorld_NoSse_DeletedAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureDeleteWorldNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterDeleteWorldAsync(HappyOysterMode.Adventure, Snapshots.HappyOyster.WorldId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)
                                           && Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(false))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterDeleteWorld_Twice_NoSse_NotDeletedAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureDeleteWorldAgainNoSse;
        var (client, _) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterDeleteWorldAsync(HappyOysterMode.Adventure, Snapshots.HappyOyster.WorldId);

        // Assert
        // an already deleted world is not an error
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterGetTravelStatus_Running_NoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureGetTravelStatusNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterGetTravelStatusAsync(HappyOysterMode.Adventure, Snapshots.HappyOyster.TravelId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterGetTravelStatus_Completed_NoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureGetTravelStatusCompletedNoSse;
        var (client, _) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterGetTravelStatusAsync(HappyOysterMode.Adventure, Snapshots.HappyOyster.TravelId);

        // Assert
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterGetTravelStatus_WithHeartbeat_NoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureGetTravelStatusHeartbeatNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterGetTravelStatusAsync(
            HappyOysterMode.Adventure,
            Snapshots.HappyOyster.TravelId,
            "PLAYING",
            1788940800000);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterGetTravelStatus_InvalidId_NoSse_ExceptionAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureGetTravelStatusInvalidIdNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var act = () => client.HappyOysterGetTravelStatusAsync(HappyOysterMode.Adventure, "invalid-travel-id");

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(200, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HappyOysterEndTravel_CompletedTravel_NoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureEndTravelNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterEndTravelAsync(HappyOysterMode.Adventure, Snapshots.HappyOyster.TravelId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)
                                           && Checkers.IsJsonEquivalent(m.Content!, testCase.GetRequestJson(false))),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterEndTravel_FailCodeAndUserAgent_NoSse_RequestAsync()
    {
        // Arrange
        // the captured end carries the id alone, the response is reused for the optional members
        // of the documentation example
        var (client, handler) = await Sut.GetTestClientAsync(
            await Snapshots.HappyOyster.AdventureEndTravelNoSse.ToResponseMessageAsync(false));

        // Act
        await client.HappyOysterEndTravelAsync(
            HappyOysterMode.Adventure,
            Snapshots.HappyOyster.TravelId,
            "TRAVEL_NO_STREAM_AUTO_END",
            "your-client/1.2.0");

        // Assert
        var expected = new JsonObject
        {
            ["encryptedTravelId"] = Snapshots.HappyOyster.TravelId,
            ["failCode"] = "TRAVEL_NO_STREAM_AUTO_END",
            ["userAgent"] = "your-client/1.2.0"
        };
        var expectedJson = expected.ToJsonString();
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, Snapshots.HappyOyster.AdventureEndTravelNoSse)
                                           && Checkers.IsJsonEquivalent(m.Content!, expectedJson)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HappyOysterEndTravel_InvalidId_NoSse_ExceptionAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureEndTravelInvalidIdNoSse;
        var (client, _) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var act = () => client.HappyOysterEndTravelAsync(HappyOysterMode.Adventure, "invalid-travel-id");

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(200, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
    }

    [Fact]
    public async Task HappyOysterListTravels_Adventure_NoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureListTravelsNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterListTravelsAsync(HappyOysterMode.Adventure, 1, 20);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterListTravels_WithFilters_NoSse_QueryStringAsync()
    {
        // Arrange
        // the captured list carries the paging only, the response is reused for the filters
        var (client, handler) = await Sut.GetTestClientAsync(
            await Snapshots.HappyOyster.AdventureListTravelsNoSse.ToResponseMessageAsync(false));

        // Act
        await client.HappyOysterListTravelsAsync(
            HappyOysterMode.Acting,
            2,
            50,
            "completed",
            Snapshots.HappyOyster.WorldId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => m.Method == HttpMethod.Get
                                           && m.RequestUri!.PathAndQuery ==
                                           "/api/v2/apps/happyoyster-1.0-acting/openapi/v1/travels?page=2&pageSize=50&status=completed&encryptedWorldId="
                                           + Snapshots.HappyOyster.WorldId),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HappyOysterGetTravelArtifacts_CompletedTravel_NoSse_SuccessAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.AdventureGetTravelArtifactsNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var response = await client.HappyOysterGetTravelArtifactsAsync(HappyOysterMode.Adventure, Snapshots.HappyOyster.TravelId);

        // Assert
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)),
            Arg.Any<CancellationToken>());
        Assert.Equivalent(testCase.ResponseModel, response);
    }

    [Fact]
    public async Task HappyOysterListWorlds_DirectingInBeijing_NoSse_ExceptionAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.DirectingListWorldsNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var act = () => client.HappyOysterListWorldsAsync(HappyOysterMode.Directing, 1, 20);

        // Assert
        // the request goes to the endpoint of the mode, whose gateway denies the access in cn-beijing
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(403, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task HappyOysterListWorlds_ActingInBeijing_NoSse_ExceptionAsync()
    {
        // Arrange
        var testCase = Snapshots.HappyOyster.ActingListWorldsNoSse;
        var (client, handler) = await Sut.GetTestClientAsync(false, testCase);

        // Act
        var act = () => client.HappyOysterListWorldsAsync(HappyOysterMode.Acting, 1, 20);

        // Assert
        var ex = await Assert.ThrowsAsync<DashScopeException>(act);
        Assert.Equal(403, ex.Status);
        Assert.Equivalent(testCase.ResponseModel, ex.Error);
        handler.Received().MockSend(
            Arg.Is<HttpRequestMessage>(m => IsHappyOysterRequest(m, testCase)),
            Arg.Any<CancellationToken>());
    }

    // The HappyOyster endpoints live under /api/v2, so the path of the request line is compared
    // as it is instead of being taken relative to /api/v1.
    private static bool IsHappyOysterRequest(HttpRequestMessage message, RequestSnapshot testCase)
        => message.Method == testCase.GetRequestMethod(false)
           && message.RequestUri!.PathAndQuery == testCase.GetRequestPathAndQuery(false);

    // The request bodies of the documentation of the Directing creation, whose members no capture
    // covers: the simple mode with reference images and the script mode with subjects and acts.
    public static TheoryData<HappyOysterCreateWorldInput, JsonObject> DirectingCreateWorldData
        => new()
        {
            {
                new HappyOysterCreateWorldInput
                {
                    Async = true,
                    CreationModel = "simple",
                    EventStyle = "normal",
                    Prompt = "窗边咖啡馆。黑长发年轻女子穿米色高领毛衣侧坐，左手托腮望向布满雨珠的玻璃窗。木桌上有一杯冒热气的深色咖啡。窗外雨夜暖黄街灯，室内一盏吊灯。安静雨夜。",
                    Resolution = "720p",
                    Layout = "Stable",
                    Narrative = "Calm",
                    InputImages = new List<HappyOysterImage>
                    {
                        new()
                        {
                            Url = "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/images/6a4b3c2d1e0f9fc7.png",
                            ReferenceType = "default"
                        }
                    }
                },
                new JsonObject
                {
                    ["async"] = true,
                    ["creationModel"] = "simple",
                    ["eventStyle"] = "normal",
                    ["prompt"] = "窗边咖啡馆。黑长发年轻女子穿米色高领毛衣侧坐，左手托腮望向布满雨珠的玻璃窗。木桌上有一杯冒热气的深色咖啡。窗外雨夜暖黄街灯，室内一盏吊灯。安静雨夜。",
                    ["resolution"] = "720p",
                    ["layout"] = "Stable",
                    ["narrative"] = "Calm",
                    ["inputImages"] = new JsonArray(
                        new JsonObject
                        {
                            ["url"] = "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/images/6a4b3c2d1e0f9fc7.png",
                            ["referenceType"] = "default"
                        })
                }
            },
            {
                new HappyOysterCreateWorldInput
                {
                    Async = true,
                    CreationModel = "scriptlist",
                    Resolution = "720p",
                    FirstFrameImage = new HappyOysterImage
                    {
                        Url = "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/images/6a4b3c2d1e0f9fc7.png",
                        ReferenceType = "default"
                    },
                    ScriptList = new HappyOysterScriptList
                    {
                        VideoTitle = "苏念·今晚陪你坐一会儿",
                        Synopsis = "少女苏念坐在浅色书桌前正对镜头，陪你慢慢聊天、把今天放下。",
                        Subjects = new List<HappyOysterScriptSubject>
                        {
                            new()
                            {
                                Label = "[character_1]",
                                Name = "苏念",
                                Type = "character",
                                Gender = "female",
                                Age = "少女",
                                Ethnicity = "东亚",
                                Appearance = "黑色中长直发偏分，圆润脸型，米白色针织上衣，二次元动漫风，干净线条",
                                Position = "画面中央，坐在浅色书桌前",
                                Voice = "温柔少女声，语速偏慢，音量适中"
                            }
                        },
                        Acts = new List<HappyOysterScriptAct>
                        {
                            new()
                            {
                                Turn = 1,
                                Content = "[character_1] 坐在浅色书桌前正对镜头，身体微微前倾，眼睛弯起轻声说「来啦，今晚也陪你坐一会儿，慢慢聊」",
                                CameraType = "Push-in",
                                ShotSize = "Medium",
                                Cut = "long-take"
                            },
                            new()
                            {
                                Turn = 2,
                                Content = "[character_1] 双手交叠放在桌上，轻轻点头说「先把今天那些烦心的事，都暂时放到一边吧」",
                                CameraType = "Static",
                                ShotSize = "Medium",
                                Cut = "long-take"
                            },
                            new()
                            {
                                Turn = 3,
                                Content = "[character_1] 微微歪头，表情温和地看着镜头，问「这一天过下来，你还好吗，累不累」",
                                CameraType = "Static",
                                ShotSize = "Medium",
                                Cut = "long-take"
                            }
                        }
                    }
                },
                new JsonObject
                {
                    ["async"] = true,
                    ["creationModel"] = "scriptlist",
                    ["resolution"] = "720p",
                    ["firstFrameImage"] = new JsonObject
                    {
                        ["url"] = "https://g-adoc.alcasset.com/media/maas_docs/sfm-cn/common/images/6a4b3c2d1e0f9fc7.png",
                        ["referenceType"] = "default"
                    },
                    ["scriptList"] = new JsonObject
                    {
                        ["videoTitle"] = "苏念·今晚陪你坐一会儿",
                        ["synopsis"] = "少女苏念坐在浅色书桌前正对镜头，陪你慢慢聊天、把今天放下。",
                        ["subjects"] = new JsonArray(
                            new JsonObject
                            {
                                ["label"] = "[character_1]",
                                ["name"] = "苏念",
                                ["type"] = "character",
                                ["gender"] = "female",
                                ["age"] = "少女",
                                ["ethnicity"] = "东亚",
                                ["appearance"] = "黑色中长直发偏分，圆润脸型，米白色针织上衣，二次元动漫风，干净线条",
                                ["position"] = "画面中央，坐在浅色书桌前",
                                ["voice"] = "温柔少女声，语速偏慢，音量适中"
                            }),
                        ["acts"] = new JsonArray(
                            new JsonObject
                            {
                                ["turn"] = 1,
                                ["content"] = "[character_1] 坐在浅色书桌前正对镜头，身体微微前倾，眼睛弯起轻声说「来啦，今晚也陪你坐一会儿，慢慢聊」",
                                ["cameraType"] = "Push-in",
                                ["shotSize"] = "Medium",
                                ["cut"] = "long-take"
                            },
                            new JsonObject
                            {
                                ["turn"] = 2,
                                ["content"] = "[character_1] 双手交叠放在桌上，轻轻点头说「先把今天那些烦心的事，都暂时放到一边吧」",
                                ["cameraType"] = "Static",
                                ["shotSize"] = "Medium",
                                ["cut"] = "long-take"
                            },
                            new JsonObject
                            {
                                ["turn"] = 3,
                                ["content"] = "[character_1] 微微歪头，表情温和地看着镜头，问「这一天过下来，你还好吗，累不累」",
                                ["cameraType"] = "Static",
                                ["shotSize"] = "Medium",
                                ["cut"] = "long-take"
                            })
                    }
                }
            }
        };
}
