using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace AppEscuteiros
{
    public class Encaregado : BaseClass
    {
        public string Nome { get; set; }
        public string Telefone { get; set; }

        public Encaregado() { }

        public Encaregado(string nome, string telefone)
        {
            this.Nome = nome;
            this.Telefone = telefone;
        }

        public static List<Encaregado> ListarTodos()
        {
            return DataManager.GetEncarregados();
        }

        public static Encaregado BuscarPorId(int id)
        {
            return DataManager.GetEncarregados().FirstOrDefault(e => e.Id == id);
        }

        public void Adicionar()
        {
            this.Id = GetNextId(DataManager.GetEncarregados());
            DataManager.AdicionarEncarregado(this);
        }
    }
}
