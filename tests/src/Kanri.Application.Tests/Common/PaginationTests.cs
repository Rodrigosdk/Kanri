using Kanri.Application.Common;
using Kanri.Communication.Requests;
using Kanri.Domain.Repositories;
using Kanri.Exception;
using Shouldly;
using Kanri.Exception.Exception.Errors;

namespace Kanri.Application.Tests.Common;

public class PaginationTests
{
    [Fact(DisplayName = nameof(Deve_NaoRetornarErros_Quando_PaginacaoForValida))]
    [Trait("Application", "Paginação - Validação")]
    public void Deve_NaoRetornarErros_Quando_PaginacaoForValida()
    {
        var errors = Pagination.Validate(new RequestPaginationJson
            { Page = 1, PageSize = RequestPaginationJson.MaxPageSize });

        errors.ShouldBeEmpty();
    }

    [Theory(DisplayName = nameof(Deve_RetornarErro_Quando_PaginaForMenorQueUm))]
    [Trait("Application", "Paginação - Validação")]
    [InlineData(0)]
    [InlineData(-1)]
    public void Deve_RetornarErro_Quando_PaginaForMenorQueUm(int page)
    {
        var errors = Pagination.Validate(new RequestPaginationJson { Page = page });

        errors.ShouldHaveSingleItem().Code.ShouldBe(RequestErrors.PageInvalid);
    }

    [Theory(DisplayName = nameof(Deve_RetornarErro_Quando_TamanhoDaPaginaEstiverForaDoLimite))]
    [Trait("Application", "Paginação - Validação")]
    [InlineData(0)]
    [InlineData(RequestPaginationJson.MaxPageSize + 1)]
    public void Deve_RetornarErro_Quando_TamanhoDaPaginaEstiverForaDoLimite(int pageSize)
    {
        var errors = Pagination.Validate(new RequestPaginationJson { PageSize = pageSize });

        errors.ShouldHaveSingleItem().Message
            .ShouldContain(RequestPaginationJson.MaxPageSize.ToString(System.Globalization.CultureInfo.CurrentCulture));
    }

    [Fact(DisplayName = nameof(Deve_CalcularTotalDePaginas_Quando_ConverterParaResposta))]
    [Trait("Application", "Paginação - Resposta")]
    public void Deve_CalcularTotalDePaginas_Quando_ConverterParaResposta()
    {
        var page = new PagedResult<int>([1, 2], 41);
        var request = new RequestPaginationJson { Page = 2, PageSize = 20 };

        var response = Pagination.ToResponse(page, request, item => item * 10);

        response.Items.ShouldBe([10, 20]);
        response.Page.ShouldBe(2);
        response.PageSize.ShouldBe(20);
        response.TotalItems.ShouldBe(41);
        response.TotalPages.ShouldBe(3);
    }
}
