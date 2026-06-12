using LibraryService.WebAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace LibraryService.WebAPI.Services
{
    public interface IFraudService
    {
        Task<List<Fraud>> GetAllAsync();
        Task<Fraud> CreateAsync(Fraud fraud);
    }
}
