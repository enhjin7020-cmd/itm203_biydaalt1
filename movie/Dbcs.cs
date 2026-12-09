using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace movie
{
    static class Db
    {
        public const string Cs = @"Server=DESKTOP-QHQVQJI\SQLEXPRESS;Database=CinemaDB;Integrated Security=True";

        public static DataTable Query(string sql, int id)
        {
            var table = new DataTable();
            using (var a = new SqlDataAdapter(sql, Cs))
            {
                a.SelectCommand.Parameters.AddWithValue("@id", id);
                a.Fill(table);
            }
            return table;
        }

        // Бүх киног DB-ээс уншина
        public static DataTable Movies()
        {
            var table = new DataTable();
            using (var a = new SqlDataAdapter(
                "SELECT Id, Title, Genre, Duration, Price, Poster FROM Movies ORDER BY Id", Cs))
            {
                a.Fill(table);
            }
            return table;
        }

        // Бүх суудлыг нэг transaction-д хадгална: аль нэг нь алдаа өгвөл юу ч хадгалагдахгүй
        public static void BookSeats(int showId, IEnumerable<string> seatNos, string code)
        {
            using (var conn = new SqlConnection(Cs))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        foreach (var no in seatNos)
                        {
                            using (var cmd = new SqlCommand(
                                "INSERT INTO Bookings (ShowId, SeatNo, Code) VALUES (@id, @seat, @code)",
                                conn, tx))
                            {
                                cmd.Parameters.AddWithValue("@id", showId);
                                cmd.Parameters.AddWithValue("@seat", no);
                                cmd.Parameters.AddWithValue("@code", code);
                                cmd.ExecuteNonQuery();
                            }
                        }
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}