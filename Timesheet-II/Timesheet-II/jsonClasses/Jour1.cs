using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Timesheet_II.jsonClasses
{
    public class Jour1
    {
        [JsonProperty("projet")]
        public int Projet { get; set; }

        [JsonProperty("minutes")]
        public int Minutes { get; set; }
    }
}
