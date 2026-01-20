using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;

namespace AppEscuteiros
{
    public class Membro : BaseClass
    {
        public string Nome { get; set; }
        public string Endereco { get; set; }
        public int Secao { get; set; }
        public DateTime DataNascido { get; set; }
        public int? EncarregadoId { get; set; } // Referência ao encarregado

        public Membro() { }

        public Membro(string nome, string endereco, DateTime dataNascido, int? encarregadoId = null)
        {
            this.Nome = nome;
            this.Endereco = endereco;
            this.DataNascido = dataNascido;
            this.EncarregadoId = encarregadoId;
            this.Secao = CalcularSecao(dataNascido);
        }

        public int CalcularSecao(DateTime dataNascimento)
        {
            int idade = DateTime.Now.Year - dataNascimento.Year;

            if (DateTime.Now.Month < dataNascimento.Month ||
                (DateTime.Now.Month == dataNascimento.Month && DateTime.Now.Day < dataNascimento.Day))
            {
                idade--;
            }

            if (idade >= 5 && idade <= 10) return 1;
            else if (idade >= 11 && idade <= 14) return 2;
            else if (idade >= 15 && idade <= 17) return 3;
            else if (idade >= 18 && idade <= 24) return 4;
            else if (idade >= 25) return 5;
            else return 0; // Idade insuficiente
        }

        public static bool ValidarIdade(DateTime dataNascimento, out int idade, out string mensagemErro)
        {
            idade = 0;
            mensagemErro = "";

            // Verificar se data é maior que atual
            if (dataNascimento > DateTime.Now)
            {
                mensagemErro = "Data de nascimento não pode ser maior que a data atual!";
                return false;
            }

            // Calcular idade
            idade = DateTime.Now.Year - dataNascimento.Year;
            if (DateTime.Now.Month < dataNascimento.Month ||
                (DateTime.Now.Month == dataNascimento.Month && DateTime.Now.Day < dataNascimento.Day))
            {
                idade--;
            }

            // Verificar se idade é menor que 5 anos
            if (idade < 5)
            {
                mensagemErro = $"Idade insuficiente! O membro tem {idade} anos. Mínimo: 5 anos.";
                return false;
            }

            return true;
        }


        public int ObterIdade()
        {
            int idade = DateTime.Now.Year - DataNascido.Year;
            if (DateTime.Now.Month < DataNascido.Month ||
                (DateTime.Now.Month == DataNascido.Month && DateTime.Now.Day < DataNascido.Day))
            {
                idade--;
            }
            return idade;
        }

        public Encaregado GetEncarregado()
        {
            if (EncarregadoId.HasValue)
            {
                return Encaregado.BuscarPorId(EncarregadoId.Value);
            }
            return null;
        }

        public static List<Membro> ListarTodos()
        {
            return DataManager.GetMembros();
        }

        public static Membro BuscarPorId(int id)
        {
            return DataManager.GetMembros().FirstOrDefault(m => m.Id == id);
        }

        public void Adicionar()
        {
            this.Id = GetNextId(DataManager.GetMembros());
            DataManager.AdicionarMembro(this);
        }

        public void Atualizar()
        {
            DataManager.AtualizarMembro(this);
        }

        public static void Excluir(int id)
        {
            DataManager.RemoverMembro(id);
        }
    }

}
