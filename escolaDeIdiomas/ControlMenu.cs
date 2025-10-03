using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace escolaDeIdiomas
{
    class ControlMenu
    {
        //Declarar a Variável que representará as classes control
        private ControlAluno controleAluno;
        private ControlIdioma controleIdioma;
        private int opcaoPrincipal;
        private int opcaoGeral;


        public ControlMenu()
        {
            controleAluno = new ControlAluno();
            controleIdioma = new ControlIdioma();
        }//fim do construtor

        //Métodos GETs e SETs
        public int ModificarOpcaoPrincipal
        {
            get { return opcaoPrincipal; }
            set { opcaoPrincipal = value; }
        }//fim do método

        public int ModificarOpcaoGeral
        {
            get { return opcaoGeral; }
            set { opcaoGeral = value; }
        }//fim do getSet

        //Mostrar Menu
        public void MostrarMenu()
        {
            Console.Clear();//Limpar o console
            Console.WriteLine("\n\n Menu Principal \n\n" +
                              "Escolha uma das opções abaixo" +
                              "\n0.Sair" +
                              "\n1.Aluno" +
                              "\n2.Idioma");
            ModificarOpcaoPrincipal = Convert.ToInt32(Console.ReadLine());
        }//fim do metodo

        public void ExecutarMenuPrincipal()
        {
            //Mostrar Menu - Chamar o método do menu
            do
            {
                MostrarMenu();
                switch (ModificarOpcaoPrincipal)
                {
                    case 0:
                        Console.WriteLine("Obrigado!");
                        break;
                    case 1:
                        Console.WriteLine("Aluno");
                        ExecutarAluno();
                        break;
                    case 2:
                        Console.WriteLine("Idioma");
                        ExecutarIdioma();
                        break;
                    default:
                        Console.WriteLine("Opção Invalida");
                        break;
                }//fim do escolha
            } while (ModificarOpcaoPrincipal != 0);//fim do while
        }//fim do executar

        public void MenuGeral()
        {
            Console.WriteLine("\n\nEscolha uma das ações do CRUD" +
                              "\n0. Voltar ao menu anterior" +
                              "\n1. Cadastrar" +
                              "\n2. Consultar" +
                              "\n3. Consultar por Codigo" +
                              "\n4. Atualizar" +
                              "\n5. Excluir");
            ModificarOpcaoGeral = Convert.ToInt32(Console.ReadLine());//Coleto a opção do usuario
        }//fim do metodo

        public void ExecutarAluno()
        {
            do
            {
                Console.WriteLine("\n\nMENU ALUNO\n\n");
                MenuGeral();//Escolher a opçãoo correta
                switch (ModificarOpcaoGeral)
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu anterior");
                        break;
                    case 1:
                        Console.WriteLine("\nCadastrar\n");
                        //pegar os dados do banco
                        Console.WriteLine("\nInforme o Nome do Aluno: ");
                        string nome = Console.ReadLine();

                        Console.WriteLine("\nInforme o CPF do Aluno");
                        long cpf = Convert.ToInt64(Console.ReadLine());

                        Console.WriteLine("\nInforme o E-mail do Aluno");
                        string email = Console.ReadLine();

                        Console.WriteLine("\nInforme o Telefone do Aluno");
                        string telefone = Console.ReadLine();

                        Console.WriteLine("\nInforme a Data de Nascimento do Aluno");
                        DateTime dtNascimento = Convert.ToDateTime(Console.ReadLine());
                        // Chamar o aluno
                        this.controleAluno = new ControlAluno(nome, cpf, email, telefone, dtNascimento);
                        break;
                    case 2:
                        Console.WriteLine("\nConsultar");
                        //Chamar os dados do aluno
                        this.controleAluno.Imprimir();
                        break;
                    case 3:
                        Console.WriteLine("\nConsultar Aluno por código");
                        this.controleAluno.ConsultarPorCodigo();
                        break;
                    case 4:
                        Console.WriteLine("\nAtualizar");
                        //Executar a operação
                        this.controleAluno.Atualizar();
                        break;
                    case 5:
                        Console.WriteLine("\nExcluir!");
                        this.controleAluno.Deletar();
                        break;
                    default:
                        Console.WriteLine("Opção Escolhida não é válida! Tente Novamente!");
                        break;
                }//fim do switch
            } while (ModificarOpcaoGeral != 0);//Fim da repetição
        }//fim do metodo ExecutarAluno

        //Idioma
        public void ExecutarIdioma()
        {
            do
            {
                Console.WriteLine("\n\nMenu Idioma");
                MenuGeral();
                switch (ModificarOpcaoGeral)
                {
                  case 0:
                  Console.WriteLine("Voltar ao menu anterior");
                break;
                    case 1:
                    Console.WriteLine("Cadastrar Idioma");
                    //Solicitar os dados
                    Console.WriteLine("Informe o título: ");
                    string descricao = Console.ReadLine();
                    //Criar a estrutura
                    this.controleIdioma = new ControlIdioma(descricao);
                    break;
                case 2:
                    Console.WriteLine("Consultar Título");
                    this.controleIdioma.Imprimir();
                    break;
                case 3:
                    Console.WriteLine("Consultar Título por Codigo");
                    this.controleIdioma.ConsultarPorCodigo();
                    break;
                case 4:
                    Console.WriteLine("Atualizar Título");
                    //Executando o método
                    this.controleIdioma.Atualizar();
                    break;
                case 5:
                    Console.WriteLine("Deletar Título");
                    //Executando o método
                    this.controleIdioma.Deletar();
                    break;
                default:
                    Console.WriteLine("Código informado não é válido!");
                    break;
                }//fim do switch
            } while (ModificarOpcaoGeral != 0);
        }//fim do método




    }
}

