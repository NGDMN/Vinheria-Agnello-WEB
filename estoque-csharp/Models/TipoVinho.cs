namespace Vinheria.Estoque.Models;

/// <summary>Tipo de vinho (tabela TB_Tipo_Vinho: Tinto, Branco, Rosé, Espumante, Fortificado).</summary>
public class TipoVinho
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;
}
