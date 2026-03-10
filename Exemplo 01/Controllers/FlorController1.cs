using Exemplo_01.Models;
using Microsoft.AspNetCore.Mvc;

namespace Exemplo_01.Controllers
{
    public class FlorController1 : Controller
    {
        public IActionResult Index()
        {
            int id = 1;

            Flor fl = new Flor();
            fl.FlorId = id;
            fl.TipoEspecie = "Rosa";
            fl.Cor = "Vermelha";
            fl.Aroma = "Romântico";
            fl.Tamanho = "Pequena";
            fl.Valor = "R$ 20,00";

            Flor fl1 = new Flor();
            fl1.FlorId = ++id;
            fl1.TipoEspecie = "Orquídea";
            fl1.Cor = "Rosa";
            fl1.Aroma = "Doce";
            fl1.Tamanho = "Grande";
            fl1.Valor = "R$ 60,00";

            Flor fl2 = new Flor();
            fl2.FlorId = ++id;
            fl2.TipoEspecie = "Girassol";
            fl2.Cor = "Amarela";
            fl2.Aroma = "Amadeirado";
            fl2.Tamanho = "Grande";
            fl2.Valor = "R$ 30,00";

            Flor fl3 = new Flor();
            fl3.FlorId = ++id;
            fl3.TipoEspecie = "Lírio";
            fl3.Cor = "Diversos";
            fl3.Aroma = "Intenso";
            fl3.Tamanho = "Pequena";
            fl3.Valor = "R$ 20,00";

            Flor fl4 = new Flor();
            fl4.FlorId = ++id;
            fl4.TipoEspecie = "Margarida";
            fl4.Cor = "Branco";
            fl4.Aroma = "Revigorante";
            fl4.Tamanho = "Pequena";
            fl4.Valor = "R$ 40,00";

            Flor fl5 = new Flor();
            fl5.FlorId = ++id;
            fl5.TipoEspecie = "Tulipa";
            fl5.Cor = "Vermelha";
            fl5.Aroma = "Doce";
            fl5.Tamanho = "Média";
            fl5.Valor = "R$ 25,00";

            Flor fl6 = new Flor();
            fl6.FlorId = ++id;
            fl6.TipoEspecie = "Violeta";
            fl6.Cor = "Roxa";
            fl6.Aroma = "Suave";
            fl6.Tamanho = "Pequena";
            fl6.Valor = "R$ 15,00";

            Flor fl7 = new Flor();
            fl7.FlorId = ++id;
            fl7.TipoEspecie = "Hortênsia";
            fl7.Cor = "Azul";
            fl7.Aroma = "Fresco";
            fl7.Tamanho = "Grande";
            fl7.Valor = "R$ 50,00";

            Flor fl8 = new Flor();
            fl8.FlorId = ++id;
            fl8.TipoEspecie = "Crisântemo";
            fl8.Cor = "Amarela";
            fl8.Aroma = "Terroso";
            fl8.Tamanho = "Média";
            fl8.Valor = "R$ 35,00";

            Flor fl9 = new Flor();
            fl9.FlorId = ++id;
            fl9.TipoEspecie = "Jasmim";
            fl9.Cor = "Branco";
            fl9.Aroma = "Doce";
            fl9.Tamanho = "Pequena";
            fl9.Valor = "R$ 20,00";

            List<Flor> Flor = new List<Flor>();
            Flor.Add(fl);
            Flor.Add(fl1);
            Flor.Add(fl2);
            Flor.Add(fl3);
            Flor.Add(fl4);
            Flor.Add(fl5);
            Flor.Add(fl6);
            Flor.Add(fl7);
            Flor.Add(fl8);
            Flor.Add(fl9);

            return View(Flor);
        }
    }
}