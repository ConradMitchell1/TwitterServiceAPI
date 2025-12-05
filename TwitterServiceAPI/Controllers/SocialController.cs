using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Tweetinvi;
using TwitterServiceAPI.Interfaces;
using TwitterServiceAPI.Models;

namespace TwitterServiceAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SocialController : Controller
    {
        private readonly ISocialService _socialService;
        public SocialController(ISocialService socialService)
        {
            _socialService = socialService;
        }

        // POST: /api/social/post
        //
        // Post message to twitter account.
        //
        [HttpPost("post")]
        public async Task<IActionResult> PostToX([FromBody] PostToXRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest("Message cannot be empty.");
            }

            var response = await  _socialService.PostToX(request.Message);
            var responseBody = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) 
            {
                return StatusCode((int)response.StatusCode, responseBody);
            }
            
            return Ok(responseBody);

        }
        // POST: /api/social/refresh
        //
        // Used for refreshing token when expired using the refresh token, replace UserAccessToken and RefreshToken.
        //
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken()
        {
            var resp = await _socialService.RefreshAsync();
            var json = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
            {
                return StatusCode((int)resp.StatusCode, json);
            }

            using var doc = JsonDocument.Parse(json);
            var newAccess = doc.RootElement.GetProperty("access_token").GetString();
            var newRefresh = doc.RootElement.GetProperty("refresh_token").GetString();
            return Ok(new { newAccess, newRefresh });
        }
                
    }
}
