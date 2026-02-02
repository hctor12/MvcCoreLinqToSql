using Microsoft.Data.SqlClient;
using MvcCoreLinqToSql.Models;
using System.Data;

namespace MvcCoreLinqToSql.Repositories
{
    public class RepositoryEnfermos
    {
        private DataTable tablaEnfermos;
        private SqlConnection cn;
        private SqlCommand com;
        public RepositoryEnfermos()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=sa;Encrypt=True;Trust Server Certificate=True";
            string sql = "select * from ENFERMO";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaEnfermos = new DataTable();
            ad.Fill(this.tablaEnfermos);
        }

        public List<Enfermo> GetEnfermos()
        {
            List<Enfermo> enfermos = new List<Enfermo>();
            var consulta = from datos in this.tablaEnfermos.AsEnumerable() select datos;
            foreach (var row in consulta)
            {
                Enfermo enf = new Enfermo
                {
                    INSCRIPCION = row.Field<string>("INSCRIPCION"),
                    APELLIDO = row.Field<string>("APELLIDO"),
                    DIRECCION = row.Field<string>("DIRECCION"),
                    FECHA_NAC = row.Field<DateTime>("FECHA_NAC"),
                    S = row.Field<string>("S"),
                    NSS = row.Field<string>("NSS")
                };
                enfermos.Add(enf);
            }

            return enfermos;
        }

        public Enfermo FindEnfermo(string id)
        {
            var consulta = from datos in this.tablaEnfermos.AsEnumerable() where datos.Field<string>("INSCRIPCION") == id select datos;
            var row = consulta.First();
            Enfermo enfermo = new Enfermo
            {
                INSCRIPCION = row.Field<string>("INSCRIPCION"),
                APELLIDO = row.Field<string>("APELLIDO"),
                DIRECCION = row.Field<string>("DIRECCION"),
                FECHA_NAC = row.Field<DateTime>("FECHA_NAC"),
                S = row.Field<string>("S"),
                NSS = row.Field<string>("NSS")
            };
            return enfermo;
        }

        public async Task DeleteEnfermo(string id)
        {
            string sql = "DELETE FROM ENFERMO WHERE INSCRIPCION = @id";
            this.com.Parameters.AddWithValue("@id", id);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
    }
}
