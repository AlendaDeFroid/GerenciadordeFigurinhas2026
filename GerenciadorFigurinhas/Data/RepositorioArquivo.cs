using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GerenciadorFigurinhas.Models;

namespace GerenciadorFigurinhas.Data
{
    public static class RepositorioArquivo
    {
        private static readonly string CaminhoArquivo = "figurinhas.txt";

        public static List<Figurinha> ListarTodas()
        {
            var lista = new List<Figurinha>();
            if (!File.Exists(CaminhoArquivo)) return lista;

            var linhas = File.ReadAllLines(CaminhoArquivo);
            foreach (var linha in linhas)
            {
                if (string.IsNullOrWhiteSpace(linha)) continue;
                var fig = Figurinha.FromString(linha);
                if (fig != null) lista.Add(fig);
            }
            return lista;
        }

        public static void SalvarTodas(List<Figurinha> figurinhas)
        {
            var linhas = figurinhas.Select(f => f.ToString()).ToArray();
            File.WriteAllLines(CaminhoArquivo, linhas);
        }

        public static void AdicionarOuAtualizar(Figurinha figurinha)
        {
            var todas = ListarTodas();
            var index = todas.FindIndex(f => f.Id == figurinha.Id);

            if (index >= 0)
            {
                todas[index] = figurinha;
            }
            else
            {
                todas.Add(figurinha);
            }

            SalvarTodas(todas);
        }

        public static void Excluir(string id)
        {
            var todas = ListarTodas();
            var novaLista = todas.Where(f => f.Id != id).ToList();
            SalvarTodas(novaLista);
        }
    }
}
