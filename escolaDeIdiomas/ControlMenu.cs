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
        private ControlAvaliacao controleAvaliacao;
        private ControlProfessor controleProfessor;
        private ControlCurso controleCurso;
        private int opcaoPrincipal;
        private int opcaoGeral;


        public ControlMenu()
        {
            controleAluno = new ControlAluno();
            controleIdioma = new ControlIdioma();
            controleAvaliacao = new ControlAvaliacao();
            controleProfessor = new ControlProfessor();
            controleCurso = new ControlCurso();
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
                              "\n2.Idioma" +
                              "\n3.Avaliação" +
                              "\n4.Professor");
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
                    case 3:
                        Console.WriteLine("Avaliação");
                        ExecutarAvaliacao();
                        break;
                    case 4:
                        Console.WriteLine("Professor");
                        ExecutarProfessor();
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
                        string titulo = Console.ReadLine();
                        //Criar a estrutura
                        this.controleIdioma = new ControlIdioma(titulo);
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
                        // Chamar o Idioma
                        break;
                    default:
                        Console.WriteLine("Código informado não é válido!");
                        break;
                }//fim do switch
            } while (ModificarOpcaoGeral != 0);
        }//fim do método

        public void ExecutarAvaliacao()
        {
            do
            {
                Console.WriteLine("\n\nMenu Avaliação");
                MenuGeral();
                switch (ModificarOpcaoGeral)
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu anterior");
                        break;
                    case 1:
                        Console.WriteLine("\nCadastrar");
                        //Pegar os dados da avaliacao
                        Console.WriteLine("Cadastrar Avaliação: ");
                        //Coletando os dados
                        Console.WriteLine("Cadastrar a Nota");
                        double nota = Convert.ToDouble(Console.ReadLine());

                        Console.WriteLine("Informe o Dia: ");
                        DateTime data = Convert.ToDateTime(Console.ReadLine());

                        Console.WriteLine("Adicione uma Observação: ");
                        string observacao = Console.ReadLine();
                        //Chamar a Avaliacao
                        this.controleAvaliacao = new ControlAvaliacao(nota,data,observacao);
                        break;
                    case 2:
                        Console.WriteLine("\nConsultar");
                        this.controleAvaliacao.Imprimir();
                        break;
                    case 3:
                        Console.WriteLine("\nConsultar Avaliação por código");
                        this.controleAvaliacao.ConsultarPorCodigo();
                        break;
                    case 4:
                        Console.WriteLine("\nAtualizar");
                        //Executar a operação
                        this.controleAvaliacao.Atualizar();
                        break;
                    case 5:
                        Console.WriteLine("\nExcluir!");
                        this.controleAvaliacao.Deletar();
                        break;
                    default:
                        Console.WriteLine("Opção Escolhida não é válida! Tente Novamente!");
                        break;
                }//fim do switch
            } while (ModificarOpcaoGeral != 0); //Fim da repeticao
        }//fim do metodo ExecutarAvaliacao

        public void ExecutarProfessor()
        {
            do
            {
                Console.WriteLine("\n\n Menu Professor");
                MenuGeral();
                switch (ModificarOpcaoGeral)
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu anterior");
                        break;
                    case 1:
                        Console.WriteLine("\nCadastrar");
                        //pegar os dados do Professor
                        Console.WriteLine("Cadastrar Professor");
                        //coletando dados
                        Console.WriteLine("Cadastrar Nome do Professor: ");
                        string nome = Console.ReadLine();

                        Console.WriteLine("Cadastrar Telefone: ");
                        string telefone = Console.ReadLine();

                        Console.WriteLine("Cadastrar Formação: ");
                        string formacao = Console.ReadLine();

                        Console.WriteLine("Cadastrar Idiomas: ");
                        string idioma = Console.ReadLine();
                        // Chamar o professor
                        this.controleProfessor = new ControlProfessor(nome, telefone, formacao, idioma);
                        break;
                    case 2:
                        Console.WriteLine("\nConsultar");
                        this.controleProfessor.Imprimir();
                        break;
                    case 3:
                        Console.WriteLine("\nConsultar Avaliação por código");
                        this.controleProfessor.ConsultarPorCodigo();
                        break;
                    case 4:
                        Console.WriteLine("\nAtualizar");
                        //Executar a operação
                        this.controleProfessor.Atualizar();
                        break;
                    case 5:
                        Console.WriteLine("\nExcluir!");
                        this.controleProfessor.Deletar();
                        break;
                    default:
                        Console.WriteLine("Opção Escolhida não é válida! Tente Novamente!");
                        break;
                }//fim do switch
            } while (ModificarOpcaoGeral != 0); //Fim da repeticao
        }//fim do metodo ExecutarAvaliacao

        public void ExecutarCurso()
        {
            do
            {
                Console.WriteLine("\n\n Menu Curso");
                MenuGeral();
                switch (ModificarOpcaoGeral)
                {
                    case 0:
                        Console.WriteLine("Voltar ao menu anterior");
                        break;
                    case 1:
                        Console.WriteLine("\nCadastrar");
                        //pegar os dados do Professor
                        Console.WriteLine("Cadastrar Curso");
                        //coletando dados
                        Console.WriteLine("Cadastrar Nome do Curso: ");
                        string nome = Console.ReadLine();

                        Console.WriteLine("Cadastrar Carga Horaria: ");
                        int cargaHoraria = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Cadastrar Valor: ");
                        int valor = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Cadastrar Codigo Idioma: ");
                        int codigoIdioma = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Cadastrar Codigo Avaliacao: ");
                        int codigoAvaliacao= Convert.ToInt32(Console.ReadLine());
                        // Chamar o professor
                        this.controleCurso= new ControlCurso(nome, cargaHoraria, valor, codigoIdioma, codigoAvaliacao);
                        break;
                    case 2:
                        Console.WriteLine("\nConsultar");
                        this.controleCurso.Imprimir();
                        break;
                    case 3:
                        Console.WriteLine("\nConsultar Avaliação por código");
                        this.controleCurso.ConsultarPorCodigo();
                        break;
                    case 4:
                        Console.WriteLine("\nAtualizar");
                        //Executar a operação
                        this.controleCurso.Atualizar();
                        break;
                    case 5:
                        Console.WriteLine("\nExcluir!");
                        this.controleCurso.Deletar();
                        break;
                    default:
                        Console.WriteLine("Opção Escolhida não é válida! Tente Novamente!");
                        break;
                }//fim do switch
            } while (ModificarOpcaoGeral != 0); //Fim da repeticao
        }//fim do metodo ExecutarProfessor
    }//fim da classe
}//fim do projeto

