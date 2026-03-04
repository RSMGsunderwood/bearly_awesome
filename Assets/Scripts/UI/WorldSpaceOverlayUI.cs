using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Attach to a parent gameobject with a world space canvas.
/// All children Graphic and TextMeshProUGUI components will now render on top.
/// </summary>
public class WorldSpaceOverlayUI : MonoBehaviour
{
    private const string shaderMode = "unity_GUIZTestMode";
    private Dictionary<Material, Material> materials = new Dictionary<Material, Material>();
    private Graphic[] uiToAdjust;
    private TextMeshProUGUI[] uiTextToAdjust;

    void Start()
    {
        uiToAdjust = GetComponentsInChildren<Graphic>();
        uiTextToAdjust = GetComponentsInChildren<TextMeshProUGUI>();

        foreach(Graphic graphic in uiToAdjust) 
        {
            Material material = graphic.materialForRendering;

            if(material == null)
            {
                continue;
            }

            if(!materials.TryGetValue(material, out Material materialCopy))
            {
                materialCopy = new Material(material);
                materials.Add(material, materialCopy);
            }

            materialCopy.SetInt(shaderMode, (int)UnityEngine.Rendering.CompareFunction.Always);
            graphic.material = materialCopy;
        }

        foreach(TextMeshProUGUI text in uiTextToAdjust)
        {
            Material material = text.materialForRendering;

            if (material == null)
            {
                continue;
            }

            if (!materials.TryGetValue(material, out Material materialCopy))
            {
                materialCopy = new Material(material);
                materials.Add(material, materialCopy);
            }

            materialCopy.SetInt(shaderMode, (int)UnityEngine.Rendering.CompareFunction.Always);
            text.fontMaterial = materialCopy;
        }
    }
}