using Vinheria.Estoque.Models;

namespace Vinheria.Estoque.Repositories;

/// <summary>Contrato de persistência do estoque de vinhos.</summary>
public interface IVinhoRepository
{
    /// <summary>Vinhos ativos, ordenados por tipo e nome.</summary>
    Task<IReadOnlyList<Vinho>> ListarAsync();

    /// <summary>Vinho ativo pelo id, ou null se não existir ou estiver inativo.</summary>
    Task<Vinho?> BuscarPorIdAsync(long id);

    Task<IReadOnlyList<TipoVinho>> ListarTiposAsync();

    Task<Vinho> CadastrarAsync(Vinho vinho);

    /// <summary>Grava as alterações de um vinho obtido por <see cref="BuscarPorIdAsync"/>.</summary>
    Task AtualizarAsync(Vinho vinho);

    /// <summary>Exclusão lógica (soft delete): marca ativo = 0. Retorna false se o vinho não existe ou já está inativo.</summary>
    Task<bool> ExcluirAsync(long id);
}
