namespace Kanri.Api.IntegrationTests.SystemInfo;

public abstract class SystemTestBase(KanriApplicationFactory factory) : BaseIntegrationTest(factory)
{
    protected const string InformationSystem = "/system/info";
    
}
