using Microsoft.AspNetCore.Mvc;

namespace Exemplo_01.Controllers
{
    public class DicionarioNotasController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        //------------------------------------------------------------------------------------------------------
        [HttpGet]

        public IActionResult Dicionario()
        {
            string retorno = string.Empty;
            // Criando um dicionário para armazenar as notas dos alunos
            Dictionary<string, double> notasAlunos = new Dictionary<string, double>();
            // Adicionando notas ao dicionário
            notasAlunos.Add("João", 8.5);
            notasAlunos.Add("Maria", 4.0);
            notasAlunos.Add("Pedro", 7.5);
            notasAlunos.Add("Ana", 9.5);
            notasAlunos.Add("Lucas", 2.0);
            notasAlunos.Add("Carla", 8.0);
            notasAlunos.Add("Rafael", 7.0);
            notasAlunos.Add("Fernanda", 9.2);
            notasAlunos.Add("Gustavo", 5.8);
            notasAlunos.Add("Isabela", 7.8);

            // Acessando as notas dos alunos
            foreach (var aluno in notasAlunos)
            {
                retorno += $"Aluno: {aluno.Key}, Nota: {aluno.Value}<br/>";
            }
            return View("Dicionario", retorno);
        }

        //------------------------------------------------------------------------------------------------------------

        [HttpGet]
        public IActionResult DicionarioResumo()
        {
            // Criando o dicionário de notas
            Dictionary<string, double> notasAlunos = new Dictionary<string, double>();

            notasAlunos.Add("João", 8.5);
            notasAlunos.Add("Maria", 4.0);
            notasAlunos.Add("Pedro", 7.5);
            notasAlunos.Add("Ana", 9.5);
            notasAlunos.Add("Lucas", 2.0);
            notasAlunos.Add("Carla", 8.0);
            notasAlunos.Add("Rafael", 7.0);
            notasAlunos.Add("Fernanda", 9.2);
            notasAlunos.Add("Gustavo", 5.8);
            notasAlunos.Add("Isabela", 7.8);

            double soma = 0;
            double maior = 0;
            double menor = 10;

            int aprovados = 0;
            int recuperacao = 0;
            int reprovados = 0;

            foreach (var aluno in notasAlunos)
            {
                double nota = aluno.Value;

                soma += nota;

                if (nota > maior)
                    maior = nota;

                if (nota < menor)
                    menor = nota;

                if (nota > 7)
                    aprovados++;

                else if (nota >= 5 && nota <= 6.9)
                    recuperacao++;

                else
                    reprovados++;
            }

            double media = soma / notasAlunos.Count;

            string retorno = "";
            retorno += $"Média da turma: {media}<br/>";
            retorno += $"Maior nota: {maior}<br/>";
            retorno += $"Menor nota: {menor}<br/>";
            retorno += $"Alunos aprovados: {aprovados}<br/>";
            retorno += $"Alunos em recuperação: {recuperacao}<br/>";
            retorno += $"Alunos reprovados: {reprovados}<br/>";

            return View("DicionarioResumo", retorno);
        }
    }
}