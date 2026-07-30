using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.Product;
using GMS.DataAccess.DTOs.Product;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/ProductAPI")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllProducts")]
        [ProducesResponseType(typeof(List<ProductDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<ProductDTO>>> GetAllProducts()
        {
            var products = await Product.GetAllProducts();
            if (products.Count == 0)
                return NotFound(Messages.NotFound);
            return Ok(products);
        }

        [HttpGet("GetById/{id}", Name = "GetProductById")]
        [ProducesResponseType(typeof(ProductDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDTO>> GetProductById(int id)
        {
            var validation = await ProductValidation.ValidateGetProductAsync(id);
            if (!validation.Success)
                return BadRequest(validation.Message);

            var product = await Product.Find(id);

            if (product == null)
                return NotFound(validation.Message);

            return Ok(product.PDTO);
        }

        [HttpPost("Add", Name = "AddProduct")]
        [ProducesResponseType(typeof(ProductDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductDTO>> AddProduct([FromBody] AddProductDTO dto)
        {
            var productDTO = new ProductDTO(
                0, dto.ProductCategoryID, dto.ProductName, dto.PurchasePrice,
                dto.SellingPrice, dto.QuantityInStock, dto.Description
            );

            var validation = await ProductValidation.ValidateAddProductAsync(productDTO);
            if (!validation.Success)
                return BadRequest(validation.Message);

            var product = new Product(productDTO);

            var result = await product.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetProductById", new { id = product.ProductID }, product.PDTO);
        }

        [HttpPut("Update", Name = "UpdateProduct")]
        [ProducesResponseType(typeof(ProductDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateProduct([FromBody] UpdateProductDTO dto)
        {
            var productDTO = new ProductDTO(
                dto.ProductID, dto.ProductCategoryID, dto.ProductName, dto.PurchasePrice,
                dto.SellingPrice, dto.QuantityInStock, dto.Description
            );

            var validation = await ProductValidation.ValidateUpdateProductAsync(productDTO);
            if (!validation.Success)
            {
                if (validation.Message == Messages.ProductNotFound)
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var product = new Product(productDTO, enMode.Update);

            var result = await product.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

        [HttpGet("GetPage", Name = "GetProductsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetProductsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await Product.GetProductsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeleteProduct")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var validation = await ProductValidation.ValidateDeleteProductAsync(id);
            if (!validation.Success)
            {
                if (validation.Message == Messages.ProductNotFound)
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Product.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
