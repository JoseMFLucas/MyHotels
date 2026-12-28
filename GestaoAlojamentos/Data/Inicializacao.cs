using GestaoAlojamentos.Entities;
using Microsoft.AspNetCore.Identity;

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
    }
}
