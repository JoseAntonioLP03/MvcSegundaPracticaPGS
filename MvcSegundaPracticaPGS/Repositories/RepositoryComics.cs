using Microsoft.Data.SqlClient;
using MvcSegundaPracticaPGS.Models;
using System.Data;

namespace MvcSegundaPracticaPGS.Repositories
{
    public class RepositoryComics
    {
        private SqlConnection cn;
        private SqlCommand com;
        private DataTable tablaComic;
        public RepositoryComics()
        {
            string connectionString = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=COMICS;Persist Security Info=True;User ID=sa;Trust Server Certificate=True";
            this.cn = new SqlConnection(connectionString);
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
            //Comics
            string sql = "select * from COMICS";
            SqlDataAdapter ad = new(sql, this.cn);
            this.tablaComic = new DataTable();
            ad.Fill(this.tablaComic);
        }
        public List<Comic> GetComics()
        {
            var consulta = from datos in this.tablaComic.AsEnumerable()
                           select datos;
            List<Comic> comics = new List<Comic>();
            foreach (var row in consulta)
            {
                Comic comic = new Comic()
                {
                    IDCOMIC = row.Field<int>("IDCOMIC"),
                    NOMBRE = row.Field<string>("NOMBRE"),
                    IMAGEN = row.Field<string>("IMAGEN"),
                    DESCRIPCION = row.Field<string>("DESCRIPCION")
                };
                comics.Add(comic);
            }
            return comics;
        }
        //Crear
        public void CreateComic(Comic com)
        {
            var consulta = from datos in this.tablaComic.AsEnumerable()
                           select datos;
            var row = consulta.FirstOrDefault();
            int maximoId = consulta.Max(x => x.Field<int>("IDCOMIC"));
            int idSuperior = maximoId + 1;
            string sql = "insert into COMICS (IDCOMIC,NOMBRE,IMAGEN,DESCRIPCION) values (@idcomic, @nombre,@imagen,@descripcion)";
            this.com.Parameters.AddWithValue("@idcomic", idSuperior);
            this.com.Parameters.AddWithValue("@nombre", com.NOMBRE);
            this.com.Parameters.AddWithValue("@imagen", com.IMAGEN);
            this.com.Parameters.AddWithValue("@descripcion", com.DESCRIPCION);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.cn.Open();
            this.com.ExecuteNonQuery();
            this.cn.Close();
            this.com.Parameters.Clear();
        }
        public Comic GetComic(int id)
        {
            var consulta = from datos in this.tablaComic.AsEnumerable()
                           where datos.Field<int>("IDCOMIC") == id
                           select datos;
            var row = consulta.FirstOrDefault();
            Comic com = new Comic
            {
                IDCOMIC = row.Field<int>("IDCOMIC"),
                NOMBRE = row.Field<string>("NOMBRE"),
                IMAGEN = row.Field<string>("IMAGEN"),
                DESCRIPCION = row.Field<string>("DESCRIPCION"),
            };
            return com;
        }
    }
}
