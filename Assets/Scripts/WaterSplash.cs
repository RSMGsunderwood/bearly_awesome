using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterSplash : MonoBehaviour
{
    [SerializeField] private GameObject splashParticlesPrefab;

    private void OnTriggerEnter(Collider other)
    {
        GameObject particles = Instantiate(splashParticlesPrefab, other.transform.position, Quaternion.identity);

        Vector3 colliderSize = other.bounds.size;

        particles.transform.localScale = colliderSize;
    }
}
