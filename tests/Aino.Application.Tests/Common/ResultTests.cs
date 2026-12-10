using Aino.Application.Common;

namespace Aino.Application.Tests.Common;

public class ResultTests
{
    [Fact]
    public void Success_ReturnsSuccessfulResult()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.False(result.IsFailure);
    }

    [Fact]
    public void Fail_ReturnsFailedResultWithErrorMessage()
    {
        var result = Result.Fail("Email sudah dipakai");

        Assert.False(result.IsSuccess);
        Assert.True(result.IsFailure);
        Assert.Equal("Email sudah dipakai", result.ErrorMessage);
    }

    [Fact]
    public void GenericSuccess_CarriesValue()
    {
        var result = Result<int>.Success(42);

        Assert.True(result.IsSuccess);
        Assert.Equal(42, result.Value);
    }

    [Fact]
    public void GenericFail_HasNoValue()
    {
        var result = Result<string>.Fail("Data tidak ditemukan");

        Assert.True(result.IsFailure);
        Assert.Null(result.Value);
        Assert.Equal("Data tidak ditemukan", result.ErrorMessage);
    }
}
