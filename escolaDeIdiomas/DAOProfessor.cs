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
    class DAOProfessor
    {
        public MySqlConnection conexao;//Criando uma chave para a classe MYSQLCONNECTION
        public string dados;
        public string comando;
        public int i;
        public int contador;
        public string msg;
        public int[] codigo;
        public string[] nome;
        public string[] telefone;
        public string[] formacao;
        public string[] idiomas;

        public DAOProfessor()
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

        public void Inserir(string nome, string telefone, string formacao, string idiomas)
        {
            try
            {
                dados = $"('','{nome}','{telefone}','{formacao}','{idiomas}')";
                comando = $"insert into professor(codigo,nome,telefone,formacao,idiomas) values {dados}";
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
            string query = "select * from professor";//Comando SQL para acesso aos dados
            //Instanciar os vetores
            codigo = new int[100];
            nome = new string[100];
            telefone = new string[100];
            formacao = new string[100];
            idiomas = new string[100];

            //Reafirmar que eu quero preencher com 0 e "" os vetores
            for (i = 0; i < 100; i++)
            {
                codigo[i] = 0;
                nome[i] = "";
                telefone[i] = "";
                formacao[i] = "";
                idiomas[i] = "";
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
                telefone[i] = leitura["telefone"] + "";
                formacao[i] = leitura["formacao"] + "";
                idiomas[i] = leitura["idiomas"] + "";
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
                msg += $"\n\nCódigo: {codigo[i]} \n Nome: {nome[i]} \nTelefone: {telefone[i]} \nFormação: {formacao[i]} \nIdiomas: {idiomas[i]}";
            }//fim do for
            //Mostrar todos os dados do BD
            return msg;
        }//fim do consultar tudo

        public string ConsultarPorCodigo(int codigo)
        {
            PreencherVetor();
            msg = "";
            for (i = 0; i < contador; i++)
            {
                if (this.codigo[i] == codigo)
                {
                    msg += $"\n\nCódigo: {this.codigo[i]} \n Nome: {nome[i]} \nTelefone: {telefone[i]} \nFormação: {formacao[i]} \nIdiomas: {idiomas[i]}";
                    return msg;
                }//fim do if
            }//fim do metodo
            return "\n\n Código informado nao foi encontrado!";
        }//fim do Consultar por codigo

        public string Atualizar(int codigo, string campo, string novoDado)
        {
            try
            {
                string query = $"update professor set {campo} = '{novoDado}' where codigo = '{codigo}'";
                //Executar o comando
                MySqlCommand sql = new MySqlCommand(query, conexao);
                string resultado = "" + sql.ExecuteNonQuery();
                return resultado + " dado atualizado com sucesso!";
            }
            catch (Exception erro)
            {
                return $"\nAlgo deu errado! \n\n {erro}";
            }//fim do try catch
        }//fim do metodo

        public string Deletar(int codigo)
        {
            try
            {
                string query = $"delete from professor where codigo = '{codigo}'";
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
