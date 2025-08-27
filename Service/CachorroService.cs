using System;
using System.Collections.Generic;


namespace CachorroSQL
{
    public class CachorroService
    {
        private readonly CachorroRepository _caoRepo;
        private readonly ConsultaRepository _consulRepo;

        public CachorroService()
        {
            _caoRepo = new CachorroRepository();
            _consulRepo = new ConsultaRepository();
        }

        public void Executar()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Sistema de Cachorros e Consultas");
                Console.WriteLine("1 - Cadastrar Cachorro");
                Console.WriteLine("2 - Listar Cachorros");
                Console.WriteLine("3 - Atualizar Cachorro");
                Console.WriteLine("4 - Excluir Cachorro");
                Console.WriteLine("5 - Cadastrar Consulta");
                Console.WriteLine("6 - Listar Consultas de um Cachorro");
                Console.WriteLine("7 - Atualizar Consulta");
                Console.WriteLine("8 - Excluir Consulta");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha: ");

                var opcao = Console.ReadLine();
                Console.WriteLine();

                switch (opcao)
                {
                    case "1":
                        CadastrarCachorro();
                        break;
                    case "2":
                        ListarCachorros();
                        break;
                    case "3":
                        AtualizarCachorro();
                        break;
                    case "4":
                        ExcluirCachorro();
                        break;
                    case "5":
                        CadastrarConsulta();
                        break;
                    case "6":
                        ListarConsultas();
                        break;
                    case "7":
                        AtualizarConsulta();
                        break;
                    case "8":
                        ExcluirConsulta();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opção inválida!");
                        break;
                }

                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }

        private void CadastrarCachorro()
        {
            Console.Write("Nome do cachorro: ");
            string nome = Console.ReadLine() ?? "";

            Console.WriteLine("Raças disponíveis: " + string.Join(", ", Enum.GetNames(typeof(Raca))));
            Console.Write("Raça: ");
            if (!Enum.TryParse<Raca>(Console.ReadLine(), true, out var raca))
            {
                Console.WriteLine("⚠ Raça inválida!");
                return;
            }

            var cachorro = new Cachorro
            {
                Nome = nome,
                Raca = raca
            };

            var id = _caoRepo.Inserir(cachorro);
            Console.WriteLine($"Cachorro cadastrado com ID {id}.");
        }

        private void ListarCachorros()
        {
            var cachorros = _caoRepo.Listar();
            if (cachorros.Count == 0)
            {
                Console.WriteLine("Nenhum cachorro cadastrado.");
                return;
            }
            Console.WriteLine(" Cachorros:");
            foreach (var c in cachorros)
                Console.WriteLine(c);
        }

        private void AtualizarCachorro()
        {
            ListarCachorros();
            Console.Write("ID do cachorro para atualizar: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("ID inválido!");
                return;
            }
            var c = _caoRepo.ObterPorId(id);
            if (c == null)
            {
                Console.WriteLine("Cachorro não encontrado.");
                return;
            }

            Console.Write($"Novo nome ({c.Nome}): ");
            var nome = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(nome))
                c.Nome = nome;

            Console.Write($"Nova raça ({c.Raca}): ");
            var racaStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(racaStr) && Enum.TryParse<Raca>(racaStr, true, out var raca))
                c.Raca = raca;

            var ok = _caoRepo.Atualizar(c);
            Console.WriteLine(ok ? "Atualizado." : "Nada alterado.");
        }

        private void ExcluirCachorro()
        {
            ListarCachorros();
            Console.Write("ID do cachorro para excluir: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("ID inválido!");
                return;
            }
            var ok = _caoRepo.Excluir(id);
            Console.WriteLine(ok ? "Cachorro excluído." : "Cachorro não encontrado.");
        }

        private void CadastrarConsulta()
        {
            ListarCachorros();
            Console.Write("ID do cachorro para consulta: ");
            if (!int.TryParse(Console.ReadLine(), out var idCachorro))
            {
                Console.WriteLine("ID inválido");
                return;
            }
            Console.Write("Data da consulta (yyyy-MM-dd): ");
            if (!DateOnly.TryParse(Console.ReadLine(), out var data))
            {
                Console.WriteLine("Data inválida");
                return;
            }

            var consulta = new Consulta
            {
                IdCachorro = idCachorro,
                Data = data
            };
            var id = _consulRepo.Inserir(consulta);
            Console.WriteLine($"Consulta cadastrada com ID {id}.");
        }

        private void ListarConsultas()
        {
            ListarCachorros();
            Console.Write("ID do cachorro para listar consultas: ");
            if (!int.TryParse(Console.ReadLine(), out var idCachorro))
            {
                Console.WriteLine("ID inválido");
                return;
            }
            var consultas = _consulRepo.ListarPorCachorro(idCachorro);
            if (consultas.Count == 0)
            {
                Console.WriteLine("Nenhuma consulta encontrada.");
                return;
            }
            Console.WriteLine("📅 Consultas:");
            foreach (var cons in consultas)
                Console.WriteLine(cons);
        }

        private void AtualizarConsulta()
        {
            ListarConsultas();
            Console.Write("ID da consulta para atualizar: ");
            if (!int.TryParse(Console.ReadLine(), out var idConsulta))
            {
                Console.WriteLine("ID inválido");
                return;
            }
            var cons = _consulRepo.ObterPorId(idConsulta);
            if (cons == null)
            {
                Console.WriteLine("Consulta não encontrada");
                return;
            }

            Console.Write($"Nova data ({cons.Data:yyyy-MM-dd}) (ENTER para manter): ");
            var dataStr = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(dataStr) && DateOnly.TryParse(dataStr, out var novaData))
                cons.Data = novaData;

            var ok = _consulRepo.Atualizar(cons);
            Console.WriteLine(ok ? "Consulta atualizada." : "Nada alterado.");
        }

        private void ExcluirConsulta()
        {
            ListarConsultas();
            Console.Write("ID da consulta para excluir: ");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("ID inválido");
                return;
            }
            var ok = _consulRepo.Excluir(id);
            Console.WriteLine(ok ? "Consulta excluída." : "Consulta não encontrada.");
        }
    }
}
