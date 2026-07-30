using GMS.Business.Common;
using GMS.Business.Entites;
using GMS.Business.Validation.Person;
using GMS.DataAccess.DTOs.Person;
using GMS.DataAccess.Global.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GMS.API.Controllers
{
    [Route("api/PersonAPI")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        [HttpGet("GetAll", Name = "GetAllPersons")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<PersonDTO>>> GetAllPersons()
        {
            var persons = await Person.GetAllPersons();

            if (persons.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(persons);
        }

        [HttpGet("GetById/{id}", Name = "GetPersonById")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PersonDTO>> GetPersonById(int id)
        {
            var validation = await PersonValidation.ValidateGetPersonAsync(id);
            
            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var person = await Person.Find(id);

            return Ok(person!.PDTO);
        }

        [HttpGet("GetPage", Name = "GetPersonsPage")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetPersonsPage([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var (items, totalCount) = await Person.GetPersonsPage(pageNumber, pageSize);

            if (items.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(new { items, totalCount });
        }

        [HttpGet("Search/{value}", Name = "SearchPersons")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<List<PersonDTO>>> SearchPersons(string value)
        {
            var persons = await Person.Search(value);

            if (persons.Count == 0)
                return NotFound(Messages.NotFound);

            return Ok(persons);
        }

        [HttpPost("Add", Name = "AddPerson")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PersonDTO>> AddPerson([FromBody] AddPersonDTO dto)
        {
            var personDTO = new PersonDTO(
                0, dto.FirstName, dto.LastName, dto.PhoneNumber,
                dto.Email, dto.NationalID, dto.DateOfBirth, dto.Gender, dto.PicturePath
            );

            var validation = await PersonValidation.ValidateAddPersonAsync(personDTO);

            if (!validation.Success)
                return BadRequest(validation.Message);

            var person = new Person(personDTO);

            var result = await person.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return CreatedAtRoute("GetPersonById", new { id = person.PersonID }, person.PDTO);
        }

        [HttpPut("Update", Name = "UpdatePerson")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PersonDTO>> UpdatePerson([FromBody] UpdatePersonDTO dto)
        {
            var personDTO = new PersonDTO(
                dto.PersonID, dto.FirstName, dto.LastName, dto.PhoneNumber,
                dto.Email, dto.NationalID, dto.DateOfBirth, dto.Gender, dto.PicturePath
            );

            var validation = await PersonValidation.ValidateUpdatePersonAsync(personDTO);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var person = new Person(personDTO, enMode.Update);

            var result = await person.Save();

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(person.PDTO);
        }

        [HttpDelete("Delete/{id}", Name = "DeletePerson")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeletePerson(int id)
        {
            var validation = await PersonValidation.ValidateDeletePersonAsync(id);

            if (!validation.Success)
            {
                if (validation.Message.Contains("not found"))
                    return NotFound(validation.Message);

                return BadRequest(validation.Message);
            }

            var result = await Person.Delete(id);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }
    }
}
