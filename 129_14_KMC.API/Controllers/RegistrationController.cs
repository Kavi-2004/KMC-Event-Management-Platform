using System;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Description;
using System.Data.Entity;
using System.Linq;
using _129_14_KMC.API.Models;

namespace _129_14_KMC.API.Controllers
{
    [RoutePrefix("api/registration")]
    public class RegistrationController : ApiController
    {
        private EventDBContext db = new EventDBContext();

        [HttpPost]
        [ResponseType(typeof(Registration))]
        public async Task<IHttpActionResult> PostRegistration(Registration registration)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                if (string.IsNullOrEmpty(registration.ParticipantPhone) || registration.ParticipantPhone.Length != 10)
                {
                    return BadRequest("Phone number must be exactly 10 digits.");
                }

                bool isAlreadyRegistered = await db.Registrations.AnyAsync(r =>
                    r.EventID == registration.EventID &&
                    r.ParticipantEmail.ToLower() == registration.ParticipantEmail.ToLower());

                if (isAlreadyRegistered)
                {
                    return BadRequest("You have already registered for this event with this email address.");
                }


                var eventExists = await db.Events.FindAsync(registration.EventID);
                if (eventExists == null)
                {
                    return BadRequest("The selected Event does not exist.");
                }

                registration.RegDate = DateTime.Now;

                db.Registrations.Add(registration);
                await db.SaveChangesAsync();

                return Ok(new
                {
                    Message = "Registration Successful!",
                    RegistrationID = registration.RegID,
                    Participant = registration.ParticipantName
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        [HttpGet]
        [Route("count/{eventId}")]
        public async Task<IHttpActionResult> GetRegistrationCount(int eventId)
        {
            try
            {
 
                var count = await db.Registrations.CountAsync(r => r.EventID == eventId);

                return Ok(new
                {
                    EventID = eventId,
                    CurrentCount = count
                });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}