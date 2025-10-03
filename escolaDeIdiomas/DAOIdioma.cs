using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data; //Import do MySQL
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using Org.BouncyCastle.Asn1.Mozilla; //Import do MySql - Com métodos do crud

namespace escolaDeIdiomas
{
    class DAOIdioma
    {
        public MySqlConnection conexao;//Criando uma chave para a classe MYSQLCONNECTION
        public string dados;
        public string comando;
        public int i;
        public int contador;
        public int[] codigo;
        public string[] titulo;
        public string msg;//Variavel acumuladora - Unir os dados da consulta
        public DAOIdioma()
        {
            //Conectar com o banco
            conexao = new MySqlConnection("server=localhost;Database=escoladeidiomas;Uid=root;Password=;Convert Zero DateTime=True");
            try
            {
                conexao.Open();//Tentar abrir a conexao com o banco de dados
                Console.WriteLine("Conectado com Sucesso");
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
                conexao.Close();//Fecha a conexao
            }//fim do try catch 
        }//fim do construtor

        public void Inserir(string titulo)
        {
            try
            {
                dados = $"('','{titulo}')";
                comando = $"insert into idioma(codigo,titulo) values {dados}";
                //Lançar os dados no banco
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery(); // comando de inserção
                Console.WriteLine($"Inseridos com sucesso! {resultado}");//Visualização do resultado
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
            }//fim do try_catch
        }//fim do inserir

        //Metodo para preencher o vetor
        public void PreencherVetor()
        {
            string query = "select * from idioma";
            //Instanciar os vetores
            codigo = new int[100];
            titulo = new string[100];

            //Reafirmar que quero preencher com 0 e "" os vetores
            for (i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                titulo[i] = "";
            }//fim do for

            //Executar o comando no BD
            MySqlCommand coletar = new MySqlCommand(query, conexao);
            //Leitura dos dados do Banco - Por linha
            MySqlDataReader leitura = coletar.ExecuteReader();


            i = 0;
            contador = 0;
            //Buscar os dados do banco e preencher o vetor
            while (leitura.Read())
            {
                codigo[i] = Convert.ToInt32(leitura["codigo"]);
                titulo[i] = leitura["titulo"] + "";
                i++;//Ande pelo vetor
                contador++;//Contar quantos dados foram inseridos   
            }//fim do while

            //Fechar a leitura dos dados com o banco de dados
            leitura.Close();
        }//fim do preencher

        public string ConsultarTudo()
        {
            //preencher vetor
            PreencherVetor();
            msg = ""; //Instanciando a variavel
            for (i = 0; i < contador; i++)
            {
                msg += $"\nCódigo: {codigo[i]} \nTítulo: {titulo[i]}\n";
            }//fim do for
            //Mostrar todos os dados do BD
            return msg;
        }//fim do metodo

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador; i++)
            {
                if (this.codigo[i] == codigo)
                {
                    msg = $"\nCódigo: {this.codigo[i]} \nTítulo: {titulo[i]}\n";
                    return msg;
                }//fim do if
            }//fim do for
            return "\n\nCódigo informado não foi encontrado!";
        }//fim do metodo

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update idioma set {campo} = '{novoDado}' where codigo = '{codigo}'";
                //Executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }
        }//fim do metodo

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from idioma where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado excluído";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }
        }//fim do metodo

    }//fim da classe
}//fim do projeto
