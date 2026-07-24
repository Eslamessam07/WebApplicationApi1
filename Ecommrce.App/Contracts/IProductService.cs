using System;
using System.Collections.Generic;
using System.Text;
using Ecommerce.Domin.Entities.Products;
using Ecommrce.App.Common;
using Ecommrce.App.DTOs.ProductDtos;
namespace Ecommrce.App.Contracts
{
    public interface IProductService
    {
        Task<Result<IReadOnlyList<ProductDto>>> GetAllProductsAsync(CancellationToken ct = default);
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default);
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default);
        Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default);

    }
}
