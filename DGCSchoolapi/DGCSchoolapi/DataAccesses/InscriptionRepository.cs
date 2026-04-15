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
                                CoursId = (int)reader["CoursId "],
                                Note = Convert.ToDecimal(reader["Note"])
                            });
                        }
                    }
                }
            }
            return liste;
        }

        // --- ADD (VOID) ---
        public void Add(Inscription inscription)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "INSERT INTO \"Inscription\" (\"Note\") VALUES (@note)";
                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@note", inscription.Note);
                    cmd.Parameters.AddWithValue("")
                    cmd.ExecuteNonQuery();
                }
            }
        }


        // --- Delette ---
        public void Delete(int eid, int cid)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();

                var delette = "DELETE FROM \"Inscription\" WHERE \"EtudiantId\" = @ied AND \"CoursId\" = @cId";
                using (var cmd = new NpgsqlCommand(delette, conn))
                {
                    cmd.Parameters.AddWithValue("@eid", eid);
                    cmd.Parameters.AddWithValue("@cid", cid);
                    cmd.ExecuteNonQuery();

                }

            }
        }

        // --- PUT --- 
        public void Put(int id, Inscription inscription)
        {
            using (var conn = new NpgsqlConnection(_connectionString))
            {
                conn.Open();
                var put = "UPDATE \"Inscription\" SET  \"Note\" = @note WHERE \"EtudiantId\" = @eId AND \"CoursId\" = @cId";
                using (var cmd = new NpgsqlCommand(put, conn))
                {
                    cmd.Parameters.AddWithValue("@eid", inscription.EtudiantId);
                    cmd.Parameters.AddWithValue("@cid", inscription.CoursId);
                    cmd.Parameters.AddWithValue("@note", inscription.Note);
                    cmd.ExecuteNonQuery();

                }
            }
        }


    }
}
