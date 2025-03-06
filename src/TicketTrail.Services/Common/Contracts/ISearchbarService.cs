using System.Threading.Tasks;
using TicketTrail.Services.Common.Models;

namespace TicketTrail.Services.Common.Contracts;

public interface ISearchbarService
{
    Task<SearchModel> SearchAsync(string query, int? take = null, int? skip = null);
    Task<SearchModel> GetSuggestionsAsync(string query, int maxResults = 8);
}