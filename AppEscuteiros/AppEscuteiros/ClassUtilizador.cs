using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace AppEscuteiros
{

    public class Utilizador : BaseClass
    {
        public string Usuario { get; set; }
        public string Senha { get; set; }
        public string Nivel { get; set; }

        public Utilizador() { }

        public Utilizador(string usuario, string senha, string nivel)
        {
            this.Usuario = usuario;
            this.Senha = senha;
            this.Nivel = nivel;
        }

        public static List<Utilizador> ListarTodos()
        {
            return DataManager.GetUtilizadores();
        }

        public static Utilizador BuscarPorId(int id)
        {
            return DataManager.GetUtilizadores().FirstOrDefault(u => u.Id == id);
        }

        public static Utilizador Autenticar(string usuario, string senha)
        {
            return DataManager.GetUtilizadores().FirstOrDefault(u => u.Usuario == usuario && u.Senha == senha);
        }

        public void Adicionar()
        {
            this.Id = GetNextId(DataManager.GetUtilizadores());
            DataManager.AdicionarUtilizador(this);
        }

        public void Atualizar()
        {
            DataManager.AtualizarUtilizador(this);
        }

        public static void Excluir(int id)
        {
            DataManager.RemoverUtilizador(id);
        }

        public void AlterarSenha(string novaSenha)
        {
            this.Senha = novaSenha;
            Atualizar();
        }
    }

}
