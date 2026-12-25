namespace gamabelmvc.Models.PRS;

public class PuantajIsciKayitModel
{
    public string PersonelId { get; set; } = "";
    public int Yil { get; set; }
    public int Ay { get; set; }
    public int Gun { get; set; }
    public string BaslangicSaati { get; set; } = "";
    public string BitisSaati { get; set; } = "";
    public string? Aciklama { get; set; }
}
