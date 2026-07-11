using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebApplication1.DTOs.Topic.Request;
using WebApplication1.DTOs.Topic.Response;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class TopicService : ITopicService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<TopicService> _logger;

        public TopicService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<TopicService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<TopicResponse>> GetAllTopicsAsync()
        {
            _logger.LogInformation("Getting all topics");
            var topics = await _unitOfWork.Topics.GetAllAsync();
            return _mapper.Map<IEnumerable<TopicResponse>>(topics);
        }

        public async Task<TopicResponse?> GetTopicByIdAsync(int id)
        {
            _logger.LogInformation("Getting topic by id: {Id}", id);
            var topic = await _unitOfWork.Topics.GetByIdAsync(id);
            if (topic == null) return null;
            return _mapper.Map<TopicResponse>(topic);
        }

        public async Task<TopicResponse> CreateTopicAsync(CreateTopicRequest request)
        {
            _logger.LogInformation("Creating topic: {Name}", request.TopName);

            var exists = await _unitOfWork.Topics.ExistsAsync(t => t.TopId == request.TopId);
            if (exists)
            {
                throw new InvalidOperationException($"Topic with ID {request.TopId} already exists");
            }

            var topic = _mapper.Map<Topic>(request);
            await _unitOfWork.Topics.AddAsync(topic);
            await _unitOfWork.CompleteAsync();

            return _mapper.Map<TopicResponse>(topic);
        }

        public async Task UpdateTopicAsync(int id, UpdateTopicRequest request)
        {
            _logger.LogInformation("Updating topic with id: {Id}", id);
            var topic = await _unitOfWork.Topics.GetByIdAsync(id);
            if (topic == null)
            {
                throw new KeyNotFoundException($"Topic with ID {id} not found");
            }

            _mapper.Map(request, topic);
            _unitOfWork.Topics.Update(topic);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteTopicAsync(int id)
        {
            _logger.LogInformation("Deleting topic with id: {Id}", id);
            var topic = await _unitOfWork.Topics.GetByIdAsync(id);
            if (topic == null)
            {
                throw new KeyNotFoundException($"Topic with ID {id} not found");
            }

            _unitOfWork.Topics.Delete(topic);
            await _unitOfWork.CompleteAsync();
        }
    }
}
