using DGCSchoolapi.Models;
using Npgsql;

namespace DGCSchoolapi.DataAccesses
{
    public class InscriptionRepository
    {

        private readonly string _connectionString;

        public InscriptionRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        // --- GET ALL (Retourne une liste) ---
        public List<Inscription> GetAll()
        {
            var liste = new List<Inscription>();
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                // Rappel : guillemets obligatoires si majuscules dans pgAdmin
                string sql = "SELECT * FROM \"Inscription\"";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new Inscription
                            {
                                EtudiantId = (int)reader["EtudiantId"],
                                CoursId = (int)reader["CoursId"],
                                Note = Convert.ToDecimal(reader["Note"])
                            });
                        }
                    }
                }
            }
            return liste;
        }

        // --- ADD (VOID) ---
        public void Add(int EtudiantId, int CoursId, Inscription inscription)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO \"Inscription\"(\"EtudiantId\", \"CoursId\", \"Note\") VALUES (@eid, @cid, @note)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@note", inscription.Note);
                    cmd.Parameters.AddWithValue("@eid", inscription.EtudiantId);
                    cmd.Parameters.AddWithValue("@cid", inscription.CoursId);
                    cmd.ExecuteNonQuery();
                }
            }
        }


        // --- Delette ---
        // --- ADD ---
        public void Add(Inscription inscription)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                // Correction : Utiliser @eid, @cid et @note sans guillemets
                string sql = "INSERT INTO \"Inscription\"(\"EtudiantId\", \"CoursId\", \"Note\") VALUES (@eid, @cid, @note)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@eid", inscription.EtudiantId);
                    cmd.Parameters.AddWithValue("@cid", inscription.CoursId); // Correction du doublon ici
                    cmd.Parameters.AddWithValue("@note", (object)inscription.Note ?? DBNull.Value); // Gère le cas où la note est vide
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // --- DELETE ---
        public void Delete(int eid, int cid)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                // Correction : Harmonisation des noms @eid et @cid
                var delette = "DELETE FROM \"inscription\" WHERE \"etudiantId\" = @eid AND \"coursId\" = @cid";
                using (var cmd = new NpgsqlCommand(delette, conn))
                {
                    cmd.Parameters.AddWithValue("@eid", eid);
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // --- PUT ---
        public void Put(Inscription inscription)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                // Correction : Harmonisation de la casse @eid et @cid
                var put = "UPDATE \"Inscription\" SET \"Note\" = @note WHERE \"EtudiantId\" = @eid AND \"CoursId\" = @cid";
                using (var cmd = new NpgsqlCommand(put, conn))
                {
                    cmd.Parameters.AddWithValue("@eid", inscription.EtudiantId);
                    cmd.Parameters.AddWithValue("@cid", inscription.CoursId);
                    cmd.Parameters.AddWithValue("@note", (object)inscription.Note ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}