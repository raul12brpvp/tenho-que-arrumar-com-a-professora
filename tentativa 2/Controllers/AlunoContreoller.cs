using Microsoft.AspNetCore.Mvc;
using tentativa_2.Data.Repositorio.Interfaces;
using tentativa_2.Models;

namespace tentativa_2.Controllers
{
    public class AlunoController : Controller // Nome corrigido
    {
        private readonly IAlunoRepositorio _alunoRepositorio;

        public AlunoController(IAlunoRepositorio alunoRepositorio)
        {
            _alunoRepositorio = alunoRepositorio;
        }

        public IActionResult Index()
        {
            var alunos = _alunoRepositorio.BuscarTodos();
            return View(alunos);
        }

        [HttpGet]
        public IActionResult AdicionarAluno()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CadastrarAluno(Aluno aluno)
        {
            if (ModelState.IsValid)
            {
                _alunoRepositorio.CadastrarAluno(aluno);
                return RedirectToAction("Index");
            }
            return View("AdicionarAluno", aluno);
        }

        // Método alternativo usando Adicionar
        [HttpPost]
        public IActionResult Adicionar(Aluno aluno)
        {
            if (ModelState.IsValid)
            {
                _alunoRepositorio.Adicionar(aluno);
                return RedirectToAction("Index");
            }
            return View("AdicionarAluno", aluno);
        }
    }
}