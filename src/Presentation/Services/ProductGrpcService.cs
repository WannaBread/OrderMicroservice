using Core.Abstractions.Services;
using Grpc.Core;
using Presentation.Grpc;

namespace Presentation.Services;

public class ProductGrpcService : ProductService.ProductServiceBase
{
    private readonly IProductService _productService;

    public ProductGrpcService(IProductService productService)
    {
        _productService = productService;
    }

    public override async Task<CreateProductReply> CreateProduct(
        CreateProductRequest request,
        ServerCallContext context)
    {
        long productId = await _productService.CreateProductAsync(request.Name, (decimal)request.Price);
        return new CreateProductReply { Id = productId };
    }
}