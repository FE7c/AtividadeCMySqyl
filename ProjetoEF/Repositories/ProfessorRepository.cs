using Microsoft.EntityFrameworkCore;
using ProjetoEF.Data;
using ProjetoEF.Models;

namespace ProjetoEF.Repositories
{
    public class ProfessorRepository
    {
        private readonly AppDbContext _context = new();

        public void Adicionar(Professor p)
        {
            _context.Professores.Add(p);
            _context.SaveChanges();
        }

        public List<Professor> ListarComCursos() =>
            _context.Professores.Include(p => p.Cursos).ToList();
    }
}