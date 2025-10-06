using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace escolaDeIdiomas
{
    class ControlAvaliacao
    {
        //Variáveis que se conectam
        private DAOAvaliacao dao;
        public ControlAvaliacao()
        {
            this.dao = new DAOAvaliacao();//Construtor vazio - Abertura de conexão com o BD
        }//fim do construtor

        public ControlAvaliacao(double nota, DateTime data, string observacao)
        {
            this.dao = new DAOAvaliacao();//Construtor vazio - Abertura de conexão com o BD
            this.dao.Inserir(nota, data, observacao);
        }//fim do construtor
        public void Imprimir()
        {
            this.dao = new DAOAvaliacao();
            Console.WriteLine(this.dao.ConsultarTudo());
        }//fim do construtor

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOAvaliacao();
            Console.WriteLine("Informe o código que deseja consultar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }//fim do imprimir

        //Metodo atualizar
        public void Atualizar()
        {
            //Criar a instancia do BD
            this.dao = new DAOAvaliacao();

            Console.WriteLine("Informe o código do campo que deseja atualizar: " +
                              "\n1. Nota " +
                              "\n2. Data " +
                              "\n3. Observação ");
            int escolha = Convert.ToInt32(Console.ReadLine());
            //Pequeno escolha
            switch (escolha)
            {
                case 1:
                    Console.WriteLine("\n\nAtualizar a Nota");
                    Console.WriteLine("Informe o código de onde deseja atualizar");
                    int codigo = Convert.ToInt32(Console.ReadLine());
                    //Novo nome
                    Console.WriteLine("Informe a nova Nota ");
                    double nota = Convert.ToDouble(Console.ReadLine());
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "nota", nota));
                    break;
                case 2:
                    Console.WriteLine("\n\nAtualizar a Data");
                    Console.WriteLine("Informe o código de onde deseja atualizar");
                    codigo = Convert.ToInt32(Console.ReadLine());
                    //Novo email
                    Console.WriteLine("Informe a nova Data");
                    DateTime data = Convert.ToDateTime(Console.ReadLine());
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "data", data));
                    break;
                case 3:
                    Console.WriteLine("\n\nAtualizar a Observação");
                    Console.WriteLine("Informe o código de onde deseja atualizar");
                    codigo = Convert.ToInt32(Console.ReadLine());
                    //novo telefone
                    Console.WriteLine("Informe a nova Observação");
                    string observacao = Console.ReadLine();
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "observacao", observacao));
                    break;

                default:
                    Console.WriteLine("Impossivel Atualizar");
                    break;
            }//fim do metodo
        }//fim do atualizar

        public void Deletar()
        {
            this.dao = new DAOAvaliacao();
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
    }//fim do classe
}//fim do projeto
