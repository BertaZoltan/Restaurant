using Mapster;
using Restaurant.DataAccess.Models;
using Restaurant.Shared.Models;

namespace Restaurant.WebApi.Infrastructure
{
    public class MappingRegister : IRegister
    {
        /// <summary>
        /// Define mapping rules here
        /// </summary>
        /// <param name="config"></param>
        public void Register(TypeAdapterConfig config)
        {
            //config.Default.PreserveReference(true);

            config.NewConfig<MenuItem, MenuItemResponseDto>()
                .Map(dest => dest.CategoryName, src => src.Category.Name);

            config.NewConfig<MenuItemRequestDto, MenuItem>()
                .Ignore(dest => dest.Id)
                //.Ignore(dest => dest.IsAvailable)
                .Ignore(dest => dest.DeletedAt)
                .Ignore(dest => dest.OrderItems)
                .Ignore(dest => dest.Category);

            config.NewConfig<Order, OrderResponseDto>()
                .Map(dest => dest.TableName, src => src.TableSession.Table.Name);

            config.NewConfig<OrderRequestDto, Order>()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.CreatedAt)
                .Ignore(dest => dest.Status)
                .Ignore(dest => dest.RejectionReason)
                .Ignore(dest => dest.TableSession);

            config.NewConfig<Table, TableResponseDto>()
                .Map(dest => dest.IsOpen, src => src.Sessions.Any(s => !s.ClosedAt.HasValue))
                .Map(dest => dest.CurrentSession, src => src.Sessions.FirstOrDefault(s => !s.ClosedAt.HasValue), null);

            config.NewConfig<TableRequestDto, Table>()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.Sessions)
                .Ignore(dest => dest.DeletedAt);

            config.NewConfig<TableSession, TableSessionResponseDto>();

            config.NewConfig<OrderItemRequestDto, OrderItem>()
                .Ignore(dest => dest.Id)
                .Ignore(dest => dest.OrderId)
                .Ignore(dest => dest.UnitPrice)
                .Ignore(dest => dest.Order)
                .Ignore(dest => dest.MenuItem);

            config.NewConfig<OrderItem, OrderItemResponseDto>()
                .Map(dest => dest.MenuItemName, src => src.MenuItem.Name);


        }

        /*private static ICollection<Seat> ResolveSeats(ReservationRequestDto source)
        {
            return source.Seats.Select(s => new Seat
            {
                ScreeningId = (int)source.ScreeningId,
                Position = new SeatPosition(s.Row, s.Column),
                Status = SeatStatus.Reserved
            }).ToList();
        }*/
    }
}