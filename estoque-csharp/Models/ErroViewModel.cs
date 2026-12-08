namespace Vinheria.Estoque.Models;

public class ErroViewModel
{
    public string? RequestId { get; set; }

    public bool MostrarRequestId => !string.IsNullOrEmpty(RequestId);
}
