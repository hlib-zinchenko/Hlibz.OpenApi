namespace Hlibz.OpenApi.AspNetCore.Tests;

public sealed class OpenApiDocumentGenerationTests
{
    [Fact]
    public void IsRunning_UnderTestRunner_IsFalse() => Assert.False(OpenApiDocumentGeneration.IsRunning);
}
