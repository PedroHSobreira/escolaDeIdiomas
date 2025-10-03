using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data; //Import do MySQL
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using Org.BouncyCastle.Asn1.Mozilla; //Import do MySql - Com métodos do crud

namespace escolaDeIdiomas
{
    class DAOAluno
    {
        public MySqlConnection conexao;//Criando uma chave para a classe MYSQLCONNECTION
        public string dados;
        public string comando;
        public int i;
        public int contador;
        public int[] codigo;
        public string[] nome;
        public long[] cpf;
        public string[] email;
        public string[] telefone;
        public DateTime[] dtNascimento;
        public string msg;

        public DAOAluno()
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

        public void Inserir(string nome, long cpf, string email, string telefone, DateTime dtNascimento)
        {
            try
            {
                //Modificar
                MySqlParameter parameter = new MySqlParameter();
                parameter.ParameterName = "@Date";
                parameter.MySqlDbType = MySqlDbType.Date;
                parameter.Value = $"{dtNascimento.Year}-{dtNascimento.Month}-{dtNascimento.Day}";

                dados = $"('','{nome}','{cpf}','{email}','{telefone}','{parameter.Value}')";
                comando = $"Insert into aluno (codigo,nome,cpf,email,telefone,dtNascimento) values {dados}";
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

        //Metodo para preencher o vetor
        public void PreencherVetor()
        {
            string query = "select * from Aluno";//Comando SQL para acesso aos dados
            //Instanciar os vetores
            codigo = new int[100];
            nome = new string[100];
            cpf = new long[100];
            email = new string[100];
            telefone = new string[100];
            dtNascimento = new DateTime[100];

            //Reafirmar que eu quero preencher com 0 e "" os vetores
            for (i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                nome[i] = "";
                cpf[i] = 0;
                email[i] = "";
                telefone[i] = "";
                dtNascimento[i] = new DateTime();
            }//fim do for

            //Executar o comando do BD
            MySqlCommand coletar = new MySqlCommand(query, conexao);
            //Leutra dos dados do Banco - Por linha
            MySqlDataReader leitura = coletar.ExecuteReader();

            i = 0;
            contador = 0;
            //Buscar os dados do banco e preencher o vetor
            while (leitura.Read())
            {
                codigo[i] = Convert.ToInt32(leitura["codigo"]);
                nome[i] = leitura["nome"] + "";
                cpf[i] = Convert.ToInt64(leitura["cpf"]);
                email[i] = leitura["email"] + "";
                telefone[i] = leitura["telefone"] + "";
                dtNascimento[i] = Convert.ToDateTime(leitura["dtNascimento"]);
                i++;//Ande pelo vetor
                contador++;//Conta exatamente quantos dados foram inseridos
            }//fim do while

            //fechar a leitura dos dados com o banco de dados
            leitura.Close();
        }//fim do preencher

        public string ConsultarTudo()
        {
            //preencher o vetor
            PreencherVetor();
            msg = ""; //Instanciando a variavel
            for (i = 0; i < contador; i++)
            {
                msg += $"\n\nCódigo: {codigo[i]} \n Nome: {nome[i]} \n CPF: {cpf[i]} \n E-Mail: {email[i]} \n Telefone {telefone[i]} \n Data de Nascimento: {dtNascimento[i]}";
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
                    msg += $"\n\nCódigo: {this.codigo[i]} \n Nome: {nome[i]} \n CPF: {cpf[i]} \n E-Mail: {email[i]} \n Telefone {telefone[i]} \n Data de Nascimento: {dtNascimento[i]}";
                    return msg;
                }//fim do if
            }//fim do metodo
            return "\n\nCódigo informado não foi encontrado!";
        }//fim do método

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"uptade aluno set {campo} = '{novoDado}' where codigo = '{codigo}'";
                //Executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }//fim do try catch
        }//fim do metodo

        public string Atualizar(int codigo, string campo, DateTime novoDado)
        {
            try
            {
                string query = $"uptade aluno set {campo} = '{novoDado}' where codigo = '{codigo}'";
                //Executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado!\n\n {erro}";
            }
        }//fim do metodo DateTime

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from aluno where codigo = '{codigo}'";
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado excluído!";
            }
            catch (Exception erro)
            {
                return $"Algo deu errado \n\n {erro}";
            }
        }//fim do metodo

    }//fim da classe
}//fim do projeto