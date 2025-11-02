using System;
using System.Collections.Generic;

namespace u22571460_HW03.Helpers
{
    public static class ImageHelper
    {
        private static readonly Dictionary<string, string[]> BrandImages = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "Electra", new[] { "~/Images/Bikes_Images/Electra_Cruiser.jpeg", "~/Images/Bikes_Images/Electra_Cruiser 1.jpeg" } },
            { "Haro", new[] { "~/Images/Bikes_Images/Haro_Bikes1.jpeg", "~/Images/Bikes_Images/Haro_mountain_bike.jpeg" } },
            { "Heller", new[] { "~/Images/Bikes_Images/Heller_bike1.jpeg", "~/Images/Bikes_Images/Heler_bike2.jpeg" } },
            { "Pure Cycles", new[] { "~/Images/Bikes_Images/Pure_Cycles1.jpeg", "~/Images/Bikes_Images/Pure_Cycles2.jpeg" } },
            { "Ritchey", new[] { "~/Images/Bikes_Images/Ritchey_bike2.jpeg", "~/Images/Bikes_Images/Riychey_bike1.jpeg" } },
            { "Strider", new[] { "~/Images/Bikes_Images/Strider_balance_bike1.jpeg", "~/Images/Bikes_Images/Strider_sport_bike.jpeg" } },
            { "Sun Bicycles", new[] { "~/Images/Bikes_Images/Sun_Bicycles1.jpeg", "~/Images/Bikes_Images/Sun_bicycles_retro.jpeg" } },
            { "Surly", new[] { "~/Images/Bikes_Images/Surly_bike.jpeg", "~/Images/Bikes_Images/Surly_preamble_bike.jpeg" } },
            { "Trek", new[] { "~/Images/Bikes_Images/Trek_Marlin_bike.jpeg", "~/Images/Bikes_Images/Trek_Xcaliber_bike.jpeg" } }
        };

        public static string GetBrandImage(string brandName, int? productId = null)
        {
            if (string.IsNullOrWhiteSpace(brandName) || !BrandImages.ContainsKey(brandName))
                return "~/Images/Bikes_Images/default.jpg";

            var imgs = BrandImages[brandName];
            if (imgs.Length == 1)
                return imgs[0];

            int index = 0;
            if (productId.HasValue)
            {
                index = productId.Value % imgs.Length;
            }
            else
            {
                index = Math.Abs(brandName.GetHashCode()) % imgs.Length;
            }

            return imgs[index];
        }
    }
}
