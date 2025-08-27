using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using CachorroSQL;
public class CachorroRepository
{
    public int Inserir(Cachorro c)
    {
        const string sql = @"
    INSERT INTO Cachorros (Nome, Raca)
    VALUES (@Nome, @Raca);
    SELECT CAST(SCOPE_IDENTITY() AS int);";

        using var conn = Db.GetConnection();
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;

        cmd.AddParameter("@Nome", c.Nome);
        cmd.AddParameter("@Raca", c.Raca.ToString());

        return (int)(cmd.ExecuteScalar() ?? 0);
    }


    public List<Cachorro> Listar()
    {
        const string sql = "SELECT IdCachorro, Nome, Raca FROM Cachorros ORDER BY Nome";

        using var conn = Db.GetConnection();
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;

        using var dr = cmd.ExecuteReader();
        var lista = new List<Cachorro>();

        while (dr.Read())
        {
            var racaStr = dr.GetString(2);

            // Converte string para enum com TryParse para evitar erros
            if (!Enum.TryParse<Raca>(racaStr, out var raca))
            {
                raca = Raca.Desconhecida; // valor padrão, ajuste conforme seu enum
            }

            lista.Add(new Cachorro
            {
                Id = dr.GetInt32(0),
                Nome = dr.GetString(1),
                Raca = raca
            });
        }

        return lista;
    }

    public Cachorro? ObterPorId(int id)
    {
        const string sql = "SELECT IdCachorro, Nome, Raca FROM Cachorros WHERE IdCachorro = @Id";

        using var conn = Db.GetConnection();
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.AddParameter("@Id", id);

        using var dr = cmd.ExecuteReader();
        if (!dr.Read())
            return null;

        var racaStr = dr.GetString(2);
        if (!Enum.TryParse<Raca>(racaStr, out var raca))
        {
            raca = Raca.Desconhecida;
        }

        return new Cachorro
        {
            Id = dr.GetInt32(0),
            Nome = dr.GetString(1),
            Raca = raca
        };
    }

    public bool Atualizar(Cachorro c)
    {
        const string sql =
            @"
            UPDATE Cachorros
            SET Nome = @Nome, Raca = @Raca
          WHERE IdCachorro = @Id";


        using var conn = Db.GetConnection();
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;

        cmd.AddParameter("@Id", c.Id);
        cmd.AddParameter("@Nome", c.Nome);
        cmd.AddParameter("@Raca", c.Raca.ToString());  // enum para string

        return cmd.ExecuteNonQuery() > 0;
    }

    public bool Excluir(int id)
    {
        const string sql = " DELETE FROM Cachorros WHERE IdCachorro = @Id";


        using var conn = Db.GetConnection();
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.AddParameter("@Id", id);

        return cmd.ExecuteNonQuery() > 0;
    }
}
