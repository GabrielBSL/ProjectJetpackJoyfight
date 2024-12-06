using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Main.UI.Utils
{
    public class CutoutMaskImage : Image
    {
        public override Material materialForRendering
        {
            get
            {
                Material material = new Material(base.materialForRendering);
                material.SetInt("_StencilComp", (int)CompareFunction.NotEqual);
                return material;
            }
        }
    }
}
