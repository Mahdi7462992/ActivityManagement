using ActivityManagement.Models.DomainModels;

namespace ActivityManagement.Models.Services.Contracts
{
    public interface IDailyRepository : IRepository<Daily, IEnumerable<Daily>>
    {
    }
}
