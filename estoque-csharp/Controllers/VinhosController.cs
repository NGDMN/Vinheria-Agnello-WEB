using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Vinheria.Estoque.Models;
using Vinheria.Estoque.Repositories;

namespace Vinheria.Estoque.Controllers;

public class VinhosController : Controller
{
    // Lista branca de campos aceitos dos formulários (proteção contra overposting):
    // Id e Ativo nunca vêm do formulário.
    private const string CamposEditaveis =
        "Nome,IdTipo,Uva,Pais,Regiao,Safra,TeorAlcoolico,VolumeMl,Preco,Estoque,Caracteristicas,Descricao,ImagemUrl";

    private readonly IVinhoRepository _repositorio;

    public VinhosController(IVinhoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    // GET /Vinhos
    public async Task<IActionResult> Index()
    {
        return View(await _repositorio.ListarAsync());
    }

    // GET /Vinhos/Details/5
    public async Task<IActionResult> Details(long id)
    {
        var vinho = await _repositorio.BuscarPorIdAsync(id);
        if (vinho is null)
        {
            return NotFound();
        }

        return View(vinho);
    }

    // GET /Vinhos/Create
    public async Task<IActionResult> Create()
    {
        await CarregarTiposAsync();
        return View(new Vinho());
    }

    // POST /Vinhos/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind(CamposEditaveis)] Vinho vinho)
    {
        if (!ModelState.IsValid)
        {
            await CarregarTiposAsync();
            return View(vinho);
        }

        await _repositorio.CadastrarAsync(vinho);
        TempData["Mensagem"] = $"Vinho \"{vinho.Nome}\" cadastrado.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Vinhos/Edit/5
    public async Task<IActionResult> Edit(long id)
    {
        var vinho = await _repositorio.BuscarPorIdAsync(id);
        if (vinho is null)
        {
            return NotFound();
        }

        await CarregarTiposAsync();
        return View(vinho);
    }

    // POST /Vinhos/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, [Bind(CamposEditaveis)] Vinho formulario)
    {
        var vinho = await _repositorio.BuscarPorIdAsync(id);
        if (vinho is null)
        {
            return NotFound();
        }

        if (!ModelState.IsValid)
        {
            formulario.Id = id;
            await CarregarTiposAsync();
            return View(formulario);
        }

        vinho.Nome = formulario.Nome;
        vinho.IdTipo = formulario.IdTipo;
        vinho.Uva = formulario.Uva;
        vinho.Pais = formulario.Pais;
        vinho.Regiao = formulario.Regiao;
        vinho.Safra = formulario.Safra;
        vinho.TeorAlcoolico = formulario.TeorAlcoolico;
        vinho.VolumeMl = formulario.VolumeMl;
        vinho.Preco = formulario.Preco;
        vinho.Estoque = formulario.Estoque;
        vinho.Caracteristicas = formulario.Caracteristicas;
        vinho.Descricao = formulario.Descricao;
        vinho.ImagemUrl = formulario.ImagemUrl;

        await _repositorio.AtualizarAsync(vinho);
        TempData["Mensagem"] = $"Vinho \"{vinho.Nome}\" atualizado.";
        return RedirectToAction(nameof(Index));
    }

    // GET /Vinhos/Delete/5 (tela de confirmação)
    public async Task<IActionResult> Delete(long id)
    {
        var vinho = await _repositorio.BuscarPorIdAsync(id);
        if (vinho is null)
        {
            return NotFound();
        }

        return View(vinho);
    }

    // POST /Vinhos/Delete/5 (soft delete)
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmado(long id)
    {
        if (!await _repositorio.ExcluirAsync(id))
        {
            return NotFound();
        }

        TempData["Mensagem"] = "Vinho excluído do estoque.";
        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Erro()
    {
        return View(new ErroViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private async Task CarregarTiposAsync()
    {
        var tipos = await _repositorio.ListarTiposAsync();
        ViewBag.Tipos = new SelectList(tipos, nameof(TipoVinho.Id), nameof(TipoVinho.Nome));
    }
}
