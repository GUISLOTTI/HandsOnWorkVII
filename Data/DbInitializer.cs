using HandsOnWorkVII.Models;

namespace HandsOnWorkVII.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Imoveis.Any()) return;

            var tipos = new[]
            {
            new TipoImovel { Tipo = "Apartamento" },
            new TipoImovel { Tipo = "Casa" },
            new TipoImovel { Tipo = "Sala Comercial" },
            new TipoImovel { Tipo = "Terreno" }
        };
            context.TipoImoveis.AddRange(tipos);
            context.SaveChanges();

            var imoveis = new[]
            {
            new Imovel { Descricao = "Ap 100m² Centro", TipoImovel = tipos[0] },
            new Imovel { Descricao = "Casa 2 andares", TipoImovel = tipos[1] },
            new Imovel { Descricao = "Sala Comercial shopping", TipoImovel = tipos[2] },
            new Imovel { Descricao = "Terreno 200m²", TipoImovel = tipos[3] },
            new Imovel { Descricao = "Casa geminada", TipoImovel = tipos[1] },
            new Imovel { Descricao = "Ap 52m² cordeiros", TipoImovel = tipos[0] },
            new Imovel { Descricao = "Casa com piscina", TipoImovel = tipos[1] },
            new Imovel { Descricao = "Sala Comercial centro", TipoImovel = tipos[2] },
        };
            context.Imoveis.AddRange(imoveis);
            context.SaveChanges();

            var pagamentos = new List<Pagamento>();
            var rnd = new Random();
            for (int i = 0; i < 30; i++)
            {
                pagamentos.Add(new Pagamento
                {
                    DataPagamento = DateTime.Now.AddMonths(-rnd.Next(0, 5)),
                    ValorPagamento = rnd.Next(500, 5000),
                    Imovel = imoveis[rnd.Next(imoveis.Length)]
                });
            }
            context.Pagamentos.AddRange(pagamentos);
            context.SaveChanges();
        }
    }
}
