using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Timesheet_II.jsonClasses
{
    public class JsonObject
    {
        [JsonProperty("numero employe")]
        public int NumeroEmploye { get; set; }

        [JsonProperty("jour1")]
        public List<Jour1> Jour1 { get; set; }

        [JsonProperty("jour2")]
        public List<Jour2> Jour2 { get; set; }

        [JsonProperty("jour3")]
        public List<Jour3> Jour3 { get; set; }

        [JsonProperty("jour4")]
        public List<Jour4> Jour4 { get; set; }

        [JsonProperty("jour5")]
        public List<Jour5> Jour5 { get; set; }

        [JsonProperty("weekend1")]
        public List<Weekend1> Weekend1 { get; set; }

        [JsonProperty("weekend2")]
        public List<Weekend2> Weekend2 { get; set; }
    }
}
