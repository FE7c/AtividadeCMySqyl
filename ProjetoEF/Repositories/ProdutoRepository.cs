using ProjetoEF.Data;
using ProjetoEF.Models;

namespace ProjetoEF.Repositories
{
    public class ProdutoRepository
    {
        private readonly AppDbContext _context = new();

        public void Adicionar(Produto p)
        {
            _context.Produtos.Add(p);
            _context.SaveChanges();
        }

        public List<Produto> Listar() => _context.Produtos.ToList();

        public List<Produto> ListarAcimaDe(double valorMinimo) =>
            _context.Produtos.Where(p => p.Preco > valorMinimo).ToList();

        public void Atualizar(Produto produto)
        {
            var existente = _context.Produtos.Find(produto.Id);
            if (existente != null)
            {
                existente.Nome = produto.Nome;
                existente.Preco = produto.Preco;
                _context.SaveChanges();
            }
        }

        public void Remover(int id)
        {
            var produto = _context.Produtos.Find(id);
            if (produto != null)
            {
                _context.Produtos.Remove(produto);
                _context.SaveChanges();
            }
        }
    }
}