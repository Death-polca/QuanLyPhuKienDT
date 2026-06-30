using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace QuanLyPhuKienDT.DB
{
    public static class Database
    {
        public static string ConnStr =
            "Server=localhost;Database=PhuKienDT;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnStr);
        }

        public static int Execute(string sql, Action<SqlCommand>? bind = null)
        {
            using var con = GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            bind?.Invoke(cmd);
            return cmd.ExecuteNonQuery();
        }

        public static List<T> Query<T>(string sql, Func<SqlDataReader, T> map, Action<SqlCommand>? bind = null)
        {
            var list = new List<T>();
            using var con = GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            bind?.Invoke(cmd);
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(map(r));
            return list;
        }

        public static object? Scalar(string sql, Action<SqlCommand>? bind = null)
        {
            using var con = GetConnection();
            con.Open();
            using var cmd = new SqlCommand(sql, con);
            bind?.Invoke(cmd);
            return cmd.ExecuteScalar();
        }
    }
}
