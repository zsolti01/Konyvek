using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace Konyvek
{
    public class KonyvLista
    {
        public List<Konyv> konyvek { get; set; }
    }

    public class Kiado
    {
        public string nev { get; set; }
        public int kiadas_ev { get; set; }
        public string orszag { get; set; }

        public Kiado() { }

        public Kiado(string nev, int kiadas_ev, string orszag)
        {
            this.nev = nev;
            this.kiadas_ev = kiadas_ev;
            this.orszag = orszag;
        }

        public override string ToString()
        {
            return nev + " " + kiadas_ev + " " + orszag;
        }
    }

    public class Konyv
    {
        [JsonIgnore]
        public string SzerzokSzoveg => szerzok != null ? string.Join(", ", szerzok) : "";

        [JsonIgnore]
        public string KategoriakSzoveg => kategoriak != null ? string.Join(", ", kategoriak) : "";

        public string cim { get; set; }
        public string[] szerzok { get; set; }
        public Kiado kiado { get; set; }
        public int oldalszam { get; set; }
        public string[] kategoriak { get; set; }
        public int ar { get; set; }
        public bool elkeszult { get; set; }

        public Konyv() { }

        public Konyv(string cim, string[] szerzok, Kiado kiado, int oldalszam, string[] kategoriak, int ar, bool elkeszult)
        {
            this.cim = cim;
            this.szerzok = szerzok;
            this.kiado = kiado;
            this.oldalszam = oldalszam;
            this.kategoriak = kategoriak;
            this.ar = ar;
            this.elkeszult = elkeszult;
        }
    }
}
