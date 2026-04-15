namespace DGCSchoolapi.Models
{
    public class Professeurs
    {
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Matiere { get; set; }

        //
        public ICollection<Cours> Cours { get; set; } = new List<Cours>();
    }
}
