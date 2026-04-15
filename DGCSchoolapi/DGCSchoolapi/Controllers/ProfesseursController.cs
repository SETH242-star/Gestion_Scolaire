using DGCSchoolapi.DataAccesses;
using DGCSchoolapi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DGCSchoolapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfesseursController : ControllerBase
    {
        private readonly ProfesseursRepository _repo;
        
        public ProfesseursController(IConfiguration config)
        {
            _repo = new ProfesseursRepository(config.GetConnectionString("DefaultConnection"));

        }

        // --- GetALl ---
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


        // --- Ajouter ---
        [HttpPost]
        public IActionResult Post([FromBody] Professeurs prof)
        {
            // Validation : l'objet ne doit pas être null
            if (prof == null)
            {
                return BadRequest(new { message = "Données invalides :le Professeur est vide." });
            }

            try
            {
                _repo.Add(prof);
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
        public IActionResult Put(int id, [FromBody] Professeurs profModifie)
        {
            // On vérifie si ça ne correspond pas
            if (id != profModifie.Id)
            {
                return BadRequest(new { message = "L'ID de l'URL ne correspond pas à l'ID du Professeur." });
            }

            try
            {
                _repo.Put(id, profModifie);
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
                return Ok("Professeurs supprimer !");
            }
            catch (Exception ex)
            {
                return StatusCode(500, "L'id ne figure pas dans la base de donnée");
            }
        }

    }
}
