using DGCSchoolapi.DataAccesses;
using DGCSchoolapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DGCSchoolapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InscriptionController : Controller
    {
        private readonly InscriptionRepository _repo;

        public InscriptionController(IConfiguration config)
        {
            // Récupère la clé "DefaultConnection" dans appsettings.json
            _repo = new InscriptionRepository(config.GetConnectionString("DefaultConnection"));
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
        public IActionResult Post([FromBody] Inscription inscription)
        {
            // Validation : l'objet ne doit pas être null
            if (inscription == null)
            {
                return BadRequest(new { message = "Données invalides : l'inscription est vide." });
            }

            try
            {
                _repo.Add(inscription);
                // Retourne un objet JSON propre
                return StatusCode(201, new { message = "inscription ajouté avec succès" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Échec de l'insertion", error = ex.Message });
            }
        }

        // --- Modification --- 

        [HttpPut("{etudiantId}/{coursId}")]
        public IActionResult Put(int etudiantId, int coursId, [FromBody] Inscription inscriptionModifie)
        {
            if (etudiantId != inscriptionModifie.EtudiantId || coursId != inscriptionModifie.CoursId)
            {
                return BadRequest(new { message = "Les IDs de l'URL ne correspondent pas à l'objet." });
            }

            try
            {
                _repo.Put(inscriptionModifie); // Un seul appel suffit
                return Ok(new { message = "Note mise à jour avec succès" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne", error = ex.Message });
            }
        }

        // --- Suppression --- 
        [HttpDelete("{etudiantId}/{coursId}")]
        public IActionResult Delete(int eid, int cid)
        {

            try
            {
                _repo.Delete(eid, cid);
                return Ok("Inscription supprimer !");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "L'id ne figure pas dans la base de donnée");
            }
        }

    }
}
