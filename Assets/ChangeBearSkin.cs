using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeBearSkin : MonoBehaviour
{
    [SerializeField]
    private GameObject Suit;

    [SerializeField]
    private GameObject Hat;

    public List<Texture2D> skinsTextures;

    public Material bearMaterial;

    public SkinnedMeshRenderer meshRenderer;

    private int index = 0;

    // Start is called before the first frame update
    void Start()
    {
        // Set initial texture if the list is not empty
        /*
        if (skinsTextures.Count > 0)
        {
            bearMaterial.mainTexture = skinsTextures[index];
        }
        */

        if (!PlayerPrefs.HasKey("playerSkin"))
        {
            PlayerPrefs.SetInt("playerSkin", 0);
        }
        else
        {
            index = PlayerPrefs.GetInt("playerSkin");
            if (index < 0 || index >= skinsTextures.Count)
            {
                index = 0;
                PlayerPrefs.SetInt("playerSkin", 0);
            }
            bearMaterial.mainTexture = skinsTextures[index];

            if (meshRenderer != null)
            {
                meshRenderer.material.mainTexture = skinsTextures[index];
            }

            SetSkinObjects();
        }
    }

    public void NextSkin()
    {
        if (skinsTextures.Count == 0) return;

        index = (index + 1) % skinsTextures.Count;
        bearMaterial.mainTexture = skinsTextures[index];

        SetSkinObjects();

        PlayerPrefs.SetInt("playerSkin", index);
    }

    public void PreviousSkin()
    {
        if (skinsTextures.Count == 0) return;

        index = (index - 1 + skinsTextures.Count) % skinsTextures.Count;
        bearMaterial.mainTexture = skinsTextures[index];

        SetSkinObjects();

        PlayerPrefs.SetInt("playerSkin", index);
    }

    private void SetSkinObjects()
    {
        if (index == 4)
        {
            Suit.SetActive(true);
        }
        else
        {
            Suit.SetActive(false);
        }

        if (index == 5)
        {
            Hat.SetActive(true);
        }
        else
        {
            Hat.SetActive(false);
        }
    }
}