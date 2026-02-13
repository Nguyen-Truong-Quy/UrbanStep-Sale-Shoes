//using Microsoft.AspNetCore.Mvc;
//using UrbanStep.Application.UseCaseDTO.OptionalType_DTO;
//using UrbanStep.Application.UseCaseDTO.OptionalType_DTO.DeleteOptionalType_DTO;
//using UrbanStep.Application.UseCaseDTO.OptionalType_DTO.GetByIdOptionalType_DTO;
//using UrbanStep.Application.UseCaseDTO.OptionalType_DTO.UpdateOptionalType_DTO;
//using UrbanStep.Application.Usecase.OptionalType_UC;

//namespace UrbanStep.Api.Controllers
//{
//    [ApiController]
//    [Route("api/optional-types")]
//    public sealed class OptionalTypesController : ControllerBase
//    {
//        [HttpGet]
//        public async Task<IActionResult> GetAll(
//            [FromServices] GetAllOptionalTypes_UC uc,
//            CancellationToken ct)
//        {
//            var result = await uc.HandleAsync(ct);
//            return Ok(result);
//        }

//        [HttpGet("{id:int}")]
//        public async Task<IActionResult> GetById(
//            [FromRoute] int id,
//            [FromServices] GetOptionalTypeById_UC uc,
//            CancellationToken ct)
//        {
//            var result = await uc.HandleAsync(new GetByIdOptionalTypeInput(id), ct); // :contentReference[oaicite:9]{index=9}
//            return Ok(result);
//        }

//        [HttpPost]
//        public async Task<IActionResult> Create(
//            [FromBody] OptionalTypeInput input,
//            [FromServices] CreateOptionalType_UC uc,
//            CancellationToken ct)
//        {
//            var result = await uc.HandleAsync(input, ct);
//            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
//        }

//        [HttpPut("{id:int}")]
//        public async Task<IActionResult> Update(
//            [FromRoute] int id,
//            [FromBody] OptionalTypeInput input,
//            [FromServices] UpdateOptionalType_UC uc,
//            CancellationToken ct)
//        {
//            var result = await uc.HandleAsync(new UpdateOptionalTypeInput(id, input.Code, input.Name), ct); // :contentReference[oaicite:10]{index=10}
//            return Ok(result);
//        }

//        [HttpDelete("{id:int}")]
//        public async Task<IActionResult> Delete(
//            [FromRoute] int id,
//            [FromServices] DeleteOptionalType_UC uc,
//            CancellationToken ct)
//        {
//            var ok = await uc.HandleAsync(new DeleteOptionalTypeInput(id), ct); // :contentReference[oaicite:11]{index=11}
//            return ok ? NoContent() : NotFound();
//        }
//    }
//}
