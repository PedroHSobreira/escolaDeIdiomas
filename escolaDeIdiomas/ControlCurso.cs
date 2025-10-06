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
            }
        }

    }
}
