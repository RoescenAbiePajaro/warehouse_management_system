using Dashboard.Api.Data;
using Dashboard.Api.Helpers;
using Dashboard.Model;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Text.RegularExpressions;

namespace Dashboard.Api.Services
{
    public class RCooperative: ICooperative
    {
        private readonly DashboardApiContext _context;

        public RCooperative(DashboardApiContext _context)
        {
            this._context = _context;
        }

        public async Task<Cooperative> Add(Cooperative newRecord)
        {
            var result = await _context.Cooperative.AddAsync(newRecord);
            await _context.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Cooperative> Delete(Cooperative deletedRecord)
        {
            var result = await _context.Cooperative.FirstOrDefaultAsync(a => a.Id == deletedRecord.Id && a.IsDeleted == false);
            if (result != null)
            {
                result.IsDeleted = true;
                await _context.SaveChangesAsync();
                return result;
            }
            return null;
        }

        public async Task<Cooperative> GetDetails(int id)
        {
            Cooperative result = await _context.Cooperative.FirstOrDefaultAsync(a => a.Id == id);
            return result;
        }

        public async Task<(IEnumerable<Cooperative>, int)> GetList(string filter, bool inlineCount, int skip, int top, string sort)
        {
            IEnumerable<Cooperative> item = new List<Cooperative>();
            int count = 0;
            if (inlineCount)
            {
                List<string> filterList = new List<string>();
                string s = (sort != null) ? DynamicLinqExpression.GetSortString(sort) : "Id DESC";
                if (!String.IsNullOrEmpty(filter))
                {
                    string pattern = @"(?![substringof]+)'(?<val>((\w+\W\w+)|(\w+)|(\w+, \w+)))',tolower\((?<key>(\w+))";
                    MatchCollection matches = Regex.Matches(filter, pattern, RegexOptions.IgnoreCase);
                    foreach (Match match in matches)
                    {
                        filterList.Add(match.Groups["key"].Value + ".Contains(\"" + match.Groups["val"].Value + "\")");
                    }
                }
                string search = (filterList.Count > 0) ? String.Join(" OR ", filterList) : "Id>0";
                item = await _context.Cooperative.Where(search).Where(a => a.IsDeleted == false).OrderBy(s).Skip(skip).Take(top).ToListAsync();
                count = await _context.Cooperative.Where(search).Where(a => a.IsDeleted == false).CountAsync();
            }
            else
            {
                item = await _context.Cooperative.Where(a => a.IsDeleted == false).ToListAsync();
                count = item.Count();
            }
            return (item, count);
        }

        public async Task<Cooperative> Update(Cooperative updatedRecord)
        {
            var result = await _context.Cooperative.FirstOrDefaultAsync(a => a.Id == updatedRecord.Id && a.IsDeleted == false);
            if (result != null)
            {
                result.Abbr = updatedRecord.Abbr;
                result.Province = updatedRecord.Province;
                await _context.SaveChangesAsync();
                return result;
            }
            return null;
        }

        public async Task<bool> CheckNameExistence(string name)
        {
            var exist = await _context.Cooperative.AnyAsync(a => a.Name == name && a.IsDeleted == false);
            return exist;
        }

        public async Task<bool> CheckNameExistenceById(int id, string name)
        {
            var exist = await _context.Cooperative.AnyAsync(a => a.Name == name && a.Id != id && a.IsDeleted == false);
            return exist;
        }
    }
}
