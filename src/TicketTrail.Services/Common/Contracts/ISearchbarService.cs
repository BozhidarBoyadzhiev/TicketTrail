using System.Threading.Tasks;
using TicketTrail.Services.Common.Models;

namespace TicketTrail.Services.Common.Contracts;

public interface ISearchbarService
{
    Task<SearchModel> SearchAsync(string query);
    Task<SearchModel> GetSuggestionsAsync(string query, int maxResults = 8);
}