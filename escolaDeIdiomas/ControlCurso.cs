using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace escolaDeIdiomas
{
    class ControlCurso
    {
        //Variaveis que se conectam
        private DAOCurso dao;
        public ControlCurso()
        {
            this.dao = new DAOCurso();
        }//fim do construtor

        public ControlCurso(string nome, int cargaHoraria,double valor, int codigoIdioma,int codigoAvaliacao)
        {
            this.dao = new DAOCurso();
            this.dao.Inserir(nome,cargaHoraria,valor,codigoIdioma,codigoAvaliacao);
        }//fim do construtor

        public void Imprimir()
        {
            this.dao = new DAOCurso();
            Console.WriteLine(this.dao.ConsultarTudo());
            //fim do construtor
        }

        public void ConsultarPorCodigo()
        {
            this.dao = new DAOCurso();
            Console.WriteLine("Informe o código que deseja consultar: ");
            int codigo = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(this.dao.ConsultarPorCodigo(codigo));
        }//fim do imprimir

        //Metodo atualizar
        public void Atualizar()
        {
            //Criar a instancia do BD
            this.dao = new DAOCurso();

            Console.WriteLine("Informe o código do campo que deseja atualizar: " +
                              "\n1. Nome " +
                              "\n2. Carga Horaria " +
                              "\n3. Valor " +
                              "\n4. Codigo Idioma" +
                              "\n5. Codigo Avaliação ");
            int escolha = Convert.ToInt32(Console.ReadLine());
            //Pequeno escolha  
            switch (escolha)
            {
                case 1:
                    Console.WriteLine("\n\nAtualizar Curso");
                    Console.WriteLine("Informe o código de onde deseja atualizar");
                    int codigo = Convert.ToInt32(Console.ReadLine());
                    //Novo nome
                    Console.WriteLine("Informe o novo Curso ");
                    string nome = Convert.ToString(Console.ReadLine());
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "nome", nome));
                    break;
                    case 2:
                    Console.WriteLine("\n\nAtualizar a Carga Horaria");
                    Console.WriteLine("Informe a nova Carga Horaria");
                    codigo = Convert.ToInt32(Console.ReadLine());
                    //nova Carga Horaria
                    int cargaHoraria = Convert.ToInt32(Console.ReadLine());
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "cargaHoraria", cargaHoraria));
                    break;
                case 3:
                    Console.WriteLine("\n\nAtualizar Valor");
                    Console.WriteLine("Informe a novo Valor");
                    codigo = Convert.ToInt32(Console.ReadLine());
                    //nova Carga Horaria
                    int valor = Convert.ToInt32(Console.ReadLine());
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "valor", valor));
                    break;
                case 4:
                    Console.WriteLine("\n\nAtualizar a Codigo Idioma");
                    Console.WriteLine("Informe a nova Codigo Idioma");
                    codigo = Convert.ToInt32(Console.ReadLine());
                    //nova Carga Horaria
                    int codigoIdioma = Convert.ToInt32(Console.ReadLine());
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "codigoIdioma", codigoIdioma));
                    break;
                case 5:
                    Console.WriteLine("\n\nAtualizar a Codigo Avaliacao");
                    Console.WriteLine("Informe a nova Codigo Avaliacao");
                    codigo = Convert.ToInt32(Console.ReadLine());
                    //nova Carga Horaria
                    int codigoAvaliacao= Convert.ToInt32(Console.ReadLine());
                    //Atualizar
                    Console.WriteLine(this.dao.Atualizar(codigo, "codigoAvaliacao", codigoAvaliacao));
                    break;

                default:
                    Console.WriteLine("Impossivel Atualizar");
                    break;
            }//fim do metodo
        }//fim do atualizar

        public void Deletar()
        {
            this.dao = new DAOCurso();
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
    }
}
