using NSubstitute;
using Xunit;
using OmniReserve.Application.Common.Interfaces;
using OmniReserve.Application.Reservations.Commands.CreateReservation;
using OmniReserve.Domain.Entities;

namespace OmniReserve.UnitTests;

public class CreateReservationCommandHandlerTests
{
    [Fact]
    public async Task Handle_WhenValidCommand_ReturnsNewReservationIdAndSaves()
    {
        // 1. Arrange
        // Crear Mock de la dependencia del Handler (Día 15)
        var reservationRepoMock = Substitute.For<IReservationRepository>();

        // Preparar comando válido
        var command = new CreateReservationCommand(
            Guid.NewGuid(),
            Guid.NewGuid(),
            DateTime.UtcNow.AddDays(1),
            DateTime.UtcNow.AddDays(3));

        // Programar el comportamiento del Stub: Fingir que la habitación SÍ está disponible
        reservationRepoMock
            .IsRoomAvailableAsync(command.RoomId, command.StartDate, command.EndDate)
            .Returns(true);

        // Instanciar el Handler pasando el Mock (si el alumno también inyectó IRoomRepository, pasar su mock con new Room("101", RoomType.Single, 100m))
        var handler = new CreateReservationCommandHandler(reservationRepoMock);

        // 2. Act
        // Llamar a Handle manualmente
        var resultId = await handler.Handle(command, CancellationToken.None);

        // 3. Assert
        // A. Validar que devolvió un ID válido
        Assert.NotEqual(Guid.Empty, resultId);

        // B. Validar comportamiento (Spy): Se debió haber insertado la reserva exactamente 1 vez
        await reservationRepoMock.Received(1).AddAsync(Arg.Any<Reservation>());
    }
}
