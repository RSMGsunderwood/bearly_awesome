using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextMeshProCallback : MonoBehaviour
{
    public TextMeshProUGUI textMeshProGUI;

    public void SetText(string text)
    {
        textMeshProGUI.text = text;
    }
}
