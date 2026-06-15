
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Projeto1_IF.Models;

public class TbProfissionalsController : Controller
{
    private readonly db_IFContext _context;

    public TbProfissionalsController(db_IFContext context)
    {
        _context = context;
    }

    // GET: TBPROFISSIONALS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.TbProfissionals.ToListAsync());
    }

    // GET: TBPROFISSIONALS/Details/5
    public async Task<IActionResult> Details(int? idprofissional)
    {
        if (idprofissional == null)
        {
            return NotFound();
        }

        var tbprofissional = await _context.TbProfissionals
            .FirstOrDefaultAsync(m => m.IdProfissional == idprofissional);
        if (tbprofissional == null)
        {
            return NotFound();
        }

        return View(tbprofissional);
    }

    // GET: TBPROFISSIONALS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: TBPROFISSIONALS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("IdTipoProfissional,IdContrato,IdTipoAcesso,IdCidade,IdUser,Nome,Cpf,CrmCrn,Especialidade,Logradouro,Numero,Bairro,Cep,Cidade,Estado,Ddd1,Ddd2,Telefone1,Telefone2,Salario,IdCidadeNavigation,IdContratoNavigationmet,IdTipoAcessoNavigation,TbHoraPacienteProfissionals,TbMedicoPacientes,TbPergunta,TbReceitaAlimentarPadraos,TbReceitaMedicaPadraos")] TbProfissional tbprofissional)
    {
        if (ModelState.IsValid)
        {
            _context.Add(tbprofissional);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(tbprofissional);
    }

    // GET: TBPROFISSIONALS/Edit/5
    public async Task<IActionResult> Edit(int? idprofissional)
    {
        if (idprofissional == null)
        {
            return NotFound();
        }

        var tbprofissional = await _context.TbProfissionals.FindAsync(idprofissional);
        if (tbprofissional == null)
        {
            return NotFound();
        }
        return View(tbprofissional);
    }

    // POST: TBPROFISSIONALS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? idprofissional, [Bind("IdProfissional,IdTipoProfissional,IdContrato,IdTipoAcesso,IdCidade,IdUser,Nome,Cpf,CrmCrn,Especialidade,Logradouro,Numero,Bairro,Cep,Cidade,Estado,Ddd1,Ddd2,Telefone1,Telefone2,Salario,IdCidadeNavigation,IdContratoNavigation,IdTipoAcessoNavigation,TbHoraPacienteProfissionals,TbMedicoPacientes,TbPergunta,TbReceitaAlimentarPadraos,TbReceitaMedicaPadraos")] TbProfissional tbprofissional)
    {
        if (idprofissional != tbprofissional.IdProfissional)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(tbprofissional);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TbProfissionalExists(tbprofissional.IdProfissional))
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
        return View(tbprofissional);
    }

    // GET: TBPROFISSIONALS/Delete/5
    public async Task<IActionResult> Delete(int? idprofissional)
    {
        if (idprofissional == null)
        {
            return NotFound();
        }

        var tbprofissional = await _context.TbProfissionals
            .FirstOrDefaultAsync(m => m.IdProfissional == idprofissional);
        if (tbprofissional == null)
        {
            return NotFound();
        }

        return View(tbprofissional);
    }

    // POST: TBPROFISSIONALS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? idprofissional)
    {
        var tbprofissional = await _context.TbProfissionals.FindAsync(idprofissional);
        if (tbprofissional != null)
        {
            _context.TbProfissionals.Remove(tbprofissional);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool TbProfissionalExists(int? idprofissional)
    {
        return _context.TbProfissionals.Any(e => e.IdProfissional == idprofissional);
    }
}
