using ProjetoEF.Data;
using ProjetoEF.Models;

namespace ProjetoEF.Repositories
{
    public class ItemEstoqueRepository
    {
        private readonly AppDbContext _context = new();

        public void Adicionar(ItemEstoque item)
        {
            _context.Estoques.Add(item);
            _context.SaveChanges();
        }

        public List<ItemEstoque> Listar() => _context.Estoques.ToList();

        public List<ItemEstoque> ListarEstoqueBaixo(int limite) =>
            _context.Estoques.Where(i => i.Quantidade <= limite).ToList();

        public void BaixarEstoque(int id, int quantidade)
        {
            var item = _context.Estoques.Find(id);
            if (item == null) throw new Exception("Item não encontrado!");
            if (item.Quantidade - quantidade < 0)
                throw new Exception("Estoque insuficiente! Operação cancelada.");

            item.Quantidade -= quantidade;
            _context.SaveChanges();
        }
    }
}