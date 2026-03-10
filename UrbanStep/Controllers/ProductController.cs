using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Usecase.Product_UC;
using UrbanStep.Application.UseCaseDTO.Product_DTO;
using UrbanStep.Application.UseCaseDTO.Product_DTO.DeleteProduct;
using UrbanStep.Application.UseCaseDTO.Product_DTO.GetByID;
using UrbanStep.Application.UseCaseDTO.Product_DTO.UpdateProduct;
using UrbanStep.Domain.Entity.ECategory;

namespace UrbanStep.API.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductController : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromServices] CreateProduct_UC uc,
             [FromServices] IRepository<Accessories, long> accessoriesRepo,
            [FromBody] ProductDTOInput input,
            CancellationToken ct)
        {
            var exists = await accessoriesRepo.AnyAsync(x => x.AccessoriesID == input.AccessoriesID, ct);
            if (!exists)
                return BadRequest(new { message = "AccessoriesID not found." });

            var result = await uc.HandleAsync(input, ct);

            return CreatedAtAction(nameof(GetById), new { id = result.ProductID }, result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromServices] GetAllProducts_UC uc,
            CancellationToken ct)
        {
            var result = await uc.HandleAsync(ct);
            return Ok(result);
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById(
         [FromServices] GetProductById_UC uc,
         [FromRoute] long id,
          CancellationToken ct)
        {
            var result = await uc.HandleAsync(new ProductGetByIDInput(id), ct);
            if (result is null) return NotFound();
            return Ok(result);
        }


        [HttpPut("{id:long}")]
        public async Task<IActionResult> Update(
            [FromServices] UpdateProduct_UC uc,
            [FromRoute] long id,
            [FromBody] UpdateProductInput input,
            CancellationToken ct)
        {
            if (id != input.ProductID) return BadRequest("ProductID mismatch.");

            var result = await uc.HandleAsync(input, ct);
            if (result is null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete(
            [FromServices] DeleteProduct_UC uc,
            [FromRoute] long id,
            [FromBody] DeleteProductInput input,
            CancellationToken ct)
        {
            if (id != input.ProductID)
                return BadRequest("ProductID mismatch.");

            var ok = await uc.HandleAsync(input, ct);

            if (!ok)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id:long}/permanent")]
        public async Task<IActionResult> PermanentDelete(
            [FromServices] PermanentDeleteProduct_UC uc,
            [FromRoute] long id,
            [FromBody] DeleteProductInput input,
            CancellationToken ct)
        {
            if (id != input.ProductID)
                return BadRequest("ProductID mismatch.");

            try
            {
                var ok = await uc.HandleAsync(input, ct);
                if (!ok) return NotFound();
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (DbUpdateException)
            {
                return Conflict(new { message = "Cannot permanently delete this product because related data still exists." });
            }
        }
    }
}
