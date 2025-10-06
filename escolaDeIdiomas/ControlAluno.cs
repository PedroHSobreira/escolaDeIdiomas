
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


    namespace escolaDeIdiomas
    {
        class ControlAluno
        {
            //Variáveis que se conectam
            private DAOAluno dao;
        public ControlAluno()
        {
            this.dao = new DAOAluno();//Construtor vazio - Abertura de conexão com o BD
        }//fim do construtor

        public ControlAluno(string nome, long cpf, string email, string telefone, DateTime dtNascimento)
            {
                this.dao = new DAOAluno();//Construtor vazio - Abertura de conexão com o BD
                this.dao.Inserir(nome, cpf, email, telefone, dtNascimento);
            }//fim do construtor
            public void Imprimir()
            {
                this.dao = new DAOAluno();
                Console.WriteLine(this.dao.ConsultarTudo());
            }//fim do construtor

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOAluno();
            Console.WriteLine("Informe o código que deseja consultar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }//fim do imprimir

        //Metodo Atualizar
        public void Atualizar()
        {
            //Criar a instancia do BD
            this.dao = new DAOAluno();

            Console.WriteLine("Informe o código do campo que deseja atualizar: " +
                              "\n1. Nome " +
                              "\n2. E-Mail " +
                              "\n3. Telefone ");
            int escolha = Convert.ToInt32(Console.ReadLine());
            //Coletar o código

            //Pequeno escolha
            switch (escolha)
            {
                case 1:
                    Console.WriteLine("\n\nAtualizar o Nome");
                    Console.WriteLine("Informe o código de onde deseja atualizar");
                    int codigo = Convert.ToInt32(Console.ReadLine());
                    //Novo nome
                    Console.WriteLine("Informe o novo Nome: ");
                    string nome = Console.ReadLine();
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "nome", nome));
                    break;
                case 2:
                    Console.WriteLine("\n\nAtualizar o e-mail");
                    Console.WriteLine("Informe o código de onde deseja atualizar");
                    codigo = Convert.ToInt32(Console.ReadLine());
                    //Novo email
                    Console.WriteLine("Informe o novo e-mail");
                    string email = Console.ReadLine();
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "email", email));
                    break;
                case 3:
                    Console.WriteLine("\n\nAtualizar o Telefone");
                    Console.WriteLine("Informe o código de onde deseja atualizar");
                    codigo = Convert.ToInt32(Console.ReadLine());
                    //novo telefone
                    Console.WriteLine("Informe o novo Telefone");
                    string telefone = Console.ReadLine();
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "telefone", telefone));
                    break;

                default:
                    Console.WriteLine("Impossivel Atualizar");
                    break;
            }//fim do metodo
        }//fim do atualizar

        public void Deletar()
        {
            this.dao = new DAOAluno();
            Console.WriteLine("Informe o que deseja deletar: " +
                             "\n1.Codigo ");
            int escolha = Convert.ToInt32(Console.ReadLine());
            switch (escolha)
            {
                case 1:
                    Console.WriteLine("\n\nDeletar por código");
                    Console.WriteLine("Informe o código que deseja deletar: ");
                    int codigo = Convert.ToInt32(Console.ReadLine());
                    //Deletar   
                    Console.WriteLine(this.dao.Deletar(codigo));
                    break;
                default:
                    Console.WriteLine("Impossível Deletar");
                    break;
            }//fim do switch
        }//fim do deletar
    }//fim do classe
}//fim do projeto 
