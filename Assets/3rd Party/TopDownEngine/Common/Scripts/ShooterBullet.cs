using Codice.CM.Common;
using UnityEngine;

namespace MoreMountains.TopDownEngine
{
    public class ShooterBullet : TopDownMonoBehaviour
    {
        private LayerMask layerMask;
        private bool initialized = false;
        private Vector3 targetVector;
        private float bulletDamage;
        private float bulletSpeed;

        public void Initialize(Vector3 shootVector, float damage, float speed, string layerString)
        {
            targetVector = shootVector.normalized;
            layerMask = LayerMask.GetMask(layerString);
            bulletDamage = damage;
            bulletSpeed = speed;
            initialized = true;
            Invoke("Kill", GameManager.Instance.ProjectileLifetime);
        }

        void Kill()
        {
            if(gameObject == null)
            {
                return;
            }

            Destroy(gameObject);
        }

        void Update()
        {
            if (!initialized)
            {
                return;
            }

            transform.position += targetVector * Time.deltaTime * bulletSpeed;
        }

        private void OnTriggerEnter(Collider other)
        {
            if(IsInLayerMask(other.gameObject.layer))
            {
                //Check if health component is on the gameobject or parent.
                //TO DO: QA if this is enough checks for finding the health component.
                GameObject hitObj = other.gameObject;
                Health hitHealth = hitObj.GetComponent<Health>();

                if(hitHealth == null)
                {
                    hitHealth = hitObj.transform.parent.GetComponent<Health>();
                }

                if(hitHealth == null)
                {
                    Debug.LogError($"[ShooterBullet] Unable to find Health component on hit target.");
                    return;
                }

                hitHealth.Damage(bulletDamage, gameObject, 1, 1, targetVector);
                Kill();
            }
        }

        private bool IsInLayerMask(int layer)
        {
            return layerMask == (layerMask | (1 << layer));
        }
    }
}