namespace Eczane_Yönetim_Uygulaması
{
    public class ReceteIlac
    {
        public int IlacID { get; set; }
        public int ReceteDetayID { get; set; }

        public string IlacKodu { get; set; }
        public string IlacAdi { get; set; }

        public int Miktar { get; set; }

        public string KullanimTalimatı { get; set; }
        public string KullanimSuresi { get; set; }
        public string TeslimDurumu { get; set; }
    }
}