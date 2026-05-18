using System;

namespace GerenciadorFigurinhas.Models
{
    public class Figurinha
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Nome { get; set; } = string.Empty;
        public string Selecao { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public bool IsObtido { get; set; }
        public bool IsDesejado { get; set; }
        public string CaminhoFoto { get; set; } = string.Empty;

        // Converter para a linha delimitada por ;
        public override string ToString()
        {
            return $"{Id};{Nome};{Selecao};{Tipo};{IsObtido};{IsDesejado};{CaminhoFoto}";
        }

        // Parsear a linha delimitada por ; de volta para um Objeto
        public static Figurinha FromString(string linha)
        {
            var partes = linha.Split(';');
            if (partes.Length >= 7)
            {
                return new Figurinha
                {
                    Id = partes[0],
                    Nome = partes[1],
                    Selecao = partes[2],
                    Tipo = partes[3],
                    IsObtido = bool.Parse(partes[4]),
                    IsDesejado = bool.Parse(partes[5]),
                    CaminhoFoto = partes[6]
                };
            }
            return null;
        }
    }
}
