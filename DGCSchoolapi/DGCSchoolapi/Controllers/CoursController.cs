using DGCSchoolapi.DataAccesses;
using DGCSchoolapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DGCSchoolapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursController : Controller
    {

        private readonly CoursRepository _repo;

        public CoursController(IConfiguration config)
        {
            // Récupère la clé "DefaultConnection" dans appsettings.json
            _repo = new CoursRepository(config.GetConnectionString("DefaultConnection"));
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
        public IActionResult Post([FromBody] Cours cours)
        {
            // Validation : l'objet ne doit pas être null
            if (cours == null)
            {
                return BadRequest(new { message = "Données invalides : le cours est vide." });
            }

            try
            {
                _repo.Add(cours);
                // Retourne un objet JSON propre
                return StatusCode(201, new { message = "cours ajouté avec succès" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Échec de l'insertion", error = ex.Message });
            }
        }

        // --- Modification ---
        [HttpPut("{id}/{pid}")] // Assure-toi d'avoir les deux dans la route
        public IActionResult Put(int id, int pid, [FromBody] Cours coursModifie)
        {
            // ... tes vérifications ...

            try
            {
                // CORRECTION : On passe les 3 arguments demandés par le Repo
                _repo.Put(id, pid, coursModifie);

                return Ok(new { message = "Cours modifié avec succès" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur", error = ex.Message });
            }
        }

        // --- Suppression --- 
        [HttpDelete("{Id}/{ProfesseurId}")]
        public IActionResult Delete(int id, int pid)
        {

            try
            {
                _repo.Delete(id, pid);
                return Ok("cours supprimer !");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "L'id ne figure pas dans la base de donnée");
            }
        }


    }
}
