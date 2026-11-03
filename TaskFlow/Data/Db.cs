using System;
using System.Data;
using System.Data.SqlClient;

namespace TaskFlow
{
    /// <summary>
    /// All database access goes through this class.
    /// Every method opens its own connection and closes it when done.
    /// </summary>
    public static class Db
    {
        // Change "localhost" to the server name shown in the SSMS "Connect to Server" window,
        // for example ".\SQLEXPRESS" or "DESKTOP-ABC123\SQLEXPRESS".
        public const string ConnectionString =
            @"Data Source=localhost;Initial Catalog=TaskFlowDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection Open()
        {
            var conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>Runs a SELECT and returns the rows.</summary>
        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (var conn = Open())
            using (var cmd = new SqlCommand(sql, conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(parameters);
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        /// <summary>Runs INSERT / UPDATE / DELETE and returns the number of rows affected.</summary>
        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var conn = Open())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Runs a query that returns a single value (e.g. COUNT).</summary>
        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (var conn = Open())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>Creates a parameter; null becomes DBNull.</summary>
        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        /// <summary>Creates a UNIQUEIDENTIFIER parameter; null becomes DBNull.</summary>
        public static SqlParameter PGuid(string name, Guid? value)
        {
            return new SqlParameter(name, SqlDbType.UniqueIdentifier)
            {
                Value = value.HasValue ? (object)value.Value : DBNull.Value
            };
        }

        /// <summary>Creates a DATETIMEOFFSET parameter; null becomes DBNull.</summary>
        public static SqlParameter PDate(string name, DateTimeOffset? value)
        {
            return new SqlParameter(name, SqlDbType.DateTimeOffset)
            {
                Value = value.HasValue ? (object)value.Value : DBNull.Value
            };
        }

        /// <summary>The logged-in user's id, used in every WHERE clause.</summary>
        public static SqlParameter UserParam()
        {
            return PGuid("@user_id", Session.UserId);
        }
    }
}
