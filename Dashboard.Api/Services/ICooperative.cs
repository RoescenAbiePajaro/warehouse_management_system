using Dashboard.Model;

namespace Dashboard.Api.Services
{
    public interface ICooperative
    {
        Task<(IEnumerable<Cooperative>, int)> GetList(string filter, bool inlineCount, int skip, int top, string sort);
        Task<Cooperative> GetDetails(int id);
        Task<Cooperative> Add(Cooperative newRecord);
        Task<Cooperative> Update(Cooperative updatedRecord);
        Task<Cooperative> Delete(Cooperative deletedRecord);
        Task<bool> CheckNameExistence(string name);
        Task<bool> CheckNameExistenceById(int id, string name);
    }
}
