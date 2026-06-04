namespace ServisTakip.Domain.Dtos;
// bu dto durum değiştirirken Swaggerdan body göndermek için kullanılacak.
public class StatusChangeRequest
{
    public int NewStatusId { get; set; }
    public int ChangedByUserId { get; set; }
    public string? Note { get; set; }
}