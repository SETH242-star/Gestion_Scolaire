namespace DGCSchoolapi.Models
{
    public class Inscription
    {
        public int EtudiantId { get; set; }
        public int CoursId { get; set; }
        public decimal? Note { get; set; }

        //
        public Etudiants Etudiant { get; set; }
        public Cours Cours { get; set; }
    }
}
