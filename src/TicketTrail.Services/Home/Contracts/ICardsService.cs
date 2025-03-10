using System;
using System.Threading.Tasks;
using TicketTrail.Services.Home.Models;

namespace TicketTrail.Services.Home.Contracts;

public interface ICardsService
{
    Task<CardsModel> GetCardsAsync();
}