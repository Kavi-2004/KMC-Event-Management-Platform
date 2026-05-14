using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using _129_14_KMC.Client.Services;
using _129_14_KMC.API.Models;

namespace _129_14_KMC.Client.Controllers
{
    public class EventsController : Controller
    {
        private readonly EventService _eventService = new EventService();
        private readonly string _apiBaseUrl = "https://localhost:44354";

        public async Task<ActionResult> Index(string search, string category)
        {
            try
            {
                var events = await _eventService.GetAllEventsAsync();
                if (events == null) events = new List<Event>();

                if (!string.IsNullOrEmpty(search))
                    events = events.Where(e => e.Title.ToLower().Contains(search.ToLower())).ToList();

                if (!string.IsNullOrEmpty(category))
                    events = events.Where(e => e.Category != null && e.Category.CategoryName == category).ToList();

                return View(events);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "API Connection Error: " + ex.Message;
                return View(new List<Event>());
            }
        }

        public async Task<ActionResult> View(string search, string category)
        {
            try
            {
                ViewBag.ApiBaseUrl = _apiBaseUrl;
                var categories = await _eventService.GetAllCategoriesAsync();
                ViewBag.CategoryList = categories ?? new List<Category>();

                var eventsList = await _eventService.GetAllEventsAsync();
                if (eventsList == null) eventsList = new List<Event>();

                Dictionary<int, int> eventCounts = new Dictionary<int, int>();
                foreach (var ev in eventsList)
                {
                    int count = await _eventService.GetRegistrationCountAsync(ev.EventID);
                    eventCounts.Add(ev.EventID, count);
                }
                ViewBag.EventCounts = eventCounts;

                if (!string.IsNullOrEmpty(search))
                    eventsList = eventsList.Where(e => e.Title.ToLower().Contains(search.ToLower())).ToList();

                if (!string.IsNullOrEmpty(category))
                    eventsList = eventsList.Where(e => e.Category != null && e.Category.CategoryName == category).ToList();

                return View(eventsList);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                return View(new List<Event>());
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetCount(int id)
        {
            try
            {
                int count = await _eventService.GetRegistrationCountAsync(id);
                return Json(new { count = count }, JsonRequestBehavior.AllowGet);
            }
            catch
            {
                return Json(new { count = 0 }, JsonRequestBehavior.AllowGet);
            }
        }

        public async Task<ActionResult> Create()
        {
            var categories = await _eventService.GetAllCategoriesAsync();
            ViewBag.CategoryID = new SelectList(categories ?? new List<Category>(), "CategoryID", "CategoryName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Event evnt, HttpPostedFileBase posterFile)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    if (!string.IsNullOrWhiteSpace(evnt.SecretKey))
                    {
                        evnt.SecretKey = HashSecretKey(evnt.SecretKey.Trim());
                    }

                    if (posterFile != null && posterFile.ContentLength > 0)
                    {
                        string folderPath = Server.MapPath("~/Uploads/");
                        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                        string fileName = Path.GetFileNameWithoutExtension(posterFile.FileName);
                        string extension = Path.GetExtension(posterFile.FileName);
                        string newFileName = fileName + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + extension;

                        posterFile.SaveAs(Path.Combine(folderPath, newFileName));
                        evnt.PosterPath = "/Uploads/" + newFileName;
                    }

                    if (await _eventService.CreateEventAsync(evnt))
                        return Json(new { success = true });

                    return Json(new { success = false, message = "Could not save the event via service." });
                }
                return Json(new { success = false, message = "Please check all required fields." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }

        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null) return RedirectToAction("View");

            try
            {
                var evnt = await _eventService.GetEventByIdAsync(id.Value);
                if (evnt == null) return HttpNotFound();

                var categories = await _eventService.GetAllCategoriesAsync();
                ViewBag.CategoryID = new SelectList(categories ?? new List<Category>(), "CategoryID", "CategoryName", evnt.CategoryID);

                return View(evnt);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading event: " + ex.Message;
                return RedirectToAction("View");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Event evnt, HttpPostedFileBase posterFile, string VerificationKey)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(VerificationKey))
                {
                    return Json(new { success = false, message = "Authorization failed! Secret Key is required." });
                }

                var existingEvent = await _eventService.GetEventByIdAsync(evnt.EventID);
                if (existingEvent == null) return Json(new { success = false, message = "Event not found." });

                string hashedInputKey = HashSecretKey(VerificationKey.Trim());
                if (existingEvent.SecretKey != hashedInputKey)
                {
                    return Json(new { success = false, message = "Invalid Secret Key! Authorization failed." });
                }

                evnt.SecretKey = existingEvent.SecretKey;
                evnt.OrganizerName = existingEvent.OrganizerName;

                ModelState.Remove("SecretKey");

                if (ModelState.IsValid)
                {
                    if (posterFile != null && posterFile.ContentLength > 0)
                    {
                        string folderPath = Server.MapPath("~/Uploads/");
                        if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

                        string fileName = Path.GetFileNameWithoutExtension(posterFile.FileName);
                        string extension = Path.GetExtension(posterFile.FileName);
                        string newFileName = fileName + "_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + extension;
                        posterFile.SaveAs(Path.Combine(folderPath, newFileName));
                        evnt.PosterPath = "/Uploads/" + newFileName;
                    }
                    else
                    {
                        evnt.PosterPath = existingEvent.PosterPath;
                    }

                    if (await _eventService.UpdateEventAsync(evnt.EventID, evnt))
                        return Json(new { success = true });

                    return Json(new { success = false, message = "Database update failed." });
                }

                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                return Json(new { success = false, message = "Validation failed: " + string.Join(", ", errors) });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Internal Error: " + ex.Message });
            }
        }

        private string HashSecretKey(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;

            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(key));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes) builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }

        public async Task<ActionResult> Register(int id)
        {
            var evnt = await _eventService.GetEventByIdAsync(id);
            if (evnt == null) return HttpNotFound();
            return View(evnt);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(Registration reg)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Json(new { success = false, message = "Please fill all required fields correctly." });
                }

                bool isSuccess = await _eventService.RegisterForEventAsync(reg);

                if (isSuccess)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "Registration failed. You might have already registered or provided invalid data." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var evnt = await _eventService.GetEventByIdAsync(id);
                if (evnt == null) return HttpNotFound();
                return View(evnt);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error: " + ex.Message;
                return RedirectToAction("View");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int EventID, string inputKey)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(inputKey))
                    return Json(new { success = false, message = "Secret Key is required." });

                var existingEvent = await _eventService.GetEventByIdAsync(EventID);
                if (existingEvent == null) return Json(new { success = false, message = "Event not found." });

                string hashedInputKey = HashSecretKey(inputKey.Trim());
                if (existingEvent.SecretKey != hashedInputKey)
                    return Json(new { success = false, message = "Invalid Secret Key!" });

                if (await _eventService.DeleteEventAsync(EventID))
                    return Json(new { success = true });

                return Json(new { success = false, message = "Database error." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Internal Error: " + ex.Message });
            }
        }
    }
}