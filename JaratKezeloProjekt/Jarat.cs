namespace JaratKezeloProjekt
{
    public class Jarat
    {
        public Jarat(string jaratSzam, string kiIndulas, string celAllomas, DateTime idulas, int keses)
        {
            JaratSzam = jaratSzam;
            KiIndulas = kiIndulas;
            CelAllomas = celAllomas;
            Idulas = idulas;
            Keses = keses;
        }

        public string JaratSzam { get; set; }
        public string KiIndulas { get; set; }
        public string CelAllomas { get; set; }
        public DateTime Idulas { get; set; }
        public int Keses { get; set; }

    }
}
