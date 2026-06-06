
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaMatriculas.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

public class MatriculasController : Controller
{
    private readonly SistemaMatriculasContext _context;

    public MatriculasController(SistemaMatriculasContext context)
    {
        _context = context;
    }

    // GET: MATRICULAS
    public async Task<IActionResult> Index()
    {
        var sistemaMatriculasContext = _context.Matriculas
            .Include(m => m.Estudiante)
            .Include(m => m.Curso);

        return View(await sistemaMatriculasContext.ToListAsync());
    }

    // GET: Matriculas/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var matricula = await _context.Matriculas
            .Include(m => m.Estudiante)
            .Include(m => m.Curso)
            .FirstOrDefaultAsync(m => m.IdMatricula == id);

        if (matricula == null)
        {
            return NotFound();
        }

        return View(matricula);
    }

    // GET: Matriculas/Create
    public IActionResult Create()
    {
        ViewBag.IdEstudiante = new SelectList(_context.Estudiantes, "IdEstudiante", "Nombre");
        ViewBag.IdCurso = new SelectList(_context.Cursos, "IdCurso", "NombreCurso");

        return View();
    }

    // POST: Matriculas/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdMatricula,Estado,IdEstudiante,IdCurso")] Matricula matricula)
    {
        if (ModelState.IsValid)
        {
            matricula.Fecha = DateTime.Now;

            _context.Add(matricula);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        ViewBag.IdEstudiante = new SelectList(_context.Estudiantes, "IdEstudiante", "Nombre", matricula.IdEstudiante);
        ViewBag.IdCurso = new SelectList(_context.Cursos, "IdCurso", "NombreCurso", matricula.IdCurso);

        return View(matricula);
    }

    // GET: Matriculas/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var matricula = await _context.Matriculas.FindAsync(id);

        if (matricula == null)
        {
            return NotFound();
        }

        ViewBag.IdEstudiante = new SelectList(_context.Estudiantes, "IdEstudiante", "Nombre", matricula.IdEstudiante);
        ViewBag.IdCurso = new SelectList(_context.Cursos, "IdCurso", "NombreCurso", matricula.IdCurso);

        return View(matricula);
    }

    // POST: Matriculas/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("IdMatricula,Fecha,Estado,IdEstudiante,IdCurso")] Matricula matricula)
    {
        if (id != matricula.IdMatricula)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(matricula);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MatriculaExists(matricula.IdMatricula))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToAction(nameof(Index));
        }

        ViewBag.IdEstudiante = new SelectList(_context.Estudiantes, "IdEstudiante", "Nombre", matricula.IdEstudiante);
        ViewBag.IdCurso = new SelectList(_context.Cursos, "IdCurso", "NombreCurso", matricula.IdCurso);

        return View(matricula);
    }

    // GET: Matriculas/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var matricula = await _context.Matriculas
            .Include(m => m.Estudiante)
            .Include(m => m.Curso)
            .FirstOrDefaultAsync(m => m.IdMatricula == id);

        if (matricula == null)
        {
            return NotFound();
        }

        return View(matricula);
    }

    // POST: MATRICULAS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var matricula = await _context.Matriculas.FindAsync(id);

        if (matricula != null)
        {
            _context.Matriculas.Remove(matricula);
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private bool MatriculaExists(int id)
    {
        return _context.Matriculas.Any(e => e.IdMatricula == id);
    }
}
