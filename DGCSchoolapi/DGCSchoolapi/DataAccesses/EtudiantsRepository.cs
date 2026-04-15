using DGCSchoolapi.Models;
using Npgsql;

namespace DGCSchoolapi.DataAccesses
{
    public class EtudiantsRepository
    {
        private readonly string _connectionString;

        public EtudiantsRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // --- GET ALL (Retourne une liste) ---
        public List<Etudiants> GetAll()
        {
            var liste = new List<Etudiants>();
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                // Rappel : guillemets obligatoires si majuscules dans pgAdmin
                string sql = "SELECT * FROM \"Etudiants\"";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new Etudiants
                            {
                                Id = (int)reader["Id"],
                                Nom = reader["Nom"].ToString(),
                                Prenom = reader["Prenom"].ToString(),
                                Matricule = reader["Matricule"].ToString()
                            });
                        }
                    }
                }
            }
            return liste;
        }

        // --- ADD (VOID) ---
        public void Add(Etudiants etu)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO \"Etudiants\" (\"Nom\", \"Prenom\", \"Matricule\") VALUES (@nom, @pre, @mat)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@nom", etu.Nom);
                    cmd.Parameters.AddWithValue("@pre", etu.Prenom);
                    cmd.Parameters.AddWithValue("@mat", etu.Matricule);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // --- Delette ---
        public void Delete(int id)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {  conn.Open();

                var delette = "DELETE FROM \"Etudiants\" WHERE \"Id\" = @id";
                using (var cmd = new NpgsqlCommand(delette, conn))
                {
                    cmd.Parameters.AddWithValue("@id",id);
                    cmd.ExecuteNonQuery();

                }

            }
        }

        // --- PUT --- 
        public void Put(int id, Etudiants etudiant)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var put = "UPDATE \"Etudiants\" SET \"Nom\" = @nom, \"Prenom\" = @pre, \"Matricule\" = @mat WHERE \"Id\" = @id";
                using(var cmd = new NpgsqlCommand(put, conn))
                {
                    cmd.Parameters.AddWithValue("@id", etudiant.Id);
                    cmd.Parameters.AddWithValue("@nom", etudiant.Nom);
                    cmd.Parameters.AddWithValue("@pre", etudiant.Prenom);
                    cmd.Parameters.AddWithValue("@mat", etudiant.Matricule);
                    cmd.ExecuteNonQuery();

                }
            }
        }

    }
}
