using Projeto_SOLID.Model;

namespace Projeto_SOLID.View;

internal interface IReservaView
{
    void MostrarReserva(Reserva reserva, Hospede hospede, IEnumerable<Quarto> quartos);
}
