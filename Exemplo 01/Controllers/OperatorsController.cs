using Microsoft.AspNetCore.Mvc;

namespace Exemplo_01.Controllers
{
    public class OperatorsController : Controller
    {
        public IActionResult Index()
        {
            //Aritméticos
            int y = -10; // = É operador unário de atribuição
            int x = 2;
            int z = y - x;

            //Precedência
            int xx = 10 - 20 * 10;
            // Neste caso o C# já conhece a regra
            // de precedência dos operadores aritméticos

            //No entanto, se eu desejar manipular a ordem
            // das operações, podemos usar ()
            int yy = (10 - 20) * 10;

            // Operadores de Composição
            int xXx = 10;
            int yXy = 20;
            xXx += yXy; // xXx = xXx + yXy

            // Operadores de Incremento e Decremento

            // Podemos incrementar de forma original que é:
            int luiz = x + 1;
            luiz = x++; // Incrementando
            luiz = x--; // Decrementando

            // No entanto existe outra forma de controlar
            // a precedência do incremento ou decremento
            // se eu desejar que a incrementação ocorra
            // antes de qualquer operação, colocamos os
            // operadores antes da variável
            luiz = ++luiz * 2; // Incrementa antes de multiplicar

            // Operadores de Comparação
            int num1 = 9;
            int num2 = 9;
            string resultado = string.Empty;

            if(num1 == num2) // == é o operador de comparação de igualdade
            {
                resultado = "Os números são iguais.";
            }

            //Também podemos atribuir uma compração diretamente a uma variável

            bool eIgual = num1 == num2; // eIgual recebe o resultado da comparação
           

            return View();
        }
    }
}
