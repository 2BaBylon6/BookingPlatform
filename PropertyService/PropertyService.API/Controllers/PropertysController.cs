using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PropertyService.API.Controllers
{
    public class PropertysController : ControllerBase
    {
        [Authorize]
        [HttpPost("create")]
        public async Task<IActionResult> Create()
        {
            return Ok();
        }
        [Authorize]
        [HttpPatch("update")]
        public async Task<IActionResult> Update()
        {
            return Ok();
        }

        [Authorize]
        [HttpDelete("delete")]
        public async Task<IActionResult> Delete()
        {
            return Ok();
        }

        [Authorize]
        [HttpPatch("qwe")]
        public async Task<IActionResult> SwitchStatus()
        {

        }
    }
}
