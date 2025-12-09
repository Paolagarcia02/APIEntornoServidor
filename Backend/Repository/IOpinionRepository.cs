using WorkshopAPI.DTOs;

namespace WorkshopAPI.Repositories
{
    public interface IOpinionRepository
    {
        Task<List<GetOpinionDTO>> GetOpinionsAsync();
        Task<GetOpinionDTO> GetOneOpinionAsync(int rating);
        Task<bool> AddOpinionAsync(AddOpinionDTO dto);
        Task<bool> UpdateOpinionAsync(UpdateOpinionDTO dto);
        Task<bool> DeleteOpinionAsync(int id);
    }
}