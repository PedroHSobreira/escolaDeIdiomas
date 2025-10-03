using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace escolaDeIdiomas
{
    internal class ControlIdioma
    {
        private DAOIdioma dao;
        public ControlIdioma()
        {
            this.dao = new DAOIdioma();
        }//fim do construtor

        public ControlIdioma(string titulo)
        {
            this.dao = new DAOIdioma();//Construtor vazio - Abertura de conexão com o BD
            this.dao.Inserir(titulo);
        }//fim do construtor
        public void Imprimir()
        {
            this.dao = new DAOIdioma();
            Console.WriteLine(this.dao.ConsultarTudo());
        }//fim do construtor

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOIdioma();
            Console.WriteLine("Informe o código que deseja consultar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }//fim do imprimir

        //Metodo Atualizar
        public void Atualizar()
        {
            //Criar a instancia do BD
            this.dao = new DAOIdioma();

            Console.WriteLine("Informe o código do campo que deseja atualizar: " +
                              "\n1. Titulo");
            int escolha = Convert.ToInt32(Console.ReadLine());
            //Coletar o código
            Console.WriteLine("Informe o código de onde vai atualizar");
            int codigo = Convert.ToInt32(Console.ReadLine());

            //Pequeno escolha
            switch (escolha)
            {
                case 1:
                    Console.WriteLine("\n\nAtualizar o Título");
                    //Novo nome
                    Console.WriteLine("Informe o novo Título: ");
                    string titulo = Console.ReadLine();
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "titulo", titulo));
                    break;
                default:
                    Console.WriteLine("Impossivel Atualizar");
                    break;
            }//fim do switch
        }//fim do atualizar

        public void Deletar()
        {
            this.dao = new DAOIdioma();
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
    }//fim da classe
}//fim do projeto
