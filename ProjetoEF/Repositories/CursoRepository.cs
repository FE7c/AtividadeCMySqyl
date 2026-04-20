using ProjetoEF.Data;
using ProjetoEF.Models;

namespace ProjetoEF.Repositories
{
    public class CursoRepository
    {
        private readonly AppDbContext _context = new();

        public void Adicionar(Curso c)
        {
            _context.Cursos.Add(c);
            _context.SaveChanges();
        }

        public List<Curso> Listar() => _context.Cursos.ToList();

        public List<Curso> FiltrarPorCargaHoraria(int minimo) =>
            _context.Cursos.Where(c => c.CargaHoraria >= minimo).ToList();

        public List<Curso> ListarOrdenadoPorNome() =>
            _context.Cursos.OrderBy(c => c.Nome).ToList();
    }
}