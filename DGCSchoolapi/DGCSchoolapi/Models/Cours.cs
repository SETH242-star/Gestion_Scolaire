namespace DGCSchoolapi.Models
{
    public class Cours
    {
        public int Id { get; set; }
        public string Titre { get; set; }
        public int? ProfesseurId { get; set; }

        // Propriété de navigation 
        public Professeurs Professeurs { get; set; }

        public ICollection<Inscription> Inscriptions { get; set; }
    }
}
