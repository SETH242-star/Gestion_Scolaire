namespace DGCSchoolapi.Models
{
    public class Etudiants
    {
        public int Id { get; set; }
        public string Matricule { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }


        // Propriété de navigation 
        public ICollection<Inscription> Inscriptions { get; set; } = new List<Inscription>();
    }
}
