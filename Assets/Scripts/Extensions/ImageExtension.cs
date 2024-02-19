using UnityEngine;
using UnityEngine.UI;

namespace ExtensionScripts
{
    public static class ImageExtension
    {
        public static void ChangeAlpha(this Image image, float alpha) 
        {
            Color imageColor = image.color;
            imageColor.a = alpha;
            image.color = imageColor;
        }
    }
}
