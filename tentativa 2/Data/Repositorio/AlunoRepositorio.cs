using tentativa_2.Data.Repositorio.Interfaces;
using tentativa_2.Models;

namespace tentativa_2.Data.Repositorio
{
    public class AlunoRepositorio : IAlunoRepositorio
    {
        private readonly BancoContexto _bancoContexto;

        public AlunoRepositorio(BancoContexto bancoContexto)
        {
            _bancoContexto = bancoContexto;
        }

        public void CadastrarAluno(Aluno aluno)
        {
            _bancoContexto.Aluno.Add(aluno);
            _bancoContexto.SaveChanges();
        }

        public void Adicionar(Aluno aluno)
        {
            CadastrarAluno(aluno); // Reutiliza o método existente
        }

        public List<Aluno> BuscarTodos()
        {
            return _bancoContexto.Aluno.ToList();
        }
    }
}