using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace prognoza1.Models
{
    public class prognoza
    {
        public string Mesto { get;set;  }
        public string NazivMesta { get;set;  }
        public int MinTemperatura { get;set;  }
        public int MaxTemperatura { get;set;  }
        public string Vreme { get;set;  }
    }
}
