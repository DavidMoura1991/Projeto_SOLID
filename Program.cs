using Projeto_SOLID.Controller;
using Projeto_SOLID.Dados;
using Projeto_SOLID.Model;
using Projeto_SOLID.View;

namespace ProjetoSOLID
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Repositórios
            IRepository<Hospede> hospedeRepository =
                new ListaHospedes();

            IRepository<Quarto> quartoRepository =
                new ListaQuartos();

            // Views
            IHospedeView hospedeView =
                new HospedeView();

            IQuartoView quartoView =
                new QuartoView();

            ICadastroView<Hospede> cadastroHospede =
                new CadastroHospede();

            ICadastroView<Quarto> cadastroQuarto =
                new CadastroQuarto();

            IMenuView menuHospedes =
                new MenuHospedesView();

            IMenuView menuQuartos =
                new MenuQuartosView();

            IReservaRepository reservaRepository =
                new ListaReservas();

            IReservaView reservaView =
                new ReservaView();

            IMenuView menuReservas =
                new MenuReservasView();

            // Controllers
            HospedeController hospedeController =
                new HospedeController(
                    hospedeRepository,
                    hospedeView,
                    cadastroHospede
                );

            QuartoController quartoController =
                new QuartoController(
                    quartoRepository,
                    quartoView,
                    cadastroQuarto
                );

            ReservaController reservaController =
                new ReservaController(
                    hospedeRepository,
                    quartoRepository,
                    reservaRepository,
                    reservaView
                );

            int opcao;

            do
            {
                if (!Console.IsOutputRedirected)
                    Console.Clear();

                Console.WriteLine("========== HOTEL ==========");
                Console.WriteLine();
                Console.WriteLine("1 - Gerenciar hóspedes");
                Console.WriteLine("2 - Gerenciar quartos");
                Console.WriteLine("3 - Gerenciar reservas");
                Console.WriteLine("0 - Sair");
                Console.WriteLine();
                Console.Write("Escolha uma opção: ");

                if (!int.TryParse(Console.ReadLine(), out opcao))
                    opcao = -1;

                if (!Console.IsOutputRedirected)
                    Console.Clear();
                switch (opcao)
                {
                    case 1:
                        MenuHospedes(
                            hospedeController,
                            reservaController,
                            menuHospedes
                        );
                        break;

                    case 2:
                        MenuQuartos(
                            quartoController,
                            reservaController,
                            menuQuartos
                        );
                        break;

                    case 3:
                        MenuReservas(
                            reservaController,
                            menuReservas
                        );
                        break;

                    case 0:
                        Console.WriteLine("Encerrando o sistema...");
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        Console.ReadLine();
                        break;
                }

            } while (opcao != 0);
        }

        static void MenuHospedes(
            HospedeController controller,
            ReservaController reservaController,
            IMenuView menu)
        {
            int opcao;

            do
            {
                opcao = menu.ExibirMenu();

                if (!Console.IsOutputRedirected)
                    Console.Clear();
                switch (opcao)
                {
                    case 1:
                        controller.Cadastrar();
                        break;

                    case 2:
                        if (!Console.IsOutputRedirected)
                            Console.Clear();
                        controller.Listar();
                        Console.WriteLine("\nPressione ENTER para continuar...");
                        Console.ReadLine();
                        break;

                    case 3:
                        if (!Console.IsOutputRedirected)
                            Console.Clear();
                        Console.Write("Informe o ID do hóspede: ");

                        if (int.TryParse(Console.ReadLine(), out int idBusca))
                            controller.BuscarEExibir(idBusca);
                        else
                            Console.WriteLine("ID inválido.");

                        Console.WriteLine("\nPressione ENTER para continuar...");
                        Console.ReadLine();
                        break;

                    case 4:
                        if (!Console.IsOutputRedirected)
                            Console.Clear();
                        Console.Write("Informe o ID do hóspede: ");

                        if (int.TryParse(Console.ReadLine(), out int idAtualizar))
                            controller.Atualizar(idAtualizar);
                        else
                            Console.WriteLine("ID inválido.");

                        break;

                    case 5:
                        if (!Console.IsOutputRedirected)
                            Console.Clear();
                        Console.Write("Informe o ID do hóspede: ");

                        if (int.TryParse(Console.ReadLine(), out int idExcluir))
                        {
                            if (reservaController.HospedeTemReserva(idExcluir))
                            {
                                Console.WriteLine("Não é possível excluir um hóspede associado a uma reserva.");
                                Console.WriteLine("\nPressione ENTER para continuar...");
                                Console.ReadLine();
                            }
                            else
                            {
                                controller.Remover(idExcluir);
                            }
                        }
                        else
                        {
                            Console.WriteLine("ID inválido.");
                        }

                        break;

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        Console.ReadLine();
                        break;
                }

            } while (opcao != 0);
        }

        static void MenuQuartos(
            QuartoController controller,
            ReservaController reservaController,
            IMenuView menu)
        {
            int opcao;

            do
            {
                opcao = menu.ExibirMenu();

                if (!Console.IsOutputRedirected)
                    Console.Clear();
                switch (opcao)
                {
                    case 1:
                        controller.Cadastrar();
                        break;

                    case 2:
                        if (!Console.IsOutputRedirected)
                            Console.Clear();
                        controller.Listar();
                        Console.WriteLine("\nPressione ENTER para continuar...");
                        Console.ReadLine();
                        break;

                    case 3:
                        if (!Console.IsOutputRedirected)
                            Console.Clear();
                        Console.Write("Informe o ID do quarto: ");

                        if (int.TryParse(Console.ReadLine(), out int idBusca))
                            controller.BuscarEExibir(idBusca);
                        else
                            Console.WriteLine("ID inválido.");

                        Console.WriteLine("\nPressione ENTER para continuar...");
                        Console.ReadLine();
                        break;

                    case 4:
                        if (!Console.IsOutputRedirected)
                            Console.Clear();
                        Console.Write("Informe o ID do quarto: ");

                        if (int.TryParse(Console.ReadLine(), out int idAtualizar))
                            controller.Atualizar(idAtualizar);
                        else
                            Console.WriteLine("ID inválido.");

                        break;

                    case 5:
                        if (!Console.IsOutputRedirected)
                            Console.Clear();
                        Console.Write("Informe o ID do quarto: ");

                        if (int.TryParse(Console.ReadLine(), out int idExcluir))
                        {
                            if (reservaController.QuartoTemReserva(idExcluir))
                            {
                                Console.WriteLine("Não é possível excluir um quarto associado a uma reserva.");
                                Console.WriteLine("\nPressione ENTER para continuar...");
                                Console.ReadLine();
                            }
                            else
                            {
                                controller.Remover(idExcluir);
                            }
                        }
                        else
                        {
                            Console.WriteLine("ID inválido.");
                        }

                        break;

                    case 0:
                        break;

                    default:
                        Console.WriteLine("Opção inválida.");
                        Console.ReadLine();
                        break;
                }

            } while (opcao != 0);
        }

        static void MenuReservas(
            ReservaController controller,
            IMenuView menu)
        {
            int opcao;

            do
            {
                opcao = menu.ExibirMenu();
                if (!Console.IsOutputRedirected)
                    Console.Clear();

                switch (opcao)
                {
                    case 1:
                        controller.Cadastrar();
                        break;

                    case 2:
                        controller.Listar();
                        break;

                    case 3:
                        controller.Buscar();
                        break;

                    case 4:
                        controller.Cancelar();
                        break;

                    case 5:
                        controller.Remover();
                        break;

                    case 0:
                        continue;

                    default:
                        Console.WriteLine("Opção inválida.");
                        break;
                }

                Console.WriteLine("\nPressione ENTER para continuar...");
                Console.ReadLine();
            } while (opcao != 0);
        }
    }
}
