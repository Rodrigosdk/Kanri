using System.Net;

namespace Kanri.Exception.Exception;

// Uma regra de negócio do domínio foi violada (dado inválido ou operação não permitida no estado atual)
public class DomainRuleException(string message, string code) : KanriException(message, code)
{
    public override HttpStatusCode GetStatusCode()
    {
        return HttpStatusCode.UnprocessableContent;
    }

    public override List<string> GetErrorMessages()
    {
        return [Message];
    }
}
