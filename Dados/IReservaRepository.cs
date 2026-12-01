using Projeto_SOLID.Model;

namespace Projeto_SOLID.Dados;

internal interface IReservaRepository
{
    void Adicionar(Reserva reserva);
    List<Reserva> ListarTodos();
    Reserva BuscarPorId(int id);
    void Remover(int id);
}
