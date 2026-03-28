using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostAccess
{
    internal class RetrievePosts
    {
        public int RetrievalHandler(int n)
        {
            return n/2;
        }

        private bool CheckExistence()
        {
            return false;
        }

        public List<postDTO> GetPosts()
        {
            var connStr = new NpgsqlConnectionStringBuilder("Server=c-twitterclonecluster.b5ki5p3xem2df3.postgres.cosmos.azure.com;Database=TwitterCloneDB;Port=5432;User Id=citus;Password=DBPASSWORD;Ssl Mode=Require;");
            //var connString = "c-twitterclonecluster.b5ki5p3xem2df3.postgres.cosmos.azure.com;Database=TwitterCloneDB;Port=5432;User Id=citus;Password=#99Nas02at05;Ssl Mode=Require;";
            using var conn = new NpgsqlConnection(connStr.ToString());
            conn.Open();
            using var cmd = new NpgsqlCommand();
            cmd.Connection = conn;
            List<postDTO> posts = new List<postDTO>();
            cmd.CommandText = "SELECT public.users.user_name, public.posts.post_text FROM public.posts join public.users on public.posts.user_id = public.users.id ORDER BY public.users.id desc LIMIT 10;";

            using (var reader2 = cmd.ExecuteReader())
            {
                while (reader2.Read())
                {
                    posts.Add(new postDTO
                    {
                        user = reader2.GetString(0),
                        post_text = reader2.GetString(1)
                    });
                }
            }

            return posts;
        }
    }
}
