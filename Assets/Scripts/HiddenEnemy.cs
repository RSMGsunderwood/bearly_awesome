using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HiddenEnemy : MonoBehaviour
{
    private AudioSource audioSource;
    [SerializeField] private AudioClip clip;
    [SerializeField] private GameObject enemy;
    [SerializeField] private GameObject tree;
    [SerializeField] private ParticleSystem poof;
    [SerializeField] private Vector3 particleOffset;

    bool revealed;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.clip = clip;
        revealed = false;
    }

    public void RevealEnemy()
    {
        if (!revealed)
        {
            revealed = true;
            audioSource.Play();
            Instantiate(poof,transform.position + particleOffset, Quaternion.identity);
            tree.SetActive(false);
            enemy.SetActive(true);
        }
    }
}
