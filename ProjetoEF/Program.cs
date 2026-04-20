using ProjetoEF.Models;
using ProjetoEF.Repositories;

// ========== ATIVIDADE 1 - PRODUTO ==========
Console.WriteLine("=== PRODUTOS ===");
var produtoRepo = new ProdutoRepository();
produtoRepo.Adicionar(new Produto { Nome = "Notebook", Preco = 3500 });
produtoRepo.Adicionar(new Produto { Nome = "Mouse", Preco = 80 });
produtoRepo.Adicionar(new Produto { Nome = "Teclado", Preco = 150 });

foreach (var p in produtoRepo.Listar())
    Console.WriteLine($"{p.Id} - {p.Nome} - R${p.Preco}");

Console.WriteLine("-- Acima de R$100:");
foreach (var p in produtoRepo.ListarAcimaDe(100))
    Console.WriteLine($"{p.Nome} - R${p.Preco}");

// ========== ATIVIDADE 2 - CLIENTE ==========
Console.WriteLine("\n=== CLIENTES ===");
var clienteRepo = new ClienteRepository();
clienteRepo.Adicionar(new Cliente { Nome = "Ana", Email = "ana@email.com" });
clienteRepo.Adicionar(new Cliente { Nome = "Bruno", Email = "bruno@email.com" });

foreach (var c in clienteRepo.Listar())
    Console.WriteLine($"{c.Id} - {c.Nome} - {c.Email}");

var encontrado = clienteRepo.BuscarPorEmail("ana@email.com");
Console.WriteLine($"Busca por email: {encontrado?.Nome}");

// ========== ATIVIDADE 3 - CURSOS ==========
Console.WriteLine("\n=== CURSOS ===");
var cursoRepo = new CursoRepository();
cursoRepo.Adicionar(new Curso { Nome = "Python", CargaHoraria = 40 });
cursoRepo.Adicionar(new Curso { Nome = "C#", CargaHoraria = 60 });
cursoRepo.Adicionar(new Curso { Nome = "Docker", CargaHoraria = 20 });
cursoRepo.Adicionar(new Curso { Nome = "SQL", CargaHoraria = 30 });
cursoRepo.Adicionar(new Curso { Nome = "React", CargaHoraria = 50 });

Console.WriteLine("-- Ordenado por nome:");
foreach (var c in cursoRepo.ListarOrdenadoPorNome())
    Console.WriteLine($"{c.Nome} - {c.CargaHoraria}h");

Console.WriteLine("-- Carga >= 40h:");
foreach (var c in cursoRepo.FiltrarPorCargaHoraria(40))
    Console.WriteLine($"{c.Nome} - {c.CargaHoraria}h");

// ========== ATIVIDADE 4 - ESTOQUE ==========
Console.WriteLine("\n=== ESTOQUE ===");
var estoqueRepo = new ItemEstoqueRepository();
estoqueRepo.Adicionar(new ItemEstoque { Nome = "Cabo HDMI", Quantidade = 10 });
estoqueRepo.Adicionar(new ItemEstoque { Nome = "Pen Drive", Quantidade = 3 });
estoqueRepo.Adicionar(new ItemEstoque { Nome = "HD Externo", Quantidade = 1 });

estoqueRepo.BaixarEstoque(1, 4);
Console.WriteLine("-- Estoque baixo (<=3):");
foreach (var i in estoqueRepo.ListarEstoqueBaixo(3))
    Console.WriteLine($"{i.Nome} - {i.Quantidade} unidades");

// ========== ATIVIDADE 5 - PROFESSOR E CURSOS ==========
Console.WriteLine("\n=== PROFESSOR COM CURSOS ===");
var profRepo = new ProfessorRepository();
profRepo.Adicionar(new Professor
{
    Nome = "Prof. Escobar",
    Cursos = new List<Curso>
    {
        new Curso { Nome = "Entity Framework", CargaHoraria = 30 },
        new Curso { Nome = "ASP.NET", CargaHoraria = 45 }
    }
});

foreach (var prof in profRepo.ListarComCursos())
{
    Console.WriteLine($"Professor: {prof.Nome}");
    foreach (var c in prof.Cursos)
        Console.WriteLine($"  - {c.Nome} ({c.CargaHoraria}h)");
}

// ========== ATIVIDADE 6 - PEDIDO E ITENS ==========
Console.WriteLine("\n=== PEDIDOS ===");
var pedidoRepo = new PedidoRepository();
pedidoRepo.Adicionar(new Pedido
{
    Data = DateTime.Now,
    Itens = new List<ItemPedido>
    {
        new ItemPedido { Produto = "Monitor", Quantidade = 2 },
        new ItemPedido { Produto = "Cadeira", Quantidade = 1 }
    }
});

foreach (var pedido in pedidoRepo.ListarComItens())
{
    Console.WriteLine($"Pedido #{pedido.Id} - {pedido.Data:dd/MM/yyyy}");
    foreach (var item in pedido.Itens)
        Console.WriteLine($"  - {item.Produto} x{item.Quantidade}");
    Console.WriteLine($"  Total de itens: {pedidoRepo.TotalDeItens(pedido.Id)}");
}

Console.WriteLine("\n=== FIM ===");