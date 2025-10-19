namespace ApiProduct.Controllers.v1;

using ApiProduct.Domain.Products.Features;
using ApiProduct.Domain.Products.Dtos;
using ApiProduct.Resources;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.Threading.Tasks;
using System.Threading;
using Asp.Versioning;
using MediatR;

[ApiController]
[Route("api/v{v:apiVersion}/products")]
[ApiVersion("1.0")]
public sealed class ProductsController(IMediator mediator): ControllerBase
{    

    /// <summary>
    /// Creates a new Product record.
    /// </summary>
    [HttpPost(Name = "AddProduct")]
    public async Task<ActionResult<ProductDto>> AddProduct([FromBody]ProductForCreationDto productForCreation)
    {
        var command = new AddProduct.Command(productForCreation);
        var commandResponse = await mediator.Send(command);

        return CreatedAtRoute("GetProduct",
            new { productId = commandResponse.Id },
            commandResponse);
    }


    /// <summary>
    /// Gets a single Product by ID.
    /// </summary>
    [HttpGet("{productId:guid}", Name = "GetProduct")]
    public async Task<ActionResult<ProductDto>> GetProduct(Guid productId)
    {
        var query = new GetProduct.Query(productId);
        var queryResponse = await mediator.Send(query);
        return Ok(queryResponse);
    }


    /// <summary>
    /// Gets a list of all Products.
    /// </summary>
    [HttpGet(Name = "GetProducts")]
    public async Task<IActionResult> GetProducts([FromQuery] ProductParametersDto productParametersDto)
    {
        var query = new GetProductList.Query(productParametersDto);
        var queryResponse = await mediator.Send(query);

        var paginationMetadata = new
        {
            totalCount = queryResponse.TotalCount,
            pageSize = queryResponse.PageSize,
            currentPageSize = queryResponse.CurrentPageSize,
            currentStartIndex = queryResponse.CurrentStartIndex,
            currentEndIndex = queryResponse.CurrentEndIndex,
            pageNumber = queryResponse.PageNumber,
            totalPages = queryResponse.TotalPages,
            hasPrevious = queryResponse.HasPrevious,
            hasNext = queryResponse.HasNext
        };

        Response.Headers.Append("X-Pagination",
            JsonSerializer.Serialize(paginationMetadata));

        return Ok(queryResponse);
    }


    /// <summary>
    /// Deletes an existing Product record.
    /// </summary>
    [HttpDelete("{productId:guid}", Name = "DeleteProduct")]
    public async Task<ActionResult> DeleteProduct(Guid productId)
    {
        var command = new DeleteProduct.Command(productId);
        await mediator.Send(command);
        return NoContent();
    }


    /// <summary>
    /// Updates an entire existing Product.
    /// </summary>
    [HttpPut("{productId:guid}", Name = "UpdateProduct")]
    public async Task<IActionResult> UpdateProduct(Guid productId, ProductForUpdateDto product)
    {
        var command = new UpdateProduct.Command(productId, product);
        await mediator.Send(command);
        return NoContent();
    }

    // endpoint marker - do not delete this comment
}
