using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Timesheet_II.jsonClasses
{
    public class Weekend2
    {
        [JsonProperty("projet")]
        public int Projet { get; set; }

        [JsonProperty("minutes")]
        public int Minutes { get; set; }
    }
}
