using GestaoAlojamentos.Entities;
using GestaoAlojamentos.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestaoAlojamentos.Data
{
    /// <summary>
    /// Cria, no arranque da aplicação, os roles e o utilizador administrador.
    /// Dados de exemplo (alojamentos, categorias, tipos, modos, moradas) são
    /// criados no mesmo sítio, depois — ver o método <see cref="SemearDadosAsync"/>.
    /// Corre no arranque porque o Program.cs o chama com CreateScope().
    /// </summary>
    public static class Inicializacao
    {
        public static async Task CriaRolesEAdministradorAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            // Aplica as migrations que faltarem (o mesmo que Update-Database):
            // quem abrir o projeto pela primeira vez fica logo com a base de dados criada.
            await context.Database.MigrateAsync();

            // ---------- Roles ----------
            // Nota: os roles dos CLIENTES são criados aqui também ("Cliente"),
            // porque a API grava na mesma base de dados e precisa do role para
            // atribuir no registo. "Admin" e "Funcionario" usam-se nesta aplicação.
            string[] roles = { "Admin", "Funcionario", "Cliente" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // ---------- Utilizadores ----------
            var adminEmail = "admin@myhotels.pt";

            if (await userManager.FindByEmailAsync(adminEmail) is null)
            {
                var admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    NomeCompleto = "Administrador MyHotels",
                    EstadoCliente = true,
                    DataRegisto = DateTime.Now
                };

                var resultado = await userManager.CreateAsync(admin, "Admin@2026");

                if (resultado.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                }
                else
                {
                    foreach (var erro in resultado.Errors)
                    {
                        Console.WriteLine($"Erro ao criar o administrador: {erro.Description}");
                    }
                }
            }

            var gestorEmail = "funcionario@myhotels.pt";

            if (await userManager.FindByEmailAsync(gestorEmail) is null)
            {
                var gestor = new ApplicationUser
                {
                    UserName = gestorEmail,
                    Email = gestorEmail,
                    EmailConfirmed = true,
                    NomeCompleto = "Funcionário MyHotels",
                    EstadoCliente = true,
                    DataRegisto = DateTime.Now
                };

                var resultado = await userManager.CreateAsync(gestor, "Gestor@2026");

                if (resultado.Succeeded)
                {
                    await userManager.AddToRoleAsync(gestor, "Funcionario");
                }
            }

            await SemearDadosAsync(context);
            await SemearClientesEReservasAsync(context, userManager,
                serviceProvider.GetRequiredService<IReservasService>());
        }

        /// <summary>
        /// Dados de demonstração. Só corre quando a tabela de categorias está vazia,
        /// para não duplicar dados a cada arranque.
        /// </summary>
        private static async Task SemearDadosAsync(ApplicationDbContext context)
        {
            if (context.Categorias.Any())
            {
                return;
            }

            // ----- Categorias (1.º friso) -----
            var categorias = new List<Categoria>
            {
                new() { Nome = "Hotel",        Descricao = "Hotel com receção 24h, restaurante e serviços completos." },
                new() { Nome = "Aparthotel",   Descricao = "Apartamentos com serviços de hotel e cozinha equipada." },
                new() { Nome = "Pousada",      Descricao = "Alojamento histórico e tradicional, em edifícios recuperados." },
                new() { Nome = "Alojamento Local", Descricao = "Casas e quartos particulares, em ambiente familiar." }
            };
            context.Categorias.AddRange(categorias);

            // ----- Tipos de alojamento (2.º friso) -----
            var tipos = new List<TipoAlojamento>
            {
                new() { Nome = "Quarto Individual",   Capacidade = 1, Estrelas = 2, Descricao = "Quarto para uma pessoa, com casa de banho privativa." },
                new() { Nome = "Quarto Duplo",        Capacidade = 2, Estrelas = 3, Descricao = "Quarto com cama de casal ou duas camas individuais." },
                new() { Nome = "Quarto Familiar",     Capacidade = 4, Estrelas = 3, Descricao = "Quarto amplo com duas camas de casal." },
                new() { Nome = "Suite",               Capacidade = 3, Estrelas = 5, Descricao = "Quarto com sala separada e vista." },
                new() { Nome = "Apartamento T1",      Capacidade = 2, Estrelas = 4, Descricao = "Apartamento com um quarto, cozinha e sala." },
                new() { Nome = "Apartamento T2",      Capacidade = 4, Estrelas = 4, Descricao = "Apartamento com dois quartos, cozinha e sala." }
            };
            context.TiposAlojamento.AddRange(tipos);

            // ----- Modos de disponibilização -----
            var modos = new List<ModoDisponibilizacao>
            {
                new() { Nome = "Alojamento completo",        Desconto = 0,   CancelamentoGratuito = false, Descricao = "Reserva do alojamento tal como está." },
                new() { Nome = "Só quarto",                  Desconto = 0,   CancelamentoGratuito = true,  Descricao = "Sem refeições incluídas." },
                new() { Nome = "Quarto com pequeno-almoço",  Desconto = 5,   CancelamentoGratuito = true,  Descricao = "Pequeno-almoço buffet incluído." },
                new() { Nome = "Meia pensão",                Desconto = 10,  CancelamentoGratuito = false, Descricao = "Pequeno-almoço e jantar incluídos." },
                new() { Nome = "Reserva flexível",           Desconto = 0,   CancelamentoGratuito = true,  Descricao = "Cancelamento gratuito até 48 horas antes." }
            };
            context.ModosDisponibilizacao.AddRange(modos);

            await context.SaveChangesAsync();

            // ----- Moradas e Alojamentos -----
            // Cada alojamento tem a sua própria morada (relação 1-para-1).
            var dados = new (string Nome, string Descricao, decimal Preco, int Stock,
                             int Estrelas, string Imagem, bool Destaque, int Categoria,
                             int Tipo, int Modo, string Rua, string Numero, string Andar,
                             string CP, string Localidade)[]
            {
                ("Hotel Alfa — Quarto Duplo Vista Cidade",
                 "Quarto duplo com varanda sobre a baixa da cidade, ar condicionado e Wi-Fi gratuito.",
                 95.00m, 12, 4, "img/alojamento-01.svg", true, 0, 1, 2, "Avenida da Liberdade", "12", "3.º", "3000-100", "Coimbra"),
                ("Hotel Alfa — Suite Panorâmica",
                 "Suite com sala separada, vista panorâmica sobre o rio e acesso ao spa do hotel.",
                 210.00m, 4, 5, "img/alojamento-02.svg", false, 0, 3, 3, "Avenida da Liberdade", "12", "7.º", "3000-100", "Coimbra"),
                ("Hotel Alfa — Quarto Individual",
                 "Quarto individual com secretária, ideal para viagens de trabalho.",
                 62.00m, 8, 3, "img/alojamento-03.svg", false, 0, 0, 1, "Avenida da Liberdade", "12", "1.º", "3000-100", "Coimbra"),
                ("Aparthotel Vista Rio — T1",
                 "Apartamento T1 totalmente equipado, com cozinha, máquina de lavar e varanda.",
                 118.00m, 6, 4, "img/alojamento-04.svg", false, 1, 4, 0, "Rua do Rio", "45", null, "3000-220", "Coimbra"),
                ("Aparthotel Vista Rio — T2 Familiar",
                 "Apartamento T2 para famílias, com dois quartos, duas casas de banho e garagem.",
                 165.00m, 5, 4, "img/alojamento-05.svg", false, 1, 5, 3, "Rua do Rio", "45", "1.º", "3000-220", "Coimbra"),
                ("Pousada Convento — Quarto Histórico",
                 "Quarto em antigo convento, com tetos abobadados e mobiliário de época.",
                 135.00m, 7, 4, "img/alojamento-06.svg", false, 2, 1, 2, "Largo do Convento", "2", null, "3000-305", "Coimbra"),
                ("Alojamento Boa Vista — Casa da Serra",
                 "Casa rústica em plena serra, com lareira, jardim e trilhos a poucos metros.",
                 88.00m, 3, 3, "img/alojamento-07.svg", false, 3, 5, 0, "Caminho da Serra", "S/N", null, "3200-150", "Lousã"),
                ("Hotel Alfa — Quarto Familiar",
                 "Quarto familiar com duas camas de casal, berço disponível e vista para o jardim.",
                 175.00m, 5, 4, "img/alojamento-08.svg", false, 0, 2, 3, "Avenida da Liberdade", "12", "5.º", "3000-100", "Coimbra"),
                ("Aparthotel Vista Rio — Estúdio",
                 "Estúdio compacto para duas pessoas, com kitchenette e zona de refeições.",
                 79.00m, 10, 3, "img/alojamento-09.svg", false, 1, 4, 1, "Rua do Rio", "45", "0.º", "3000-220", "Coimbra"),
                ("Pousada Convento — Suite Torre",
                 "Suite na antiga torre do convento, com vista de 360 graus sobre a cidade.",
                 245.00m, 2, 5, "img/alojamento-10.svg", true, 2, 3, 4, "Largo do Convento", "2", "Torre", "3000-305", "Coimbra"),
                ("Hotel Alfa — Quarto Duplo Económico",
                 "Quarto duplo sem vista, com todas as comodidades essenciais.",
                 72.00m, 15, 3, "img/alojamento-11.svg", false, 0, 1, 1, "Avenida da Liberdade", "12", "2.º", "3000-100", "Coimbra"),
                ("Alojamento Boa Vista — Apartamento Ribeira",
                 "Apartamento T2 na zona histórica, a dois passos dos restaurantes e do rio.",
                 142.00m, 4, 4, "img/alojamento-12.svg", false, 3, 5, 2, "Rua da Ribeira", "8", "2.º", "3000-400", "Coimbra")
            };

            foreach (var d in dados)
            {
                var morada = new Morada
                {
                    Rua = d.Rua,
                    Numero = d.Numero,
                    Andar = d.Andar,
                    CodigoPostal = d.CP,
                    Localidade = d.Localidade,
                    Pais = "Portugal"
                };

                var alojamento = new Alojamento
                {
                    Nome = d.Nome,
                    Descricao = d.Descricao,
                    PrecoNoite = d.Preco,
                    Stock = d.Stock,
                    Estrelas = d.Estrelas,
                    ImagemUrl = d.Imagem,
                    Ativo = true,
                    Visivel = true,
                    DisponivelParaReserva = true,
                    EmDestaque = d.Destaque,
                    Categoria = categorias[d.Categoria],
                    TipoAlojamento = tipos[d.Tipo],
                    ModoDisponibilizacao = modos[d.Modo],
                    Morada = morada
                };

                context.Alojamentos.Add(alojamento);
            }

            await context.SaveChangesAsync();
        }

        /// <summary>
        /// Clientes, reservas em todos os estados e recibos, para se poder mostrar
        /// tudo sem inserir dados à mão. Só corre uma vez: enquanto não houver clientes.
        /// </summary>
        private static async Task SemearClientesEReservasAsync(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager, IReservasService reservas)
        {
            if ((await userManager.GetUsersInRoleAsync("Cliente")).Count > 0)
            {
                return;
            }

            // ----- Uma conta por aprovar, para a página Funcionários -----
            await userManager.CreateAsync(new ApplicationUser
            {
                UserName = "novo.funcionario@myhotels.pt",
                Email = "novo.funcionario@myhotels.pt",
                EmailConfirmed = true,
                NomeCompleto = "Tiago Moreira",
                EstadoCliente = true
            }, "Gestor@2026");

            // ----- Dois alojamentos fora da reserva e uma categoria inativa -----
            var hotel = await context.Categorias.FirstAsync(c => c.Nome == "Hotel");
            var duplo = await context.TiposAlojamento.FirstAsync(t => t.Nome == "Quarto Duplo");
            var soQuarto = await context.ModosDisponibilizacao.FirstAsync(m => m.Nome == "Só quarto");

            Alojamento Extra(string nome, string andar, bool ativo) => new()
            {
                Nome = nome,
                Descricao = "Quarto fechado para obras de remodelação.",
                PrecoNoite = 99,
                Stock = 3,
                Estrelas = 4,
                ImagemUrl = "img/alojamento-01.svg",
                Ativo = ativo,
                DisponivelParaReserva = false,
                Categoria = hotel,
                TipoAlojamento = duplo,
                ModoDisponibilizacao = soQuarto,
                Morada = new Morada
                {
                    Rua = "Avenida da Liberdade", Numero = "12", Andar = andar,
                    CodigoPostal = "3000-100", Localidade = "Coimbra", Pais = "Portugal"
                }
            };

            context.Alojamentos.AddRange(
                Extra("Hotel Alfa — Quarto Duplo em Remodelação", "4.º", ativo: true),
                Extra("Hotel Alfa — Quarto Duplo Antigo", "6.º", ativo: false));
            context.Categorias.Add(new Categoria
            {
                Nome = "Hostel", Ativo = false,
                Descricao = "Categoria ainda por abrir: não aparece aos clientes."
            });
            await context.SaveChangesAsync();

            // ----- Clientes: três ativos e dois pendentes -----
            var pessoas = new (string Nome, string Email, string Nif, string Telemovel, string Localidade, bool Ativo)[]
            {
                ("Ana Silva",      "ana.silva@example.pt",      "200000001", "910000001", "Coimbra", true),
                ("Bruno Costa",    "bruno.costa@example.pt",    "200000002", "910000002", "Porto",   true),
                ("Carla Mendes",   "carla.mendes@example.pt",   "200000003", "910000003", "Lisboa",  true),
                ("Diogo Ferreira", "diogo.ferreira@example.pt", "200000004", "910000004", "Aveiro",  false),
                ("Eva Martins",    "eva.martins@example.pt",    "200000005", "910000005", "Braga",   false)
            };

            var clientes = new List<ApplicationUser>();

            foreach (var p in pessoas)
            {
                var cliente = new ApplicationUser
                {
                    UserName = p.Email,
                    Email = p.Email,
                    EmailConfirmed = true,
                    NomeCompleto = p.Nome,
                    NIF = p.Nif,
                    Telemovel = p.Telemovel,
                    Nacionalidade = "PT",
                    DataNascimento = new DateTime(1990, 5, 12),
                    EstadoCliente = p.Ativo,
                    Morada = new Morada
                    {
                        Rua = "Rua das Flores", Numero = "10",
                        CodigoPostal = "3000-200", Localidade = p.Localidade, Pais = "Portugal"
                    }
                };

                var resultado = await userManager.CreateAsync(cliente, "Cliente@2026");

                if (resultado.Succeeded)
                {
                    await userManager.AddToRoleAsync(cliente, "Cliente");
                    clientes.Add(cliente);
                }
            }

            if (clientes.Count < pessoas.Length)
            {
                return;
            }

            // ----- Reservas -----
            // "Dia" é contado a partir de hoje: -20 já passou, 10 é daqui a dez dias.
            var alojamentos = await context.Alojamentos
                .Include(a => a.ModoDisponibilizacao)
                .ToDictionaryAsync(a => a.Nome);

            var linhas = new (int Cliente, int Dia, int Noites, int Hospedes, EstadoReserva Estado,
                              (string Alojamento, int Quantidade)[] Itens)[]
            {
                (0, -40, 3, 2, EstadoReserva.Concluida,  [("Hotel Alfa — Quarto Duplo Vista Cidade", 1)]),
                (1, -25, 2, 4, EstadoReserva.Concluida,  [("Aparthotel Vista Rio — T2 Familiar", 1)]),
                (2,  -6, 4, 3, EstadoReserva.Paga,       [("Pousada Convento — Suite Torre", 1)]),
                (0,  12, 2, 5, EstadoReserva.Paga,       [("Hotel Alfa — Quarto Duplo Vista Cidade", 1), ("Hotel Alfa — Suite Panorâmica", 1)]),
                (1,  15, 5, 2, EstadoReserva.Confirmada, [("Aparthotel Vista Rio — T1", 1)]),
                (2,  20, 3, 6, EstadoReserva.Confirmada, [("Hotel Alfa — Quarto Familiar", 1), ("Hotel Alfa — Quarto Duplo Económico", 1)]),
                (0,  30, 1, 1, EstadoReserva.Pendente,   [("Hotel Alfa — Quarto Individual", 1)]),
                (1,  33, 7, 4, EstadoReserva.Pendente,   [("Alojamento Boa Vista — Casa da Serra", 1)]),
                (2,  45, 2, 4, EstadoReserva.Pendente,   [("Pousada Convento — Quarto Histórico", 2)]),
                (1,  18, 2, 2, EstadoReserva.Rejeitada,  [("Pousada Convento — Suite Torre", 1)]),
                (2,  25, 3, 2, EstadoReserva.Cancelada,  [("Aparthotel Vista Rio — Estúdio", 1)])
            };

            var numero = 0;

            foreach (var l in linhas)
            {
                numero++;
                var feita = DateTime.Now.AddDays(Math.Min(l.Dia - 10, -linhas.Length + numero));

                var reserva = new Reserva
                {
                    Referencia = $"MH-{feita:yyyy}-{numero:D6}",
                    ClienteId = clientes[l.Cliente].Id,
                    DataEntrada = DateTime.Today.AddDays(l.Dia),
                    DataSaida = DateTime.Today.AddDays(l.Dia + l.Noites),
                    NumeroHospedes = l.Hospedes,
                    Estado = l.Estado,
                    DataReserva = feita,
                    Itens = l.Itens.Select(i => new ItemReserva
                    {
                        Alojamento = alojamentos[i.Alojamento],
                        Quantidade = i.Quantidade,
                        PrecoNoite = alojamentos[i.Alojamento].PrecoNoite,
                        Desconto = alojamentos[i.Alojamento].ModoDisponibilizacao?.Desconto ?? 0
                    }).ToList()
                };

                // A mesma conta que se usa nas reservas a sério.
                reservas.CalculaValores(reserva);

                // Só estas ocupam quartos; as outras já devolveram o stock.
                if (l.Estado is EstadoReserva.Pendente or EstadoReserva.Confirmada or EstadoReserva.Paga)
                {
                    foreach (var item in reserva.Itens)
                    {
                        item.Alojamento!.Stock -= item.Quantidade;
                    }
                }

                if (l.Estado is EstadoReserva.Paga or EstadoReserva.Concluida)
                {
                    var cliente = clientes[l.Cliente];

                    reserva.Recibo = new Recibo
                    {
                        NumeroRecibo = $"REC-{feita:yyyy}-{numero:D6}",
                        DataEmissao = feita.AddHours(2),
                        DataPagamento = feita.AddHours(2),
                        NomeCliente = cliente.NomeCompleto,
                        NIF = cliente.NIF,
                        MoradaFaturacao = cliente.Morada?.EnderecoCompleto,
                        Subtotal = reserva.Subtotal,
                        TaxaIVA = reserva.TaxaIVA,
                        ValorIVA = reserva.ValorIVA,
                        Total = reserva.Total,
                        MetodoPagamento = MetodoPagamento.MbWay,
                        ReferenciaPagamento = $"SIM-{numero:D6}",
                        Pago = true,
                        Expedido = l.Estado == EstadoReserva.Concluida
                    };
                }

                context.Reservas.Add(reserva);
            }

            await context.SaveChangesAsync();
        }
    }
}
