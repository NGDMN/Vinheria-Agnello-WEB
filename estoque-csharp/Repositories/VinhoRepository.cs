using Microsoft.EntityFrameworkCore;
using Vinheria.Estoque.Data;
using Vinheria.Estoque.Models;

namespace Vinheria.Estoque.Repositories;

/// <summary>
/// Persistência do estoque no Azure SQL (TB_Vinho) via EF Core.
/// O usuário do banco só tem SELECT/INSERT/UPDATE: por isso a exclusão é lógica (ativo = 0).
/// </summary>
public class VinhoRepository : IVinhoRepository
{
    private readonly EstoqueContext _contexto;

    public VinhoRepository(EstoqueContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Vinho>> ListarAsync()
    {
        return await _contexto.Vinhos
            .AsNoTracking()
            .Include(v => v.Tipo)
            .Where(v => v.Ativo)
            .OrderBy(v => v.IdTipo)
            .ThenBy(v => v.Nome)
            .ToListAsync();
    }

    public async Task<Vinho?> BuscarPorIdAsync(long id)
    {
        return await _contexto.Vinhos
            .Include(v => v.Tipo)
            .FirstOrDefaultAsync(v => v.Id == id && v.Ativo);
    }

    public async Task<IReadOnlyList<TipoVinho>> ListarTiposAsync()
    {
        return await _contexto.Tipos
            .AsNoTracking()
            .OrderBy(t => t.Id)
            .ToListAsync();
    }

    public async Task<Vinho> CadastrarAsync(Vinho vinho)
    {
        vinho.Ativo = true;
        _contexto.Vinhos.Add(vinho);
        await _contexto.SaveChangesAsync();
        return vinho;
    }

    public async Task AtualizarAsync(Vinho vinho)
    {
        await _contexto.SaveChangesAsync();
    }

    public async Task<bool> ExcluirAsync(long id)
    {
        var linhasAfetadas = await _contexto.Vinhos
            .Where(v => v.Id == id && v.Ativo)
            .ExecuteUpdateAsync(s => s.SetProperty(v => v.Ativo, false));

        return linhasAfetadas > 0;
    }
}
