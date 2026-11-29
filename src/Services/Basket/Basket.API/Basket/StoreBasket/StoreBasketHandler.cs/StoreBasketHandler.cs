using Basket.API.Models;
using BuildingBlocks.CQRS;

namespace Basket.API.Basket.StoreBasket
{
    public record StoreBasketCommand(ShoppingCart Cart) : ICommand<StoreBasketResult>;
    public record StoreBasketResult(string UserName);
    internal class StoreBasketHandler(IDocumentSession session)
        : ICommandHandler<StoreBasketCommand, StoreBasketResult>
    {
        public async Task<StoreBasketResult> Handle(StoreBasketCommand command, CancellationToken cancellationToken)
        {
            session.Store(command.Cart);
            await session.SaveChangesAsync(cancellationToken);

            return new StoreBasketResult(command.Cart.UserName);
        }
    }
}
