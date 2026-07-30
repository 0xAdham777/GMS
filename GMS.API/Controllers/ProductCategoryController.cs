using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.ProductCategory;
using GMS.DataAccess.DTOs.ProductCategory;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/ProductCategoryAPI")]
    [ApiController]
    public class ProductCategoryController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllProductCategories")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<ProductCategoryDTO>>> GetAllProductCategories()
        {
            var categories = await ProductCategory.GetAllProductCategories();

            if (categories.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(categories);
        }

        [HttpGet("GetById/{id}", Name = "GetProductCategoryById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductCategoryDTO>> GetProductCategoryById(int id)
        {
            var validation = await ProductCategoryValidation.ValidateGetProductCategoryAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var category = await ProductCategory.Find(id);

            return Ok(category!.PCDTO);
        }

        [HttpGet("Search/{value}", Name = "SearchProductCategories")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<ProductCategoryDTO>>> SearchProductCategories(string value)
        {
            var categories = await ProductCategory.Search(value);

            if (categories.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(categories);
        }

        [HttpPost("Add", Name = "AddProductCategory")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ProductCategoryDTO>> AddProductCategory([FromBody] AddProductCategoryDTO dto)
        {
            var categoryDTO = new ProductCategoryDTO(
                0, dto.CategoryName, dto.Description
            );

            var validation = await ProductCategoryValidation.ValidateAddProductCategoryAsync(categoryDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var category = new ProductCategory(categoryDTO);

            var result = await category.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetProductCategoryById", new { id = category.ProductCategoryID }, category.PCDTO);
        }

        [HttpPut("Update", Name = "UpdateProductCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductCategoryDTO>> UpdateProductCategory([FromBody] UpdateProductCategoryDTO dto)
        {
            var categoryDTO = new ProductCategoryDTO(
                dto.ProductCategoryID, dto.CategoryName, dto.Description
            );

            var validation = await ProductCategoryValidation.ValidateUpdateProductCategoryAsync(categoryDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var category = new ProductCategory(categoryDTO, enMode.Update);

            var result = await category.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(category.PCDTO);
        }

        [HttpGet("GetPage", Name = "GetProductCategoriesPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetProductCategoriesPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await ProductCategory.GetProductCategoriesPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpDelete("Delete/{id}", Name = "DeleteProductCategory")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteProductCategory(int id)
        {
            var validation = await ProductCategoryValidation.ValidateDeleteProductCategoryAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await ProductCategory.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
