using NSubstitute;
using Xunit;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Application.Reservations.Commands.CreateReservation;
using OmniReserve.Domain;
using OmniReserve.Domain.Entities;

namespace OmniReserve.UnitTests;

public class CreateReservationCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenRoomIsNotAvailable_ThrowsException()
    {
        // 1. Arrange
        var reservationRepoMock = Substitute.For<IReservationRepository>();
        var roomRepoMock = Substitute.For<IRoomRepository>();

        var command = new CreateReservationCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3));

        // STUB CRÍTICO: Forzamos el fallo simulando que la habitación ya está ocupada en esas fechas
        reservationRepoMock
            .IsRoomAvailableAsync(command.RoomId, command.StartDate, command.EndDate)
            .Returns(false);

        var handler = new CreateReservationCommandHandler(reservationRepoMock, roomRepoMock);

        // 2. Act & Assert
        // Capturamos el acto de invocar el handler en una función Func<Task>
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Afirmamos que ejecutar la función arroja la excepción esperada (Exception o RoomNotAvailableException)
        await Assert.ThrowsAsync<RoomNotAvailableException>(act);

        // 3. Aserción Negativa (Lo que NO debió pasar)
        // Afirmamos solemnemente que NUNCA se llamó al método de guardado
        await reservationRepoMock.DidNotReceive().AddAsync(Arg.Any<Reservation>());
    }
}
