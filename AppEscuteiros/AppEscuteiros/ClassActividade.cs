using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace AppEscuteiros
{

    public class Actividade : BaseClass
    {
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Local { get; set; }
        public string Estado { get; set; }
        public DateTime Data { get; set; }

        public Actividade() { }

        public Actividade(string titulo, string descricao, string local, string estado, DateTime data)
        {
            this.Titulo = titulo;
            this.Descricao = descricao;
            this.Local = local;
            this.Estado = estado;
            this.Data = data;
        }

        public static List<Actividade> ListarTodos()
        {
            return DataManager.GetActividades();
        }

        public static Actividade BuscarPorId(int id)
        {
            return DataManager.GetActividades().FirstOrDefault(a => a.Id == id);
        }

        public void Adicionar()
        {
            this.Id = GetNextId(DataManager.GetActividades());
            DataManager.AdicionarActividade(this);
        }

        public void Atualizar()
        {
            DataManager.AtualizarActividade(this);
        }

        public static void Excluir(int id)
        {
            DataManager.RemoverActividade(id);
        }
    }

}
