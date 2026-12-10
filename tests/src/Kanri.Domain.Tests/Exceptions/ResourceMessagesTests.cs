using System.Collections;
using System.Globalization;
using Kanri.Exception;
using Shouldly;

namespace Kanri.Domain.Tests.Exceptions;

public class ResourceMessagesTests
{
    [Fact(DisplayName = nameof(Deve_TerMensagemEmIngles_Quando_MensagemExistirEmPortugues))]
    [Trait("Domain", "Exceções - Mensagens")]
    public void Deve_TerMensagemEmIngles_Quando_MensagemExistirEmPortugues()
    {
        var resources = ResourcesMessageException.ResourceManager;
        var portuguese = resources.GetResourceSet(CultureInfo.InvariantCulture, true, false)!;
        var english = resources.GetResourceSet(new CultureInfo("en"), true, false)!;

        foreach (DictionaryEntry entry in portuguese)
            english.GetString((string)entry.Key).ShouldNotBeNullOrWhiteSpace($"{entry.Key} sem mensagem em inglês");
    }
}
