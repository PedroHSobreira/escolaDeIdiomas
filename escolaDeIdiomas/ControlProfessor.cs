using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace escolaDeIdiomas
{
    class ControlProfessor
    {
        //Variáveis que se conectam
        private DAOProfessor dao;
        public ControlProfessor()
        {
            this.dao = new DAOProfessor();//Construtor vazio - Abertura de conexão com o BD
        }//fim do construtor

        public ControlProfessor(string nome, string telefone, string formacao, string idiomas)
        {
            this.dao = new DAOProfessor();//Construtor vazio - Abertura de conexao com o BD
            this.dao.Inserir(nome, telefone, formacao, idiomas);
        }//fim do construtor

        public void Imprimir()
        {
            this.dao = new DAOProfessor();
            Console.WriteLine(this.dao.ConsultarTudo());
        }//fim do construtor

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOProfessor();
            Console.WriteLine("Informe o código que deseja consultar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }//fim do imprimir

        public void Atualizar()
        {
            //Criar a instancia do BD
            this.dao = new DAOProfessor();

            Console.WriteLine("Informe o código do campo que deseja atualizar: " +
                              "\n1. Nome " +
                              "\n2. Telefone " +
                              "\n3. Formação " +
                              "\n4. Idiomas ");
            int escolha = Convert.ToInt32(Console.ReadLine());
            //Pequeno escolha
            switch (escolha)
            {
                case 1:
                    Console.WriteLine("\n\nAtualizar o Nome");
                    Console.WriteLine("Informe o código de onde deseja atualizar");
                    int codigo = Convert.ToInt32(Console.ReadLine());
                    //novo telefone
                    Console.WriteLine("Informe o novo Nome");
                    string nome = Console.ReadLine();
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "nome", nome));
                    break;
                case 2:
                    Console.WriteLine("\n\nAtualizar o Telefone");
                    Console.WriteLine("Informe o código de onde deseja atualizar");
                    codigo = Convert.ToInt32(Console.ReadLine());
                    //novo telefone
                    Console.WriteLine("Informe o novo Telefone");
                    string telefone = Console.ReadLine();
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "telefone", telefone));
                    break;
                case 3:
                    Console.WriteLine("\n\nAtualizar a Formação");
                    Console.WriteLine("Informe o código de onde deseja atualizar");
                    codigo = Convert.ToInt32(Console.ReadLine());
                    //novaformacao
                    Console.WriteLine("Informe a nova Formação");
                    string formacao = Console.ReadLine();
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "formacao", formacao));
                    break;
                case 4:
                    Console.WriteLine("\n\nAtualizar o Idioma");
                    Console.WriteLine("Informe o código de onde deseja atualizar");
                    codigo = Convert.ToInt32(Console.ReadLine());
                    //novo idioma
                    Console.WriteLine("Informe o novo Idioma");
                    string idiomas = Console.ReadLine();
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "idiomas", idiomas));
                    break;
            }//fim do metodo 
        }//fim do atualizar
        public void Deletar()
        {
            this.dao = new DAOProfessor();
            Console.WriteLine("Informe o que deseja deletar: " +
                              "\n1.Código");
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
    }//fim da classe
}//fim do projeto
