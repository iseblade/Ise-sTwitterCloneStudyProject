using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using System.Threading.Tasks;
using Npgsql;
using RabbitMQ.Client;

namespace PostCreate
{
    public class CreatePost
    {
        private string _url = "amqps://tffrrikg:sN8L7RNBlRiDMq3IjrJAWl-hgxXJjaD-@goose.rmq2.cloudamqp.com/tffrrikg";
        private IModel channel;


        public List<postDTO> CreatenewPost(string userId,string message)
        {
            try
            {
                var connStr = new NpgsqlConnectionStringBuilder("Server=c-twitterclonecluster.b5ki5p3xem2df3.postgres.cosmos.azure.com;Database=TwitterCloneDB;Port=5432;User Id=citus;Password=DBPASSWORD;Ssl Mode=Require;");
                //var connString = "c-twitterclonecluster.b5ki5p3xem2df3.postgres.cosmos.azure.com;Database=TwitterCloneDB;Port=5432;User Id=citus;Password=#99Nas02at05;Ssl Mode=Require;";
                using var conn = new NpgsqlConnection(connStr.ToString());
                conn.Open();
                using var cmd = new NpgsqlCommand("SELECT id FROM public.users WHERE user_id = '5d0b27ce-f9ab-4357-97ed-ca3ab8466163';");
                cmd.Connection = conn;

                var reader = cmd.ExecuteReader();
                reader.Read();
                int newUserId = reader.GetInt32(0);
                reader.Close();
                //cmd.CommandText = "SELECT id FROM public.users WHERE user_id = 5d0b27ce-f9ab-4357-97ed-ca3ab8466163;";
                //var newUserId = cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();

                Console.WriteLine(" [.] " + newUserId);

                //int newUserId = cmd.ExecuteNonQuery("SELECT id FROM public.users WHERE user_id = " + 1);
                //INSERT INTO public.posts (user_id, post_text) VALUES ('" + newUserId + "', 'Tester2')
                cmd.CommandText = "INSERT INTO public.posts (user_id, post_text) VALUES (@user_id, @post_text)";

                ////using var cmd = new NpgsqlCommand("SELECT * FROM \"Dota2AnaliticsBackend\".heroes", conn);

                cmd.Parameters.AddWithValue("user_id", newUserId);
                cmd.Parameters.AddWithValue("post_text", message);
                cmd.ExecuteNonQuery();
                cmd.Parameters.Clear();

                List<postDTO> posts = new List<postDTO>();
                cmd.CommandText = "SELECT public.users.user_name, public.posts.post_text FROM public.posts join public.users on public.posts.user_id = public.users.id WHERE public.posts.user_id = " + newUserId + " ORDER BY public.users.id desc LIMIT 10;";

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
                Console.WriteLine(" [.] " + posts.Count);

                return posts;
            }
            catch (Exception e)
            {
                Console.WriteLine(" [.] " + e.Message);
                return null;
            }

        }
            
    }
}
