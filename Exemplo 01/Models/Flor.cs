namespace Exemplo_01.Models
{
    public class Flor
    {
        public int FlorId { get; set; }
        public string? TipoEspecie { get; set; }
        public string? Cor { get; set; }
        public string? Aroma { get; set; }
        public string? Tamanho { get; set; }
        public string? Valor { get; set; }
        public bool Validate()
        {
            if (string.IsNullOrEmpty(TipoEspecie)
              || string.IsNullOrEmpty(Cor)
              || string.IsNullOrEmpty(Aroma)
              || string.IsNullOrEmpty(Tamanho)
              || string.IsNullOrEmpty(Valor)
             ) return false;
            return true;
        }
    }
}
