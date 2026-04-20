using Microsoft.EntityFrameworkCore;
using ProjetoEF.Data;
using ProjetoEF.Models;

namespace ProjetoEF.Repositories
{
    public class PedidoRepository
    {
        private readonly AppDbContext _context = new();

        public void Adicionar(Pedido p)
        {
            _context.Pedidos.Add(p);
            _context.SaveChanges();
        }

        public List<Pedido> ListarComItens() =>
            _context.Pedidos.Include(p => p.Itens).ToList();

        public int TotalDeItens(int pedidoId)
        {
            var pedido = _context.Pedidos.Include(p => p.Itens)
                                         .FirstOrDefault(p => p.Id == pedidoId);
            return pedido?.Itens.Sum(i => i.Quantidade) ?? 0;
        }
    }
}