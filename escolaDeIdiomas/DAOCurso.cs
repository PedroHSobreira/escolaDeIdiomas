using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using MySql.Data; //Import do MySQL
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using Org.BouncyCastle.Asn1.Mozilla; //Import do MySql - Com métodos do crud


namespace escolaDeIdiomas
{
    class DAOCurso
    {
        public MySqlConnection conexao;//Criando uma chave para a classe MYSQLCONNECTION
        public string dados;
        public string comando;
        public int i;
        public int contador;
        public string msg;//Variavel acumuladora - Unir os dados da consulta
        public int[] codigo;
        public string[] nome;
        public int[] cargaHoraria;
        public double[] valor;
        public int[] codigoIdioma;
        public int[] codigoAvaliacao;
        public DAOCurso()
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

        public void Inserir(string nome, int cargaHoraria,double valor,int codigoIdioma,int codigoAvaliacao)
        {
            try
            {
                dados = $"('','{nome}','{cargaHoraria}','{valor}','{codigoIdioma}','{codigoAvaliacao}')";
                comando = $"Insert into curso(codigo,nome,cargaHoraria,valor,codigoIdioma.codigoAvaliacao) values{dados}";
                //Lançar dados no banco
                MySqlCommand sql = new MySqlCommand(comando, conexao);
                string resultado = "" + sql.ExecuteNonQuery();//Comando de inserção/açoes
                Console.WriteLine($"Inserido com sucesso {resultado}");//Visualização do resultado
            }
            catch (Exception erro)
            {
                Console.WriteLine($"Algo deu errado!\n\n {erro}");
            }//fim do try catch
        }//fim do inserir

        public void PreencherVetor()
        {
            string query = "select * from curso";
            //instanciar os vetores
            codigo = new int[100];
            nome = new string[100];
            cargaHoraria = new int[100];
            valor = new double[100];
            codigoIdioma = new int[100];
            codigoAvaliacao = new int[100];

            //Reafirmar que quero preencher com 0 e "" os vetores
            for (int i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                nome[i] = "";
                cargaHoraria[i] = 0;
                valor[i] = 0;
                codigoIdioma[i] = 0;
                codigoAvaliacao[i] = 0;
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
                nome[i] = leitura["nome"] + "";
                cargaHoraria[i] = Convert.ToInt32(leitura["cargaHoraria"]);
                valor[i] = Convert.ToDouble(leitura["valor"]);
                codigoIdioma[i] = Convert.ToInt32(leitura["codigoIdioma"]);
                codigoAvaliacao[i] = Convert.ToInt32(leitura["codigoAvaliacao"]);
                i++;//Ande pelo vetor
                contador++;//Contar quantos dados foram inseridos
            }//fim do while

            //fechar a leitura
            leitura.Close();
        }//fim do preencher

        public string ConsultarTudo()
        {
            //Preencher o vetor
            PreencherVetor();
            msg = "";
            for (int i = 0; i < contador; i++)
            {
                msg += $"\n\nCódigo: {codigo[i]} \nNome: {nome[i]} \nCarga Horária: {cargaHoraria[i]} \nValor {valor[i]} \nCodigo Idioma: {codigoIdioma[i]} \nCodigo Avaliacao: {codigoAvaliacao[i]}";
            }//fim do for
            //Mostrar todos os dados do BD
            return msg;
        }//fim do método

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador;i++)
            {
                if (this.codigo[i] == codigo)
                {
                    msg += $"\n\nCódigo: {this.codigo[i]} \nNome: {nome[i]} \nCarga Horária: {cargaHoraria[i]} \nValor {valor[i]} \nCodigo Idioma: {codigoIdioma[i]} \nCodigo Avaliacao: {codigoAvaliacao[i]}";
                    return msg;
                }//fim do if
            }//fim do metodo
            return "\n\nCodigo informado nao foi encontrado";
        }//fim do metodo

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update curso set {campo} = '{novoDado}' where codigo = '{codigo}'";
                //Executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }
        }//fim do método string

        public string Atualizar(int codigo, string campo, double novoDado)
        {
            try
            {
                string query = $"update curso set {campo} = '{novoDado}' where codigo = '{codigo}'";
                //Executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }
        }//fim do método string

        public string Atualizar(int codigo, string campo, int novoDado)
        {
            try
            {
                string query = $"update curso set {campo} = '{novoDado}' where codigo = '{codigo}'";
                //Executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }
        }//fim do método string

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from curso where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado excluído!";
            }
            catch (Exception erro)
            {
                return $"Algo deu errado\n\n {erro}";
            }
        }//fim do método
    }//fim do class
}//fim do projeto
