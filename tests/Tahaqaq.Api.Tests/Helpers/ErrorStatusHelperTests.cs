using Tahaqaq.Api.Helpers;
using Tahaqaq.Core.Shared.Constants;

namespace Tahaqaq.Api.Tests.Helpers;

/// <summary>Proves each error code maps to the HTTP status the frontend expects.</summary>
[TestClass]
public sealed class ErrorStatusHelperTests
{
    /// <summary>One row per error code: the full mapping table, so a new code without a status is noticed.</summary>
    [TestMethod]
    [DataRow(ErrorCode.NotFound, 404)]
    [DataRow(ErrorCode.InvalidInput, 400)]
    [DataRow(ErrorCode.Forbidden, 403)]
    [DataRow(ErrorCode.Conflict, 409)]
    public void ToHttpStatus_EachCode_MapsToItsStatus(ErrorCode code, int expectedStatus)
    {
        Assert.AreEqual(expectedStatus, ErrorStatusHelper.ToHttpStatus(code));
    }

    /// <summary>Every value of the enum is covered by a row above (none falls through to 500).</summary>
    [TestMethod]
    public void ToHttpStatus_AllCodes_AreMapped()
    {
        foreach (var code in Enum.GetValues<ErrorCode>())
        {
            Assert.AreNotEqual(500, ErrorStatusHelper.ToHttpStatus(code), $"{code} has no HTTP status.");
        }
    }
}
