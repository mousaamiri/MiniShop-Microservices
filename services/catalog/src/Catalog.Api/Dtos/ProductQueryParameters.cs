using System.ComponentModel.DataAnnotations;

namespace Catalog.Api.Dtos;

public class ProductQueryParameters
{
    [Range(1, int.MaxValue)]
    public int Page { get; set; } = 1;

    [Range(1, int.MaxValue)]
    public int PageSize { get; set; } = 20;
}
