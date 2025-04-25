using Dashboard.Model;

namespace Dashboard.Web.Services
{
    public interface ICooperative
    {
        Task<IEnumerable<Cooperative>> GetList();
        Task<Cooperative> GetDetails(int id);
        Task<Cooperative> Add(Cooperative newRecord);
        Task<Cooperative> Update(Cooperative updatedRecord);
        Task<Cooperative> Delete(Cooperative deletedRecord);
        Task<bool> CheckNameExistence(string name);
        Task<bool> CheckNameExistenceById(int id, string name);
    }
}
