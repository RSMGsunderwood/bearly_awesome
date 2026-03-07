using UnityEngine;

public class LevelCollision : MonoBehaviour
{
    private void Awake()
    {
        ShowCollision(false);
    }

    public void ShowCollision(bool show)
    {
        foreach (Transform child in transform)
        {
            MeshRenderer meshRend = child.GetComponent<MeshRenderer>();

            if (meshRend == null)
            {
                continue;
            }

            meshRend.enabled = show;
        }
    }
}