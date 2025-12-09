using WorkshopAPI.DTOs;
using WorkshopAPI.Models;

namespace WorkshopAPI.Services
{
    public interface IOpinionService
    {
        public Task<List<Opinion>> GetOpinionsAsync(DateTime dateDescription, int rating);
        public Task<Opinion> GetOneOpinionAsync(int rating);
        public Task<bool> AddOpinionAsync(AddOpinionDTO dto);
        public Task<bool> UpdateOpinionAsync(UpdateOpinionDTO dto);
        public Task<bool> DeleteOpinionAsync(int id);
    }
}