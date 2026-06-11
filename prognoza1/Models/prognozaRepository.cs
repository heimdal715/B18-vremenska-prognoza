using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml.Linq;
using System.IO;

namespace prognoza1.Models
{
    public class prognozaRepository
    {
        public static List<prognoza> UcitajPrognoze()
        {
            //string putanja = HttpContext.Current.Server.MapPath("~/App_Data/podaci.xml"); AKO OVO DOLE NE RADI ONDA OVO TREBA
            string putanja = Path.Combine(Directory.GetCurrentDirectory(), "App_Data", "podaci.xml");
            XDocument dokument= XDocument.Load(putanja);

            var prognoze = dokument.Descendants("Prognoza").Select(p => new prognoza()
            {
                Mesto = p.Element("Mesto").Value,
                NazivMesta = p.Element("NazivMesta").Value,
                MinTemperatura=int.Parse(p.Element("MinTemperatura").Value),
                MaxTemperatura=int.Parse(p.Element("MaxTemperatura").Value),
                Vreme=p.Element("Vreme").Value
            }).ToList();
            return prognoze;
        }
    }
}
