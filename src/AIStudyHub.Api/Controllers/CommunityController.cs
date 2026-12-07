using AIStudyHub.Api.Data;using AIStudyHub.Api.Entities;using Microsoft.AspNetCore.Authorization;using Microsoft.AspNetCore.Identity;using Microsoft.AspNetCore.Mvc;using Microsoft.EntityFrameworkCore;
namespace AIStudyHub.Api.Controllers;
[ApiController][Authorize][Route("api/courses/{courseId:int}/discussion")]public class CommunityController(AppDbContext db,UserManager<ApplicationUser> users):ControllerBase{
[HttpGet]public async Task<IActionResult>List(int courseId)=>Ok(await db.DiscussionPosts.AsNoTracking().Where(p=>p.CourseId==courseId).OrderByDescending(p=>p.CreatedAt).Take(100).Select(p=>new{id=p.Id,p.CourseId,userName=p.User!.FullName,p.Content,p.CreatedAt}).ToListAsync());
[HttpPost]public async Task<IActionResult>Create(int courseId,[FromBody]PostInput d){if(string.IsNullOrWhiteSpace(d.Content)||d.Content.Length>2000)return BadRequest();var uid=users.GetUserId(User)!;if(!await db.Enrollments.AnyAsync(e=>e.CourseId==courseId&&e.StudentId==uid))return Forbid();var p=new DiscussionPost{CourseId=courseId,UserId=uid,Content=d.Content.Trim()};db.DiscussionPosts.Add(p);await db.SaveChangesAsync();return Ok(new{id=p.Id});}
public record PostInput(string Content);
}