using ActivityManagement.ApplicationServices.Contracts;
using ActivityManagement.ApplicationServices.Dtos.DailyDtos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ActivityManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        private readonly IDailyService _dailyService;
        public TasksController(IDailyService dailyService)
        {
            _dailyService = dailyService;
        }

        #region [- GetAll() -]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            Guard_DailyService();
            var getAllResponse = await _dailyService.GetAll();
            var response = getAllResponse.Value.GetDailyServiceDtos;
            return new JsonResult(response);
        }
        #endregion

        #region [- Get() -]
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            Guard_DailyService();
            var dto = new GetDailyServiceDto() { Id = id };
            var getResponse = await _dailyService.Get(dto);
            var response = getResponse.Value;
            if (response is null)
            {
                return new JsonResult("NotFound");
            }
            return new JsonResult(response);
        }
        #endregion

        #region [- Post() -]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] PostDailyServiceDto dto)
        {
            Guard_DailyService();
            var postedDto = new GetDailyServiceDto()
            {
                Title = dto.Title,
                Description = dto.Description,
                IsCompleted = dto.IsCompleted
            };
            var getResponse = await _dailyService.Get(postedDto);

            if (ModelState.IsValid && getResponse.Value is null)
            {
                var postResponse = await _dailyService.Post(dto);
                return new JsonResult(postResponse);
            }
            else if (ModelState.IsValid && getResponse.Value is not null)
            {
                return Conflict(dto);
            }
            else
            {
                return BadRequest();
            }
        }
        #endregion

        #region [- Put() -]

        [HttpPut("{id}")]
        public async Task<IActionResult> Put([FromRoute] Guid id, [FromBody] PutDailyServiceDto dto)
        {
            Guard_DailyService();

            if (id != dto.Id)
            {
                return BadRequest("Id in URL and body do not match.");
            }

            var updateDaily = await _dailyService.Put(dto);
            return new JsonResult(updateDaily);
        }

        #endregion

        #region [- Delete() -]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            Guard_DailyService();

            var getDto = new GetDailyServiceDto()
            {
                Id = id,
            };
            var daily = await _dailyService.Get(getDto);
            if (daily == null)
            {
                return NotFound("daily not found");
            }
            var deleteResponse = await _dailyService.Delete(id);
            if (deleteResponse == null || !deleteResponse.IsSuccessful)
            {
                return UnprocessableEntity("Failed to delete the daily service.");
            }
            return NoContent();
        }
        #endregion

        #region [- DailyServiceGuard() -]
        private ObjectResult Guard_DailyService()
        {
            if (_dailyService is null)
            {
                return Problem($" {nameof(_dailyService)} is null.");
            }

            return null;
        }
        #endregion
    }
}
