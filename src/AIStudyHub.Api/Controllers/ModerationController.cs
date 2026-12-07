using AIStudyHub.Api.Entities;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Identity;using Microsoft.AspNetCore.Mvc;
namespace AIStudyHub.Api.Controllers;
[ApiController][Route("api/moderation/users")][Authorize(Policy="Student.Ban")]
public class ModerationController(UserManager<ApplicationUser> users):ControllerBase{
[HttpPut("{id}/active")]public async Task<IActionResult>SetActive(string id,[FromBody]ActiveInput input){var user=await users.FindByIdAsync(id);if(user==null)return NotFound();if(user.Id==users.GetUserId(User))return BadRequest(new{message="Không thể tự vô hiệu hóa tài khoản đang đăng nhập."});var targetRoles=await users.GetRolesAsync(user);if(!User.IsInRole("Admin")&&targetRoles.Any(r=>r=="Admin"||r=="Moderator"))return Forbid();user.IsActive=input.IsActive;var result=await users.UpdateAsync(user);if(!result.Succeeded)return BadRequest(new{errors=result.Errors.Select(x=>x.Description)});return Ok(new{user.Id,user.Email,user.IsActive});}
public record ActiveInput(bool IsActive);
}