using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;

namespace AppEscuteiros
{
    public class DataManager
    {
        private static string arquivo = "dados_escuteiros.json";
        private static DadosEscuteiros dados = new DadosEscuteiros();

        public class DadosEscuteiros
        {
            public List<Utilizador> Utilizadores { get; set; } = new List<Utilizador>();
            public List<Membro> Membros { get; set; } = new List<Membro>();
            public List<Actividade> Actividades { get; set; } = new List<Actividade>();
            public List<Encaregado> Encarregados { get; set; } = new List<Encaregado>();
        }

        public static void SalvarDados()
        {
            try
            {
                string json = JsonConvert.SerializeObject(dados, Formatting.Indented);
                File.WriteAllText(arquivo, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao salvar dados: {ex.Message}");
            }
        }

        public static void CarregarDados()
        {
            try
            {
                if (File.Exists(arquivo))
                {
                    string json = File.ReadAllText(arquivo);
                    dados = JsonConvert.DeserializeObject<DadosEscuteiros>(json) ?? new DadosEscuteiros();
                }
                else
                {
                    dados = new DadosEscuteiros();
                    //CriarUsuarioAdminPadrao();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro ao carregar dados: {ex.Message}");
                dados = new DadosEscuteiros();
                //CriarUsuarioAdminPadrao();
            }
        }

        private static void CriarUsuarioAdminPadrao()
        {
            if (!dados.Utilizadores.Any())
            {
                var admin = new Utilizador("admin", "1234", "Administrador");
                admin.Adicionar();
            }
        }

        // Métodos para acessar os dados
        public static List<Utilizador> GetUtilizadores() => dados.Utilizadores;
        public static List<Membro> GetMembros() => dados.Membros;
        public static List<Actividade> GetActividades() => dados.Actividades;
        public static List<Encaregado> GetEncarregados() => dados.Encarregados;

        // Métodos para adicionar
        public static void AdicionarUtilizador(Utilizador utilizador)
        {
            dados.Utilizadores.Add(utilizador);
            SalvarDados();
        }

        public static void AdicionarMembro(Membro membro)
        {
            dados.Membros.Add(membro);
            SalvarDados();
        }

        public static void AdicionarActividade(Actividade actividade)
        {
            dados.Actividades.Add(actividade);
            SalvarDados();
        }

        public static void AdicionarEncarregado(Encaregado encarregado)
        {
            dados.Encarregados.Add(encarregado);
            SalvarDados();
        }

        // Métodos para atualizar
        public static void AtualizarUtilizador(Utilizador utilizador)
        {
            SalvarDados();
        }

        public static void AtualizarMembro(Membro membro)
        {
            SalvarDados();
        }

        public static void AtualizarActividade(Actividade actividade)
        {
            SalvarDados();
        }

        // Métodos para remover
        public static void RemoverMembro(int id)
        {
            var membro = dados.Membros.FirstOrDefault(m => m.Id == id);
            if (membro != null)
            {
                dados.Membros.Remove(membro);
                SalvarDados();
            }
        }

        public static void RemoverActividade(int id)
        {
            var actividade = dados.Actividades.FirstOrDefault(a => a.Id == id);
            if (actividade != null)
            {
                dados.Actividades.Remove(actividade);
                SalvarDados();
            }
        }

        public static void RemoverUtilizador(int id)
        {
            var utilizador = dados.Utilizadores.FirstOrDefault(u => u.Id == id);
            if (utilizador != null)
            {
                dados.Utilizadores.Remove(utilizador);
                SalvarDados();
            }
        }
    }

}
