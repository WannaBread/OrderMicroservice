using Gateway.Models;
using Microsoft.AspNetCore.Mvc;
using Presentation.Grpc;

namespace Gateway.Controllers;

[ApiController]
[Route("products")]
public class ProductController : ControllerBase
{
    private readonly ProductService.ProductServiceClient _client;

    public ProductController(ProductService.ProductServiceClient client)
    {
        _client = client;
    }

    [HttpPost]
    public async Task<ActionResult<long>> CreateAsync(
        [FromBody] ProductDto product,
        CancellationToken cancellationToken)
    {
        CreateProductReply createProductReply = await _client.CreateProductAsync(
            new CreateProductRequest
            {
                Name = product.ProductName,
                Price = (float)product.ProductPrice,
            },
            cancellationToken: cancellationToken);
        return Ok(createProductReply.Id);
    }
}