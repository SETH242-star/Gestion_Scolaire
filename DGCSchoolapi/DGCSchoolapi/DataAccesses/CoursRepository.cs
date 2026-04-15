using DGCSchoolapi.Models;
using Npgsql;

namespace DGCSchoolapi.DataAccesses
{
    public class CoursRepository
    {

        private readonly string _connectionString;

        public CoursRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // --- GET ALL (Retourne une liste) ---
        public List<Cours> GetAll()
        {
            var liste = new List<Cours>();
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                // Rappel : guillemets obligatoires si majuscules dans pgAdmin
                string sql = "SELECT * FROM \"Cours\"";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new Cours
                            {
                                Id = (int)reader["Id"],
                                Titre = reader["Titre"].ToString(),
                                ProfesseurId = (int)reader["ProfesseurId"]
                            });
                        }
                    }
                }
            }
            return liste;
        }

        // --- ADD (VOID) ---
        public void Add(Cours cours)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO \"Cours\" (\"Titre\") VALUES (@titre)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@titre", cours.Titre);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // --- Delette ---
        public void Delete(int id, int pid)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();

                var delette = "DELETE FROM \"Cours\" WHERE \"Id\" = @id AND \"ProfesseurId\" = @pid";
                using (var cmd = new NpgsqlCommand(delette, conn))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@pid", pid);
                    cmd.ExecuteNonQuery();

                }

            }
        }

        // --- PUT --- 
        public void Put(int id,int pid, Cours cours)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var put = "UPDATE \"Cours\" SET \"Titre\" = @titre WHERE \"Id\" = @id AND \"ProfesseurId\" = @pid";
                using (var cmd = new NpgsqlCommand(put, conn))
                {
                    cmd.Parameters.AddWithValue("@id", cours.Id);
                    cmd.Parameters.AddWithValue("@titre", cours.Titre);
                    cmd.Parameters.AddWithValue("@pid", cours.ProfesseurId);
                    cmd.ExecuteNonQuery();

                }
            }
        }

    }
}
