using System.Globalization;
using Kanri.Communication.Requests;
using Kanri.Communication.Responses;
using Kanri.Domain.Repositories;
using Kanri.Exception;

namespace Kanri.Application.Common;

internal static class Pagination
{
    public static List<string> Validate(RequestPaginationJson request)
    {
        var errors = new List<string>();

        if (request.Page < 1)
            errors.Add(ResourcesMessageException.INVALID_PAGE);

        if (request.PageSize is < 1 or > RequestPaginationJson.MaxPageSize)
            errors.Add(string.Format(CultureInfo.CurrentCulture, ResourcesMessageException.INVALID_PAGE_SIZE,
                RequestPaginationJson.MaxPageSize));

        return errors;
    }

    public static ResponsePagedJson<TResponse> ToResponse<TEntity, TResponse>(
        PagedResult<TEntity> page,
        RequestPaginationJson request,
        Func<TEntity, TResponse> map) => new()
    {
        Items = page.Items.Select(map).ToList(),
        Page = request.Page,
        PageSize = request.PageSize,
        TotalItems = page.TotalCount,
        TotalPages = (int)Math.Ceiling(page.TotalCount / (double)request.PageSize)
    };
}
