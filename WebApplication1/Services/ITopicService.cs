using System.Collections.Generic;
using System.Threading.Tasks;
using WebApplication1.DTOs.Topic.Request;
using WebApplication1.DTOs.Topic.Response;

namespace WebApplication1.Services
{
    public interface ITopicService
    {
        Task<IEnumerable<TopicResponse>> GetAllTopicsAsync();
        Task<TopicResponse?> GetTopicByIdAsync(int id);
        Task<TopicResponse> CreateTopicAsync(CreateTopicRequest request);
        Task UpdateTopicAsync(int id, UpdateTopicRequest request);
        Task DeleteTopicAsync(int id);
    }
}
