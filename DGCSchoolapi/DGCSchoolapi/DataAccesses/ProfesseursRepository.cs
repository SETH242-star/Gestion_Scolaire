using DGCSchoolapi.Models;
using Npgsql;

namespace DGCSchoolapi.DataAccesses
{
    public class ProfesseursRepository
    {
        private readonly string _connectionString;

        public ProfesseursRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // --- GetAll de tous les profs ---
        public List<Professeurs> GetAll()
        {
            var liste = new List<Professeurs>();
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                // Rappel : guillemets obligatoires si majuscules dans pgAdmin
                string sql = "SELECT * FROM \"Professeurs\"";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new Professeurs
                            {
                                Id = (int)reader["Id"],
                                Nom = reader["Nom"].ToString(),
                                Prenom = reader["Prenom"].ToString(),
                                Matiere = reader["Matiere"].ToString()
                            });
                        }
                    }
                }
                 return liste;
            }
            
        }

        // --- Add professeurs ---
        public void Add(Professeurs prof)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO \"Professeurs\" (\"Nom\", \"Prenom\", \"Matiere\") VALUES (@nom, @pre, @mat)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", prof.Nom);
                    cmd.Parameters.AddWithValue("@pre", prof.Prenom);
                    cmd.Parameters.AddWithValue("@mat", prof.Matiere);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // --- Delette ---
        public void Delete(int id)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();

                var delette = "DELETE FROM \"Professeurs\" WHERE \"Id\" = @id";
                using (var cmd = new NpgsqlCommand(delette, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                }

            }
        }

        // --- PUT --- 
        public void Put(int id, Professeurs prof)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var put = "UPDATE \"Professeurs\" SET \"Nom\" = @nom, \"Prenom\" = @pre, \"Matiere\" = @mat WHERE \"Id\" = @id";
                using (var cmd = new NpgsqlCommand(put, conn))
                {
                    cmd.Parameters.AddWithValue("@id", prof.Id);
                    cmd.Parameters.AddWithValue("@nom", prof.Nom);
                    cmd.Parameters.AddWithValue("@pre", prof.Prenom);
                    cmd.Parameters.AddWithValue("@mat", prof.Matiere);
                    cmd.ExecuteNonQuery();

                }
            }
        }
    }

}
