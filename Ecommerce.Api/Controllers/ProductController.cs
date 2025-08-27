using Ecommerce.Api.Contracts;
using Ecommerce.Api.Dtos;
using Ecommerce.Api.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Api.Controllers;

public class ProductController : GeneralController
{ 
    private IBaseService<Product> _productService;
   
    public ProductController (IBaseService<Product> productService)
    {
        _productService = productService;
    }

    [ProducesResponseType(StatusCodes.Status200OK)]
    [Route("GetById")]
    [HttpGet]
    public async Task<IActionResult> GetById([FromQuery] int id)
    {
        var product = _productService.GetById(id);
        return Ok(product);
    }
    
    [ProducesResponseType(StatusCodes.Status200OK)]
    [Route("GetAll")]
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int id)
    {
        var products = _productService.GetAll();
        return Ok(products);
    }
    
    [ProducesResponseType(StatusCodes.Status200OK)]
    [Route("Add")]
    [HttpPost]
    public async Task<IActionResult> Add([FromBody] AddProduct product)
    {
        Product oProduct = new Product()
        {
            Name = product.Name
        };
        var result = _productService.Add(oProduct);
        return Ok(result);
    }
    
    [ProducesResponseType(StatusCodes.Status200OK)]
    [Route("Update")]
    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateProduct product)
    {
        Product oProduct = new Product()
        {
            Name = product.Name
        };
        var result = _productService.Update(oProduct);
        return Ok(result);

    }
    
    [ProducesResponseType(StatusCodes.Status200OK)]
    [Route("Delete")]
    [HttpDelete]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var result = _productService.Delete(id);
        return Ok(result);
    }
}