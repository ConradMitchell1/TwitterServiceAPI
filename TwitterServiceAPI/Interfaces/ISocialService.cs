using System.Text;

namespace TwitterServiceAPI.Interfaces
{
    public interface ISocialService
    {
        public Task<HttpResponseMessage> PostToX(string message);
        public Task<HttpResponseMessage> RefreshAsync();
    }
}
