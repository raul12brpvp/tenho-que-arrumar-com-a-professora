using tentativa_2.Models;

namespace tentativa_2.Data.Repositorio.Interfaces
{
    public interface IAlunoRepositorio
    {
        void Adicionar(Aluno aluno);
        void CadastrarAluno(Aluno aluno); // Mantenha se precisa desta assinatura específica
        List<Aluno> BuscarTodos(); // Corrigi o retorno
    }
}