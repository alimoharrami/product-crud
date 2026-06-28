
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductPR.Api.Models;
using ProductPR.Api.Repositories;
using ProductPR.Api.DTOs;
using ProductPR.Api.Services;

namespace ProductPR.Api.Controllers;


[ApiController]
[Route("api/[controller]")]

public class ProductController : ControllerBase
{
    private readonly ProductInterface _repository;

    public ProductController(ProductInterface repository)
    {
        _repository = repository;
    }


    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products =  await _repository.GetAll();

        var ProductDtos = products.Select(p => new ProductDto
        {
            Id = p.Id,
            Name = p.Name,
            Price = p.Price
        });

        return Ok(ProductDtos);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _repository.GetById(id);
        if(product is null)
            return NotFound();
        
        var ProductDto = new ProductDto{
            Id = product.Id,
            Name = product.Name,
            Price = product.Price
        };

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create(ProductDto  productDto)
    {
            var product = new Product
            {
                Name = productDto.Name,
                Price = productDto.Price
            };

        await _repository.Create(product); 

        return Ok(product);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, ProductDto productDto)
    {
                    var product = new Product
            {
                Id = productDto.Id,
                Name = productDto.Name,
                Price = productDto.Price
            };

         await _repository.Update(product);

        return Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _repository.Delete(id);

        return NoContent();
    }
}