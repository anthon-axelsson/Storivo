using Microsoft.AspNetCore.Mvc;
using Storivo.Core.Interfaces;
using Storivo.Core.Entities;

namespace Storivo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;

        public ProductsController(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Product>>> GetAllAsync()
        {
            var products = await _productRepository.GetAllAsync();

            return Ok(products);
        }
    }
}