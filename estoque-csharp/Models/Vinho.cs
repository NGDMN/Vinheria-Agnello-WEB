using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Vinheria.Estoque.Models;

/// <summary>
/// Vinho do estoque (tabela TB_Vinho do Azure SQL).
/// As validações repetem as constraints CHECK e os tamanhos de coluna do ddl_agnello.sql,
/// para o usuário ver o erro no formulário antes de o banco recusar.
/// </summary>
public class Vinho
{
    public long Id { get; set; }

    [Required(ErrorMessage = "Informe o nome.")]
    [StringLength(120, ErrorMessage = "O nome pode ter no máximo {1} caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Display(Name = "Tipo")]
    [Range(1, int.MaxValue, ErrorMessage = "Selecione o tipo.")]
    public int IdTipo { get; set; }

    [ValidateNever]
    public TipoVinho? Tipo { get; set; }

    [Required(ErrorMessage = "Informe a uva.")]
    [StringLength(150, ErrorMessage = "A uva pode ter no máximo {1} caracteres.")]
    public string Uva { get; set; } = string.Empty;

    [Display(Name = "País")]
    [Required(ErrorMessage = "Informe o país.")]
    [StringLength(60, ErrorMessage = "O país pode ter no máximo {1} caracteres.")]
    public string Pais { get; set; } = string.Empty;

    [Display(Name = "Região")]
    [StringLength(60, ErrorMessage = "A região pode ter no máximo {1} caracteres.")]
    public string? Regiao { get; set; }

    // CHECK chk_Vinho_Safra: NULL ou entre 1900 e 2100 (coluna SMALLINT)
    [Range(1900, 2100, ErrorMessage = "A safra deve estar entre {1} e {2}.")]
    public short? Safra { get; set; }

    // CHECK chk_Vinho_Teor: entre 0 e 25 (coluna DECIMAL(4,1))
    [Display(Name = "Teor alcoólico (%)")]
    [Range(0.0, 25.0, ErrorMessage = "O teor alcoólico deve estar entre {1} e {2}.")]
    public decimal TeorAlcoolico { get; set; }

    // CHECK chk_Vinho_Volume: maior que 0
    [Display(Name = "Volume (ml)")]
    [Range(1, int.MaxValue, ErrorMessage = "O volume deve ser maior que 0.")]
    public int VolumeMl { get; set; }

    // CHECK chk_Vinho_Preco: maior ou igual a 0 (coluna DECIMAL(10,2))
    [Display(Name = "Preço (R$)")]
    [Range(0.0, 99999999.99, ErrorMessage = "O preço deve ser maior ou igual a 0.")]
    public decimal Preco { get; set; }

    // CHECK chk_Vinho_Estoque: maior ou igual a 0
    [Range(0, int.MaxValue, ErrorMessage = "O estoque deve ser maior ou igual a 0.")]
    public int Estoque { get; set; }

    [Display(Name = "Características")]
    [StringLength(200, ErrorMessage = "As características podem ter no máximo {1} caracteres.")]
    public string? Caracteristicas { get; set; }

    [Display(Name = "Descrição")]
    [StringLength(1000, ErrorMessage = "A descrição pode ter no máximo {1} caracteres.")]
    public string? Descricao { get; set; }

    // O site em Java usa este valor no atributo src da imagem: só aceita um arquivo
    // dentro de img/vinhos/, sem aspas, espaços ou outros caracteres que quebrem o HTML.
    [Display(Name = "Imagem (caminho)")]
    [StringLength(300, ErrorMessage = "O caminho pode ter no máximo {1} caracteres.")]
    [RegularExpression(@"^img/vinhos/[A-Za-z0-9_-]+\.(jpe?g|png|webp)$",
        ErrorMessage = "Use o formato img/vinhos/arquivo.jpeg (extensões aceitas: jpg, jpeg, png ou webp).")]
    public string? ImagemUrl { get; set; }

    // Soft delete: false = vinho "excluído" (some das telas, mas continua na tabela).
    public bool Ativo { get; set; } = true;

    // Só leitura, sem setter: o EF não mapeia para coluna.
    public bool Esgotado => Estoque <= 0;
}
