using MySql.Data.MySqlClient;
using System;

public class PacienteCRUD
{
    string conexao = "Server=localhost;Database=HospitalDB;Uid=root;Pwd=root;";

    public void Cadastrar(Paciente p)
    {
        MySqlConnection conn = new MySqlConnection(conexao);
        conn.Open();

        string sql = "INSERT INTO Pacientes (Nome, Sintoma, Tipo) VALUES (@n, @s, @t)";
        MySqlCommand cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@n", p.Nome);
        cmd.Parameters.AddWithValue("@s", p.Sintoma);
        cmd.Parameters.AddWithValue("@t", p.Tipo);

        cmd.ExecuteNonQuery();
        conn.Close();
    }

    public void Listar()
    {
        MySqlConnection conn = new MySqlConnection(conexao);
        conn.Open();

        string sql = "SELECT * FROM Pacientes ORDER BY Tipo DESC, HoraCadastro ASC";
        MySqlCommand cmd = new MySqlCommand(sql, conn);
        MySqlDataReader reader = cmd.ExecuteReader();

        Paciente[] lista = new Paciente[15];
        int index = 0;

        while (reader.Read() && index < 15)
        {
            Paciente p = new Paciente();

            p.Id = int.Parse(reader["Id"].ToString());
            p.Nome = reader["Nome"].ToString();
            p.Sintoma = reader["Sintoma"].ToString();
            p.Tipo = reader["Tipo"].ToString();
            p.HoraCadastro = DateTime.Parse(reader["HoraCadastro"].ToString());

            lista[index] = p;
            index++;
        }

        conn.Close();

        for (int i = 0; i < index; i++)
        {
            Paciente p = lista[i];
            Console.WriteLine(
                "ID: " + p.Id +
                " | Nome: " + p.Nome +
                " | Sintoma: " + p.Sintoma +
                " | Tipo: " + p.Tipo +
                " | Hora: " + p.HoraCadastro
            );
        }
    }

    public void RemoverPrimeiroDaFila()
    {
        MySqlConnection conn = new MySqlConnection(conexao);
        conn.Open();

        string sqlBusca = "SELECT Id FROM Pacientes ORDER BY Tipo DESC, HoraCadastro ASC LIMIT 1";
        MySqlCommand cmdBusca = new MySqlCommand(sqlBusca, conn);
        MySqlDataReader reader = cmdBusca.ExecuteReader();

        int idEncontrado = -1;

        if (reader.Read())
        {
            idEncontrado = int.Parse(reader["Id"].ToString());
        }

        reader.Close();

        if (idEncontrado != -1)
        {
            string sqlDel = "DELETE FROM Pacientes WHERE Id=@id";
            MySqlCommand cmd = new MySqlCommand(sqlDel, conn);
            cmd.Parameters.AddWithValue("@id", idEncontrado);
            cmd.ExecuteNonQuery();
        }

        conn.Close();
    }

    public void AlterarPorNome(string nomeOriginal, string novoNome, string novoSintoma, string novoTipo)
    {
        MySqlConnection conn = new MySqlConnection(conexao);
        conn.Open();

        string sql = "UPDATE Pacientes SET Nome=@n, Sintoma=@s, Tipo=@t WHERE Nome=@no";
        MySqlCommand cmd = new MySqlCommand(sql, conn);

        cmd.Parameters.AddWithValue("@n", novoNome);
        cmd.Parameters.AddWithValue("@s", novoSintoma);
        cmd.Parameters.AddWithValue("@t", novoTipo);
        cmd.Parameters.AddWithValue("@no", nomeOriginal);

        cmd.ExecuteNonQuery();
        conn.Close();
    }
}
