using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Picklr.Models;

namespace Picklr.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProgramController : Controller
    {
        private PicklrContext context;

        public ProgramController(PicklrContext ctx)
        {
            context = ctx;
        }

        // GET /Admin/Program/List
        public IActionResult List()
        {
            var programs = context.Programs.Include(p => p.Club).OrderBy(p => p.Name).ToList();
            return View(programs);
        }

        // GET /Admin/Program/AddEdit        — blank form (Add)
        // GET /Admin/Program/AddEdit/2      — loads existing record (Edit)
        [HttpGet]
        public IActionResult AddEdit(int? id)
        {
            var program = (id == null)
                ? new PicklrProgram()
                : context.Programs.Find(id) ?? new PicklrProgram();

            ViewBag.Action = (id == null) ? "Add" : "Edit";
            ViewBag.Clubs = context.Clubs.OrderBy(c => c.Name).ToList();
            return View(program);
        }

        [HttpPost]
        public IActionResult AddEdit(PicklrProgram program, string[] days)
        {
            program.AvailableDays = string.Join(",", days ?? Array.Empty<string>());

            // Server-side duplicate check — this runs even when JavaScript is
            // disabled, so the [Remote] client-side check is backed up by the
            // server. Without this, a duplicate name could be saved with JS off.
            var duplicate = context.Programs
                .Any(p => p.Name == program.Name && p.ProgramID != program.ProgramID);
            if (duplicate)
                ModelState.AddModelError("Name", "This program name already exists.");

            if (ModelState.IsValid)
            {
                if (program.ProgramID == 0)
                    context.Programs.Add(program);
                else
                    context.Programs.Update(program);

                context.SaveChanges();
                TempData["message"] = $"'{program.Name}' was saved successfully.";
                return RedirectToAction("List"); // PRG
            }

            // Validation failed — reload dropdown data and redisplay the form
            ViewBag.Action = (program.ProgramID == 0) ? "Add" : "Edit";
            ViewBag.Clubs = context.Clubs.OrderBy(c => c.Name).ToList();
            return View(program);
        }

        // Remote validation: checks whether the program name already exists.
        // Called via AJAX by the [Remote] attribute on PicklrProgram.Name.
        [AcceptVerbs("GET", "POST")]
        public IActionResult CheckProgramName(string name, int? programId)
        {
            var exists = context.Programs
                .Any(p => p.Name == name && p.ProgramID != programId);

            return Json(!exists);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var program = context.Programs.Find(id) ?? new PicklrProgram();
            return View(program);
        }

        [HttpPost]
        public IActionResult Delete(PicklrProgram program)
        {
            context.Programs.Remove(program);
            context.SaveChanges();
            TempData["message"] = $"'{program.Name}' was deleted.";
            return RedirectToAction("List"); // PRG
        }
    }
}