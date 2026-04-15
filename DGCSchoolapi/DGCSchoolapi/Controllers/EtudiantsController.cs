using DGCSchoolapi.DataAccesses;
using DGCSchoolapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


namespace DGCSchoolapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EtudiantsController : ControllerBase
    {
        private readonly EtudiantsRepository _repo;
             
        public EtudiantsController(IConfiguration config)
        {
            // Récupère la clé "DefaultConnection" dans appsettings.json
            _repo = new EtudiantsRepository(config.GetConnectionString("DefaultConnection"));
        }

        // --- LIRE TOUT ---
        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                return Ok(_repo.GetAll());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur de connexion à la base", error = ex.Message });
            }
        }

        // --- AJOUTER ---
        [HttpPost]
        public IActionResult Post([FromBody] Etudiants etudiant)
        {
            // Validation : l'objet ne doit pas être null
            if (etudiant == null)
            {
                return BadRequest(new { message = "Données invalides : l'étudiant est vide." });
            }

            try
            {
                _repo.Add(etudiant);
                // Retourne un objet JSON propre
                return StatusCode(201, new { message = "Étudiant ajouté avec succès" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Échec de l'insertion", error = ex.Message });
            }
        }

        // --- Modification --- 

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Etudiants etudiantModifie)
        {
            // On vérifie si ça ne correspond pas
            if (id != etudiantModifie.Id)
            {
                return BadRequest(new { message = "L'ID de l'URL ne correspond pas à l'ID de l'étudiant." });
            }

            try
            {
                _repo.Put(id, etudiantModifie);
                return Ok(new { message = "Information modifiée avec succès" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne", error = ex.Message });
            }
        }

        // --- Suppression --- 

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) 
        {
           
            try
            {
                _repo.Delete(id);
                return Ok("Etudiant supprimer !");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "L'id ne figure pas dans la base de donnée");
            }
        }



    }
}
