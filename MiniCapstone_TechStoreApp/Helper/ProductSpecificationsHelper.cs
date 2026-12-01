using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiniCapstone_TechStoreApp.Models
{
    public static class ProductSpecificationHelper
    {
        private static readonly Dictionary<string, List<string>> Templates =
            new Dictionary<string, List<string>>(
                StringComparer.OrdinalIgnoreCase)
        {
        {
            "DESKTOP", new List<string>
            {
                "Processor",
                "Graphics",
                "RAM",
                "Storage Capacity",
                "Storage Type"
            }
        },
        {
            "LAPTOP", new List<string>
            {
                "Processor",
                "Graphics",
                "RAM",
                "Storage Capacity",
                "Storage Type",
                "Display Size",
                "Display Resolution"
            }
        },
        {
            "MOUSE", new List<string>
            {
                "Connection Type",
                "Sensor Type",
                "DPI"
            }
        },
        {
            "KEYBOARD", new List<string>
            {
                "Keyboard Type",
                "Layout",
                "Connection Type"
            }
        },
        {
            "MONITOR", new List<string>
            {
                "Display Size",
                "Resolution",
                "Panel Type",
                "Refresh Rate"
            }
        },
        {
            "PHONE", new List<string>
            {
                "Processor",
                "RAM",
                "Storage Capacity",
                "Display Size",
                "Display Type",
                "Display Resolution",
                "Main Camera",
                "Battery Capacity",
                "Operating System"
            }
        }
        };

        public static List<string> GetSpecifications(string category)
        {
            category.ToUpperInvariant();
            List<string> specifications;

            if (Templates.TryGetValue(category, out specifications))
                return new List<string>(specifications);

            return new List<string>();
        }
    }

}
