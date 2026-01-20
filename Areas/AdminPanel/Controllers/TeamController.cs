using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SafeCamAdminPanel.Areas.AdminPanel.ViewModel;
using SafeCamAdminPanel.Data;
using SafeCamAdminPanel.Models;

namespace SafeCamAdminPanel.Areas.AdminPanel.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("AdminPanel")]
    public class TeamController : Controller
    {
        private SafeDbContextcs _context { get; }
        public TeamController(SafeDbContextcs context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.Teams.Where(p => !p.IsDeleted));
        }
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Team team = new Team
            {
                Name = vm.name,
                Specality = vm.specality,
                IsDeleted = false

            };

            if (team == null)
            {
                return NotFound();
            }

            if (vm.ImageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.ImageFile.FileName);
                string filepath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", fileName);
                using (FileStream stream = new FileStream(filepath, FileMode.Create))
                {
                    await vm.ImageFile.CopyToAsync(stream);
                }

                team.ImageURL = fileName;
            }
            _context.Teams.Add(team);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public IActionResult Update(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }

            Team? team = _context.Teams.Where(p => !p.IsDeleted).FirstOrDefault(i => i.Id == id);
            if (team == null)
            {
                return NotFound();
            }

            UpdateVM vm = new UpdateVM
            {
                name = team.Name,
                specality = team.Specality,
                id_ = team.Id,


            };
            return View(vm);

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UpdateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Team? team = _context.Teams.Where(p => !p.IsDeleted).FirstOrDefault(i => i.Id == vm.id_);
            if (team == null)
            {
                return NotFound();
            }
            team.Name = vm.name;
            team.Specality = vm.specality;

            if (vm.ImageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.ImageFile.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "img", fileName);
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.ImageFile.CopyToAsync(stream);
                }

                team.ImageURL = fileName;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            Team? team = _context.Teams.Where(p => !p.IsDeleted).FirstOrDefault(p => p.Id == id);
            if (team == null)
            {
                return NotFound();
            }

            team.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
