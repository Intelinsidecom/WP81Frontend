using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace WP81Frontend.Helpers
{
    public class JSONParser
    {
        public JObject StringToJson(string JSON)
        {
            JObject json = JObject.Parse(JSON);
            return json;
        }
    }
}
