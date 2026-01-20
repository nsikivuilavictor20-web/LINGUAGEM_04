using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppEscuteiros
{
    public class MenuPrincipal
    {
        private Utilizador utilizadorLogado;

        public MenuPrincipal()
        {
            // Carregar dados do arquivo único
            DataManager.CarregarDados();
        }

        public void Executar()
        {
            Console.Title = "Sistema de Gestão de Escuteiros";

            // Verificar se existe usuário admin
            VerificarUsuarioAdmin();

            if (!FazerLogin())
            {
                Console.WriteLine("\nLogin falhou. Saindo do sistema...");
                Console.ReadKey();
                return;
            }

            bool sair = false;

            while (!sair)
            {
                try
                {
                    Console.Clear();
                    ExibirCabecalho();
                    Console.WriteLine("=== MENU PRINCIPAL ===");
                    Console.WriteLine("1 - Gerir Membros");
                    Console.WriteLine("2 - Gerir Actividades");
                    Console.WriteLine("3 - Listar Encarregados");
                    Console.WriteLine("4 - Gerir Utilizadores");
                    Console.WriteLine("5 - Alterar Minha Senha");
                    Console.WriteLine("6 - Sair");
                    Console.WriteLine("======================");
                    Console.Write("Escolha uma opção: ");

                    string opcao = Console.ReadLine();

                    switch (opcao)
                    {
                        case "1":
                            MenuMembros();
                            break;
                        case "2":
                            MenuActividades();
                            break;
                        case "3":
                            ListarEncarregados();
                            break;
                        case "4":
                            if (utilizadorLogado.Nivel != "Administrador")
                            {
                                Console.WriteLine("\nApenas administradores podem gerir utilizadores!");
                                Console.WriteLine("Pressione qualquer tecla para continuar...");
                                Console.ReadKey();
                            }
                            else
                            {
                                MenuUtilizadores();
                            }
                            break;
                        case "5":
                            AlterarMinhaSenha();
                            break;
                        case "6":
                            sair = true;
                            Console.WriteLine("\nSaindo do sistema...");
                            break;
                        default:
                            Console.WriteLine("\nOpção inválida!");
                            Console.WriteLine("Pressione qualquer tecla para continuar...");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nErro: {ex.Message}");
                    Console.WriteLine("Pressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        private void VerificarUsuarioAdmin()
        {
            var utilizadores = Utilizador.ListarTodos();
            if (!utilizadores.Any(u => u.Nivel == "Administrador"))
            {
                Console.WriteLine("Criando usuário administrador padrão...");
                var admin = new Utilizador("admin", "1234", "Administrador");
                admin.Adicionar();
                Console.WriteLine("Usuário admin criado com sucesso!");
                Console.WriteLine("Usuário: admin | Senha: 1234");
                Console.WriteLine("\nPressione qualquer tecla para continuar...");
                Console.ReadKey();
            }
        }

        private bool FazerLogin()
        {
            int tentativas = 0;
            const int maxTentativas = 3;

            while (tentativas < maxTentativas)
            {
                try
                {
                    Console.Clear();
                    ExibirCabecalho();
                    Console.WriteLine("=== LOGIN DO SISTEMA ===");
                    Console.Write("Usuário: ");
                    string usuario = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(usuario))
                    {
                        Console.WriteLine("\nUsuário é obrigatório!");
                        Console.WriteLine("Pressione qualquer tecla para continuar...");
                        Console.ReadKey();
                        tentativas++;
                        continue;
                    }

                    Console.Write("Senha: ");
                    string senha = LerSenhaSegura();

                    utilizadorLogado = Utilizador.Autenticar(usuario, senha);

                    if (utilizadorLogado != null)
                    {
                        Console.WriteLine($"\nBem-vindo, {utilizadorLogado.Usuario}!");
                        Console.WriteLine("Login realizado com sucesso!");
                        Console.WriteLine("Pressione qualquer tecla para continuar...");
                        Console.ReadKey();
                        return true;
                    }
                    else
                    {
                        tentativas++;
                        int tentativasRestantes = maxTentativas - tentativas;
                        Console.WriteLine($"\nUsuário ou senha inválidos! Tentativas restantes: {tentativasRestantes}");
                        Console.WriteLine("Pressione qualquer tecla para continuar...");
                        Console.ReadKey();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nErro durante login: {ex.Message}");
                    Console.WriteLine("Pressione qualquer tecla para continuar...");
                    Console.ReadKey();
                    tentativas++;
                }
            }

            return false;
        }

        private string LerSenhaSegura()
        {
            string senha = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);

                if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
                {
                    senha += key.KeyChar;
                    Console.Write("*");
                }
                else if (key.Key == ConsoleKey.Backspace && senha.Length > 0)
                {
                    senha = senha.Substring(0, senha.Length - 1);
                    Console.Write("\b \b");
                }
            } while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return senha;
        }

        private void ExibirCabecalho()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("   SISTEMA DE GESTÃO DE ESCUTEIROS");
            Console.WriteLine("=========================================");
            if (utilizadorLogado != null)
            {
                Console.WriteLine($"Usuário Logado: {utilizadorLogado.Usuario} | Nível: {utilizadorLogado.Nivel}");
            }
            Console.WriteLine("=========================================");
        }

        private void MenuMembros()
        {
            bool voltar = false;

            while (!voltar)
            {
                try
                {
                    Console.Clear();
                    ExibirCabecalho();
                    Console.WriteLine("=== GERIR MEMBROS ===");
                    Console.WriteLine("1 - Listar Membros");
                    Console.WriteLine("2 - Adicionar Membro");
                    Console.WriteLine("3 - Atualizar Membro");
                    Console.WriteLine("4 - Excluir Membro");
                    Console.WriteLine("5 - Voltar ao Menu Principal");
                    Console.WriteLine("=====================");
                    Console.Write("Escolha uma opção: ");

                    string opcao = Console.ReadLine();

                    switch (opcao)
                    {
                        case "1":
                            ListarMembros();
                            break;
                        case "2":
                            AdicionarMembro();
                            break;
                        case "3":
                            AtualizarMembro();
                            break;
                        case "4":
                            ExcluirMembro();
                            break;
                        case "5":
                            voltar = true;
                            break;
                        default:
                            Console.WriteLine("\nOpção inválida!");
                            Console.WriteLine("Pressione qualquer tecla para continuar...");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nErro: {ex.Message}");
                    Console.WriteLine("Pressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        private void ListarMembros()
        {
            Console.Clear();
            ExibirCabecalho();
            Console.WriteLine("=== LISTA DE MEMBROS ===");

            var membros = Membro.ListarTodos();

            if (membros.Count == 0)
            {
                Console.WriteLine("\nNenhum membro cadastrado.");
            }
            else
            {
                Console.WriteLine("\n" + new string('-', 120));
                Console.WriteLine("| {0,-5} | {1,-25} | {2,-10} | {3,-15} | {4,-10} | {5,-25} | {6,-15} |",
                    "ID", "Nome", "Idade", "Nascimento", "Seção", "Endereço", "Encarregado");
                Console.WriteLine(new string('-', 120));

                foreach (var membro in membros)
                {
                    int idade = membro.ObterIdade();
                    string encarregadoNome = "Não tem";
                    var encarregado = membro.GetEncarregado();
                    string secao;
                    if (encarregado != null)
                    {
                        encarregadoNome = encarregado.Nome;
                    }
                    if(membro.Secao == 5)
                    {
                        secao = "Dirigente";
                    }
                    else
                    {
                        secao = ""+membro.Secao;
                    }

                    Console.WriteLine("| {0,-5} | {1,-25} | {2,-10} | {3,-15} | {4,-10} | {5,-25} | {6,-15} |",
                        membro.Id,
                        TruncarString(membro.Nome, 25),
                        $"{idade} anos",
                        membro.DataNascido.ToString("dd/MM/yyyy"),
                        $"Seção {secao}",
                        TruncarString(membro.Endereco, 25),
                        TruncarString(encarregadoNome, 15));
                }
                Console.WriteLine(new string('-', 120));
            }

            Console.WriteLine($"\nTotal de membros: {membros.Count}");
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private string TruncarString(string texto, int maxLength)
        {
            if (string.IsNullOrEmpty(texto)) return texto;
            return texto.Length <= maxLength ? texto : texto.Substring(0, maxLength - 3) + "...";
        }

        private void AdicionarMembro()
        {
            try
            {
                Console.Clear();
                ExibirCabecalho();
                Console.WriteLine("=== ADICIONAR MEMBRO ===");

                Console.Write("\nNome: ");
                string nome = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nome))
                {
                    throw new Exception("Nome é obrigatório!");
                }

                Console.Write("Endereço: ");
                string endereco = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(endereco))
                {
                    throw new Exception("Endereço é obrigatório!");
                }

                // Validação da data de nascimento
                DateTime dataNascimento;
                bool dataValida = false;

                do
                {
                    Console.Write("Data de Nascimento (dd/mm/aaaa): ");
                    string dataInput = Console.ReadLine();

                    if (!DateTime.TryParse(dataInput, out dataNascimento))
                    {
                        Console.WriteLine("Data inválida! Use o formato dd/mm/aaaa.");
                        continue;
                    }

                    // Validação 1: Data não pode ser maior que a data atual
                    if (dataNascimento > DateTime.Now)
                    {
                        Console.WriteLine("Data de nascimento não pode ser maior que a data atual!");
                        continue;
                    }

                    // Calcular idade
                    int idade = DateTime.Now.Year - dataNascimento.Year;
                    if (DateTime.Now.Month < dataNascimento.Month ||
                        (DateTime.Now.Month == dataNascimento.Month && DateTime.Now.Day < dataNascimento.Day))
                    {
                        idade--;
                    }

                    // Validação 2: Idade deve ser >= 5 anos
                    if (idade < 5)
                    {
                        Console.WriteLine($"Idade insuficiente! O membro tem {idade} anos. Mínimo: 5 anos.");
                        continue;
                    }

                    dataValida = true;

                } while (!dataValida);

                int? encarregadoId = null;
                var membroTemp = new Membro(nome, endereco, dataNascimento);
                int idadeFinal = membroTemp.ObterIdade();

                // Se idade for menor que 25 anos, pedir dados do encarregado
                if (idadeFinal < 25)
                {
                    Console.WriteLine($"\nMembro tem {idadeFinal} anos. É necessário cadastrar um encarregado.");

                    Console.Write("\nNome do Encarregado: ");
                    string nomeEncarregado = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(nomeEncarregado))
                    {
                        throw new Exception("Nome do encarregado é obrigatório para menores de 25 anos!");
                    }

                    Console.Write("Telefone do Encarregado: ");
                    string telefoneEncarregado = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(telefoneEncarregado))
                    {
                        throw new Exception("Telefone do encarregado é obrigatório!");
                    }

                    var encarregado = new Encaregado(nomeEncarregado, telefoneEncarregado);
                    encarregado.Adicionar();
                    encarregadoId = encarregado.Id;

                    Console.WriteLine($"Encarregado cadastrado com ID: {encarregado.Id}");
                }

                var membro = new Membro(nome, endereco, dataNascimento, encarregadoId);
                membro.Adicionar();
                string secao;
                if (membro.Secao == 5)
                {
                    secao = "Dirigente";
                }
                else
                {
                    secao = "" + membro.Secao;
                }

                Console.WriteLine($"\nMembro adicionado com sucesso!");
                Console.WriteLine($"ID: {membro.Id}");
                Console.WriteLine($"Nome: {membro.Nome}");
                Console.WriteLine($"Idade: {idadeFinal} anos");
                Console.WriteLine($"Seção atribuída: {secao}");

                if (encarregadoId.HasValue)
                {
                    Console.WriteLine($"Encarregado ID: {encarregadoId.Value}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Erro ao adicionar membro: {ex.Message}");
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private void AtualizarMembro()
        {
            try
            {
                Console.Clear();
                ExibirCabecalho();
                Console.WriteLine("=== ATUALIZAR MEMBRO ===");

                Console.Write("\nID do membro a atualizar: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    throw new Exception("ID inválido!");
                }

                var membro = Membro.BuscarPorId(id);

                if (membro == null)
                {
                    throw new Exception($"Membro com ID {id} não encontrado!");
                }

                Console.WriteLine($"\nAtualizando membro: {membro.Nome}");
                Console.WriteLine("\nDeixe em branco para manter o valor atual.");

                Console.Write($"\nNovo Nome ({membro.Nome}): ");
                string nome = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(nome))
                    membro.Nome =nome;

                Console.Write($"Novo Endereço ({membro.Endereco}): ");
                string endereco = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(endereco))
                    membro.Endereco=endereco;

                // Validação da data de nascimento na atualização
                Console.Write($"Nova Data de Nascimento ({membro.DataNascido:dd/MM/yyyy}): ");
                string dataStr = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(dataStr))
                {
                    if (DateTime.TryParse(dataStr, out DateTime dataNascimento))
                    {
                        // Validação 1: Data não pode ser maior que a data atual
                        if (dataNascimento > DateTime.Now)
                        {
                            Console.WriteLine("Data de nascimento não pode ser maior que a data atual!");
                            Console.WriteLine("Mantendo data atual.");
                        }
                        else
                        {
                            // Calcular idade
                            int idade = DateTime.Now.Year - dataNascimento.Year;
                            if (DateTime.Now.Month < dataNascimento.Month ||
                                (DateTime.Now.Month == dataNascimento.Month && DateTime.Now.Day < dataNascimento.Day))
                            {
                                idade--;
                            }

                            // Validação 2: Idade deve ser >= 5 anos
                            if (idade < 5)
                            {
                                Console.WriteLine($"Idade insuficiente! O membro teria {idade} anos. Mínimo: 5 anos.");
                                Console.WriteLine("Mantendo data atual.");
                            }
                            else
                            {
                                membro.DataNascido=dataNascimento;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Data inválida. Mantendo data atual.");
                    }
                }

                // Recalcular seção
                membro.Secao=new Membro().CalcularSecao(membro.DataNascido);

                membro.Atualizar();
                string secao;
                if (membro.Secao == 5)
                {
                    secao = "Dirigente";
                }
                else
                {
                    secao = "" + membro.Secao;
                }

                Console.WriteLine($"\nMembro atualizado com sucesso!");
                Console.WriteLine($"Nova seção: {secao}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro ao atualizar membro: {ex.Message}");
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private void ExcluirMembro()
        {
            try
            {
                Console.Clear();
                ExibirCabecalho();
                Console.WriteLine("=== EXCLUIR MEMBRO ===");

                Console.Write("\nID do membro a excluir: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    throw new Exception("ID inválido!");
                }

                var membro = Membro.BuscarPorId(id);

                if (membro == null)
                {
                    throw new Exception($"Membro com ID {id} não encontrado!");
                }
                string secao;
                if (membro.Secao == 5)
                {
                    secao = "Dirigente";
                }
                else
                {
                    secao = "" + membro.Secao;
                }

                Console.WriteLine($"\nDados do membro:");
                Console.WriteLine($"ID: {membro.Id}");
                Console.WriteLine($"Nome: {membro.Nome}");
                Console.WriteLine($"Idade: {membro.ObterIdade()} anos");
                Console.WriteLine($"Seção: {secao}");

                Console.Write($"\nTem certeza que deseja excluir este membro? (S/N): ");
                string confirmacao = Console.ReadLine().ToUpper();

                if (confirmacao == "S")
                {
                    Membro.Excluir(id);
                    Console.WriteLine($"\nMembro excluído com sucesso!");
                }
                else
                {
                    Console.WriteLine("\nOperação cancelada.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro ao excluir membro: {ex.Message}");
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private void MenuActividades()
        {
            bool voltar = false;

            while (!voltar)
            {
                try
                {
                    Console.Clear();
                    ExibirCabecalho();
                    Console.WriteLine("=== GERIR ACTIVIDADES ===");
                    Console.WriteLine("1 - Listar Actividades");
                    Console.WriteLine("2 - Adicionar Actividade");
                    Console.WriteLine("3 - Atualizar Actividade");
                    Console.WriteLine("4 - Atualizar Estado de Actividade");
                    Console.WriteLine("5 - Excluir Actividade");
                    Console.WriteLine("6 - Voltar ao Menu Principal");
                    Console.WriteLine("=========================");
                    Console.Write("Escolha uma opção: ");

                    string opcao = Console.ReadLine();

                    switch (opcao)
                    {
                        case "1":
                            ListarActividades();
                            break;
                        case "2":
                            AdicionarActividade();
                            break;
                        case "3":
                            AtualizarActividade();
                            break;
                        case "4":
                            AtualizarEstadoActividade();
                            break;
                        case "5":
                            ExcluirActividade();
                            break;
                        case "6":
                            voltar = true;
                            break;
                        default:
                            Console.WriteLine("\nOpção inválida!");
                            Console.WriteLine("Pressione qualquer tecla para continuar...");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nErro: {ex.Message}");
                    Console.WriteLine("Pressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        private void ListarActividades()
        {
            Console.Clear();
            ExibirCabecalho();
            Console.WriteLine("=== LISTA DE ACTIVIDADES ===");

            var actividades = Actividade.ListarTodos();

            if (actividades.Count == 0)
            {
                Console.WriteLine("\nNenhuma actividade cadastrada.");
            }
            else
            {
                Console.WriteLine("\n" + new string('-', 100));
                Console.WriteLine("| {0,-5} | {1,-25} | {2,-20} | {3,-15} | {4,-20} |",
                    "ID", "Título", "Local", "Estado", "Data");
                Console.WriteLine(new string('-', 100));

                foreach (var actividade in actividades)
                {
                    Console.WriteLine("| {0,-5} | {1,-25} | {2,-20} | {3,-15} | {4,-20} |",
                        actividade.Id,
                        TruncarString(actividade.Titulo, 25),
                        TruncarString(actividade.Local, 20),
                        actividade.Estado,
                        actividade.Data.ToString("dd/MM/yyyy HH:mm"));
                }
                Console.WriteLine(new string('-', 100));
            }

            Console.WriteLine($"\nTotal de actividades: {actividades.Count}");
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private void AdicionarActividade()
        {
            try
            {
                Console.Clear();
                ExibirCabecalho();
                Console.WriteLine("=== ADICIONAR ACTIVIDADE ===");

                Console.Write("\nTítulo: ");
                string titulo = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(titulo))
                {
                    throw new Exception("Título é obrigatório!");
                }

                Console.Write("Descrição: ");
                string descricao = Console.ReadLine();

                Console.Write("Local: ");
                string local = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(local))
                {
                    throw new Exception("Local é obrigatório!");
                }

                Console.Write("Estado (Planeada/Em curso/Concluída/Cancelada) [Planeada]: ");
                string estado = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(estado))
                    estado = "Planeada";

                // Validação da data da atividade
                DateTime data;
                bool dataValida = false;

                do
                {
                    Console.Write("Data e Hora (dd/mm/aaaa hh:mm): ");
                    string dataInput = Console.ReadLine();

                    if (!DateTime.TryParse(dataInput, out data))
                    {
                        Console.WriteLine("Data inválida! Use o formato dd/mm/aaaa hh:mm.");
                        continue;
                    }

                    // Validação: Data da atividade deve ser maior que data atual
                    if (data <= DateTime.Now)
                    {
                        Console.WriteLine("Data da atividade deve ser maior que a data e hora atual!");
                        Console.WriteLine($"Data atual: {DateTime.Now:dd/MM/yyyy HH:mm}");
                        continue;
                    }

                    dataValida = true;

                } while (!dataValida);

                var actividade = new Actividade(titulo, descricao, local, estado, data);
                actividade.Adicionar();

                Console.WriteLine($"\nActividade adicionada com sucesso!");
                Console.WriteLine($"ID: {actividade.Id}");
                Console.WriteLine($"Título: {actividade.Titulo}");
                Console.WriteLine($"Data: {actividade.Data:dd/MM/yyyy HH:mm}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro ao adicionar actividade: {ex.Message}");
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private void AtualizarActividade()
        {
            try
            {
                Console.Clear();
                ExibirCabecalho();
                Console.WriteLine("=== ATUALIZAR ACTIVIDADE ===");

                Console.Write("\nID da actividade a atualizar: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    throw new Exception("ID inválido!");
                }

                var actividade = Actividade.BuscarPorId(id);

                if (actividade == null)
                {
                    throw new Exception($"Actividade com ID {id} não encontrada!");
                }

                Console.WriteLine($"\nAtualizando actividade: {actividade.Titulo}");
                Console.WriteLine("\nDeixe em branco para manter o valor atual.");

                Console.Write($"\nNovo Título ({actividade.Titulo}): ");
                string titulo = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(titulo))
                    actividade.Titulo=titulo;

                Console.Write($"Nova Descrição ({actividade.Descricao}): ");
                string descricao = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(descricao))
                    actividade.Descricao=descricao;

                Console.Write($"Novo Local ({actividade.Local}): ");
                string local = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(local))
                    actividade.Local=local;

                Console.Write($"Novo Estado ({actividade.Estado}): ");
                string estado = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(estado))
                    actividade.Estado=estado;

                // Validação da data na atualização
                Console.Write($"Nova Data ({actividade.Data:dd/MM/yyyy HH:mm}): ");
                string dataStr = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(dataStr))
                {
                    if (DateTime.TryParse(dataStr, out DateTime data))
                    {
                        // Validação: Data da atividade deve ser maior que data atual
                        if (data <= DateTime.Now)
                        {
                            Console.WriteLine("Data da atividade deve ser maior que a data e hora atual!");
                            Console.WriteLine($"Data atual: {DateTime.Now:dd/MM/yyyy HH:mm}");
                            Console.WriteLine("Mantendo data atual.");
                        }
                        else
                        {
                            actividade.Data=data;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Data inválida. Mantendo data atual.");
                    }
                }

                actividade.Atualizar();

                Console.WriteLine($"\nActividade atualizada com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro ao atualizar actividade: {ex.Message}");
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private void AtualizarEstadoActividade()
        {
            try
            {
                Console.Clear();
                ExibirCabecalho();
                Console.WriteLine("=== ATUALIZAR ESTADO DE ACTIVIDADE ===");

                Console.Write("\nID da actividade a atualizar: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    throw new Exception("ID inválido!");
                }

                var actividade = Actividade.BuscarPorId(id);

                if (actividade == null)
                {
                    throw new Exception($"Actividade com ID {id} não encontrada!");
                }

                Console.Write($"Novo Estado ({actividade.Estado}): ");
                string estado = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(estado))
                    actividade.Estado=estado;

                actividade.Atualizar();

                Console.WriteLine($"\nActividade atualizada com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro ao atualizar actividade: {ex.Message}");
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private void ExcluirActividade()
        {
            try
            {
                Console.Clear();
                ExibirCabecalho();
                Console.WriteLine("=== EXCLUIR ACTIVIDADE ===");

                Console.Write("\nID da actividade a excluir: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    throw new Exception("ID inválido!");
                }

                var actividade = Actividade.BuscarPorId(id);

                if (actividade == null)
                {
                    throw new Exception($"Actividade com ID {id} não encontrada!");
                }

                Console.WriteLine($"\nDados da actividade:");
                Console.WriteLine($"ID: {actividade.Id}");
                Console.WriteLine($"Título: {actividade.Titulo}");
                Console.WriteLine($"Data: {actividade.Data:dd/MM/yyyy HH:mm}");
                Console.WriteLine($"Estado: {actividade.Estado}");

                Console.Write($"\nTem certeza que deseja excluir esta actividade? (S/N): ");
                string confirmacao = Console.ReadLine().ToUpper();

                if (confirmacao == "S")
                {
                    Actividade.Excluir(id);
                    Console.WriteLine($"\nActividade excluída com sucesso!");
                }
                else
                {
                    Console.WriteLine("\nOperação cancelada.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro ao excluir actividade: {ex.Message}");
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private void ListarEncarregados()
        {
            Console.Clear();
            ExibirCabecalho();
            Console.WriteLine("=== LISTA DE ENCARREGADOS ===");

            var encarregados = Encaregado.ListarTodos();

            if (encarregados.Count == 0)
            {
                Console.WriteLine("\nNenhum encarregado cadastrado.");
            }
            else
            {
                Console.WriteLine("\n" + new string('-', 65));
                Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} |",
                    "ID", "Nome", "Telefone");
                Console.WriteLine(new string('-', 65));

                foreach (var encarregado in encarregados)
                {
                    Console.WriteLine("| {0,-5} | {1,-30} | {2,-20} |",
                        encarregado.Id,
                        TruncarString(encarregado.Nome, 30),
                        encarregado.Telefone);
                }
                Console.WriteLine(new string('-', 65));
            }

            Console.WriteLine($"\nTotal de encarregados: {encarregados.Count}");
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private void MenuUtilizadores()
        {
            bool voltar = false;

            while (!voltar)
            {
                try
                {
                    Console.Clear();
                    ExibirCabecalho();
                    Console.WriteLine("=== GERIR UTILIZADORES ===");
                    Console.WriteLine("1 - Listar Utilizadores");
                    Console.WriteLine("2 - Adicionar Utilizador");
                    Console.WriteLine("3 - Excluir Utilizador");
                    Console.WriteLine("4 - Voltar ao Menu Principal");
                    Console.WriteLine("==========================");
                    Console.Write("Escolha uma opção: ");

                    string opcao = Console.ReadLine();

                    switch (opcao)
                    {
                        case "1":
                            ListarUtilizadores();
                            break;
                        case "2":
                            AdicionarUtilizador();
                            break;
                        case "3":
                            ExcluirUtilizador();
                            break;
                        case "4":
                            voltar = true;
                            break;
                        default:
                            Console.WriteLine("\nOpção inválida!");
                            Console.WriteLine("Pressione qualquer tecla para continuar...");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nErro: {ex.Message}");
                    Console.WriteLine("Pressione qualquer tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }

        private void ListarUtilizadores()
        {
            Console.Clear();
            ExibirCabecalho();
            Console.WriteLine("=== LISTA DE UTILIZADORES ===");

            var utilizadores = Utilizador.ListarTodos();

            if (utilizadores.Count == 0)
            {
                Console.WriteLine("\nNenhum utilizador cadastrado.");
            }
            else
            {
                Console.WriteLine("\n" + new string('-', 60));
                Console.WriteLine("| {0,-5} | {1,-20} | {2,-25} |",
                    "ID", "Usuário", "Nível");
                Console.WriteLine(new string('-', 60));

                foreach (var utilizador in utilizadores)
                {
                    string nivelDisplay = utilizador.Nivel;
                    if (utilizador.Id == utilizadorLogado.Id)
                    {
                        nivelDisplay += " (Atual)";
                    }

                    Console.WriteLine("| {0,-5} | {1,-20} | {2,-25} |",
                        utilizador.Id,
                        utilizador.Usuario,
                        nivelDisplay);
                }
                Console.WriteLine(new string('-', 60));
            }

            Console.WriteLine($"\nTotal de utilizadores: {utilizadores.Count}");
            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private void AdicionarUtilizador()
        {
            try
            {
                Console.Clear();
                ExibirCabecalho();
                Console.WriteLine("=== ADICIONAR UTILIZADOR ===");

                Console.Write("\nUsuário: ");
                string usuario = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(usuario))
                {
                    throw new Exception("Usuário é obrigatório!");
                }

                // Verificar se usuário já existe
                var usuarioExistente = Utilizador.ListarTodos().FirstOrDefault(u => u.Usuario == usuario);
                if (usuarioExistente != null)
                {
                    throw new Exception($"Usuário '{usuario}' já existe!");
                }

                Console.WriteLine("\nNível do utilizador:");
                Console.WriteLine("1 - Administrador");
                Console.WriteLine("2 - Operador");
                Console.Write("Escolha (1 ou 2): ");
                string nivelOpcao = Console.ReadLine();

                string nivel;
                switch (nivelOpcao)
                {
                    case "1":
                        nivel = "Administrador";
                        break;
                    case "2":
                        nivel = "Operador";
                        break;
                    default:
                        Console.WriteLine("Opção inválida. Definindo como Operador.");
                        nivel = "Operador";
                        break;
                }

                // Senha padrão será 1234
                string senha = "1234";

                var utilizador = new Utilizador(usuario, senha, nivel);
                utilizador.Adicionar();

                Console.WriteLine($"\nUtilizador adicionado com sucesso!");
                Console.WriteLine($"Usuário: {utilizador.Usuario}");
                Console.WriteLine($"Senha: {utilizador.Senha} (padrão - deve ser alterada)");
                Console.WriteLine($"Nível: {utilizador.Nivel}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro ao adicionar utilizador: {ex.Message}");
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private void ExcluirUtilizador()
        {
            try
            {
                Console.Clear();
                ExibirCabecalho();
                Console.WriteLine("=== EXCLUIR UTILIZADOR ===");

                Console.Write("\nID do utilizador a excluir: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    throw new Exception("ID inválido!");
                }

                var utilizador = Utilizador.BuscarPorId(id);

                if (utilizador == null)
                {
                    throw new Exception($"Utilizador com ID {id} não encontrado!");
                }

                // Não permitir excluir o próprio usuário
                if (utilizador.Id == utilizadorLogado.Id)
                {
                    throw new Exception("Não é possível excluir o seu próprio usuário!");
                }

                Console.WriteLine($"\nDados do utilizador:");
                Console.WriteLine($"ID: {utilizador.Id}");
                Console.WriteLine($"Usuário: {utilizador.Usuario}");
                Console.WriteLine($"Nível: {utilizador.Nivel}");

                Console.Write($"\nTem certeza que deseja excluir este utilizador? (S/N): ");
                string confirmacao = Console.ReadLine().ToUpper();

                if (confirmacao == "S")
                {
                    Utilizador.Excluir(id);
                    Console.WriteLine($"\nUtilizador excluído com sucesso!");
                }
                else
                {
                    Console.WriteLine("\nOperação cancelada.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro ao excluir utilizador: {ex.Message}");
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }

        private void AlterarMinhaSenha()
        {
            try
            {
                Console.Clear();
                ExibirCabecalho();
                Console.WriteLine("=== ALTERAR MINHA SENHA ===");

                Console.Write("\nSenha atual: ");
                string senhaAtual = LerSenhaSegura();

                if (senhaAtual != utilizadorLogado.Senha)
                {
                    throw new Exception("Senha atual incorreta!");
                }

                Console.Write("Nova senha: ");
                string novaSenha = LerSenhaSegura();

                if (string.IsNullOrWhiteSpace(novaSenha))
                {
                    throw new Exception("Nova senha não pode ser vazia!");
                }

                if (novaSenha.Length < 4)
                {
                    throw new Exception("A senha deve ter pelo menos 4 caracteres!");
                }

                Console.Write("Confirme a nova senha: ");
                string confirmarSenha = LerSenhaSegura();

                if (novaSenha != confirmarSenha)
                {
                    throw new Exception("As senhas não coincidem!");
                }

                utilizadorLogado.AlterarSenha(novaSenha);

                Console.WriteLine($"\nSenha alterada com sucesso!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nErro ao alterar senha: {ex.Message}");
            }

            Console.WriteLine("\nPressione qualquer tecla para continuar...");
            Console.ReadKey();
        }
    }

}
