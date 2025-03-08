using System.Threading.Tasks;
using TicketTrail.Data;
using TicketTrail.Services.Common.Models;

namespace TicketTrail.Services.Common.Contracts;

public interface ISearchbarService
{
    Task<SearchModel> SearchAsync(ApplicationUser user, string query, int? take = null, int? skip = null);
    Task<SearchModel> GetSuggestionsAsync(ApplicationUser user, string query, int maxResults = 8);
}