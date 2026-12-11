using System.Globalization;
using Kanri.Communication.Requests;
using Kanri.Communication.Responses;
using Kanri.Domain.Repositories;
using Kanri.Exception;
using Kanri.Exception.Exception;
using Kanri.Exception.Exception.Errors;

namespace Kanri.Application.Common;

internal static class Pagination
{
    public static List<FieldError> Validate(RequestPaginationJson request)
    {
        var errors = new List<FieldError>();

        if (request.Page < 1)
            errors.Add(new FieldError(nameof(request.Page), RequestErrors.PageInvalid, ResourcesMessageException.PAGINATION_PAGE_INVALID));

        if (request.PageSize is < 1 or > RequestPaginationJson.MaxPageSize)
            errors.Add(new FieldError(nameof(request.PageSize), RequestErrors.PageSizeInvalid,
                string.Format(CultureInfo.CurrentCulture, ResourcesMessageException.PAGINATION_PAGE_SIZE_INVALID,
                    RequestPaginationJson.MaxPageSize)));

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
