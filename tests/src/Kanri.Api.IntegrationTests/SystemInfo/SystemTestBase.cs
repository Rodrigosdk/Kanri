namespace Kanri.Api.IntegrationTests.SystemInfo;

public abstract class SystemTestBase(KanriApplicationFactory factory) : BaseIntegrationTest(factory)
{
    protected const string InformationSystem = "/api/v1/system/info";
    
}
