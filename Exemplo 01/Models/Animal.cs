namespace Exemplo_01.Models
{
    public class Animal
    {
        public int id { get; set; }
        public string nome { get; set; } = null!;
        public string Especie { get; set; } = null!;
        public string raca { get; set; } = null!;

        public DateTime dataNascimento { get; set; }
    }
}
