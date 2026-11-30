namespace Hastane_Uygulamasi
{
    internal static class AktifKullanici
    {
        public static int    Id      { get; private set; }
        public static string TcNo    { get; private set; }
        public static string Ad      { get; private set; }
        public static string Soyad   { get; private set; }
        public static string Rol     { get; private set; }
        public static int    SubeId  { get; private set; }

        public static bool GirisYapilmisMi => Id > 0;

        public static string AdSoyad => $"{Ad} {Soyad}";

        public static void OturumBaslat(int id, string tcNo, string ad, string soyad, string rol, int subeId = 0)
        {
            Id     = id;
            TcNo   = tcNo;
            Ad     = ad;
            Soyad  = soyad;
            Rol    = rol;
            SubeId = subeId;
        }

        public static void OturumKapat()
        {
            Id     = 0;
            TcNo   = null;
            Ad     = null;
            Soyad  = null;
            Rol    = null;
            SubeId = 0;
        }
    }
}
