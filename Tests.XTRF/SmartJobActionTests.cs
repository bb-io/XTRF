using Apps.XTRF.Shared.Models;
using Apps.XTRF.Shared.Models.Identifiers;
using Apps.XTRF.Smart.Actions;
using Apps.XTRF.Smart.Models.Identifiers;
using Apps.XTRF.Smart.Models.Requests.SmartJob;
using Blackbird.Applications.Sdk.Common.Files;
using XTRF.Base;

namespace Tests.XTRF;

[TestClass]
public class SmartJobActionTests : TestBase
{
    private SmartJobActions Actions => new(InvocationContext, FileManager);
    
    [TestMethod]
    public async Task UploadDeliveredFileToJob_IsSuccess()
    {
        // Arrange
        var job = new JobIdentifier { JobId = "TRIFLRPGKRE3NMGMR43KEEO6OI" };
        var file = new FileWrapper { File = new FileReference { Name = "test.json" } };
        var category = new SmartFileCategoryIdentifier { Category = "BILINGUAL_DOC" };
        var input = new UploadDeliveredFileToJobRequest
        {
            SourceLanguageId = "240",
            TargetLanguageId = "219"
        };

        // Act
        await Actions.UploadDeliveredFileToJob(job, file, category, input);
    }
}