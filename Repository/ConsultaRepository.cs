using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CachorroSQL
{
    public class ConsultaRepository
    {
        public int Inserir(Consulta consulta)
        {
            const string sql = @"
        INSERT INTO Consultas (IdCachorro, Data)
        VALUES (@IdCachorro, @Data);
        SELECT CAST(SCOPE_IDENTITY() AS int);";

            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            cmd.AddParameter("@IdCachorro", consulta.IdCachorro);
            cmd.AddParameter("@Data", consulta.Data.ToDateTime(new TimeOnly(0, 0))); // converte DateOnly para DateTime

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
                if (!Enum.TryParse<Raca>(racaStr, out var raca))
                {
                    raca = Raca.Desconhecida;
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

        public Consulta? ObterPorId(int idConsulta)
        {
            const string sql = @"
        SELECT IdConsulta, IdCachorro, Data
        FROM Consultas
        WHERE IdConsulta = @IdConsulta";

            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.AddParameter("@IdConsulta", idConsulta);

            using var dr = cmd.ExecuteReader();

            if (!dr.Read())
                return null;

            return new Consulta
            {
                IdConsulta = dr.GetInt32(dr.GetOrdinal("IdConsulta")),
                IdCachorro = dr.GetInt32(dr.GetOrdinal("IdCachorro")),
                Data = DateOnly.FromDateTime(dr.GetDateTime(dr.GetOrdinal("Data")))
            };
        }

        public bool Atualizar(Consulta consulta)
        {
            const string sql = @"
        UPDATE Consultas
        SET IdCachorro = @IdCachorro, Data = @Data
        WHERE IdConsulta = @IdConsulta";

            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;

            cmd.AddParameter("@IdConsulta", consulta.IdConsulta);
            cmd.AddParameter("@IdCachorro", consulta.IdCachorro);
            cmd.AddParameter("@Data", consulta.Data.ToDateTime(new TimeOnly(0, 0)));

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Excluir(int idConsulta)
        {
            const string sql = "DELETE FROM Consultas WHERE IdConsulta = @IdConsulta";

            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.AddParameter("@IdConsulta", idConsulta);

            return cmd.ExecuteNonQuery() > 0;
        }

        public List<Consulta> ListarPorCachorro(int idCachorro)
        {
            const string sql = @"
        SELECT IdConsulta, IdCachorro, Data
        FROM Consultas
        WHERE IdCachorro = @IdCachorro
        ORDER BY Data";

            using var conn = Db.GetConnection();
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.AddParameter("@IdCachorro", idCachorro);

            using var dr = cmd.ExecuteReader();
            var lista = new List<Consulta>();

            while (dr.Read())
            {
                lista.Add(new Consulta
                {
                    IdConsulta = dr.GetInt32(0),
                    IdCachorro = dr.GetInt32(1),
                    Data = DateOnly.FromDateTime(dr.GetDateTime(2))
                });
            }

            return lista;
        }

    }
}
