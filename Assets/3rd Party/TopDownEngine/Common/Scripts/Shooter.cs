using UnityEngine;
using System;

namespace MoreMountains.TopDownEngine
{
    public enum ShooterType
    {
        Mushroom,
        Boss
    }

    public class Shooter : TopDownMonoBehaviour
    {
        [SerializeField] private ShooterType shooterType;
        [SerializeField] private GameObject shootObj;
        [SerializeField] private Animator animator;

        private DateTime lastShot = DateTime.Now;
        private float shootCounter = 0;

        private void Update()
        {
            if(shooterType != ShooterType.Boss)
            {
                return;
            }

            shootCounter += Time.deltaTime;

            if(shootCounter > GameManager.Instance.BossProjectileCooldownSeconds)
            {
                shootCounter = 0;
                TryShoot();
            }
        }

        public void TryShoot()
        {
            //Mushroom bounce animation
            if(shooterType == ShooterType.Mushroom && animator != null)
            {
                animator.SetTrigger("Shoot");
            }

            if ((DateTime.Now - lastShot).TotalSeconds < GameManager.Instance.MushroomCooldownSeconds)
            {
                return;
            }

            lastShot = DateTime.Now;

            //Check for all targets within range, target the closest available.
            string layerString = GetTargetLayerMask();
            LayerMask layermask = LayerMask.GetMask(layerString);
            Collider[] checkColliders = Physics.OverlapSphere(transform.position, GameManager.Instance.MushroomDetectionRange, layermask, QueryTriggerInteraction.Collide);
            float closestDistance = GameManager.Instance.MushroomDetectionRange;
            GameObject closestEnemy = null;

            foreach (var hitCollider in checkColliders)
            {
                float distance = Vector3.Distance(transform.position, hitCollider.transform.position);

                if (distance < closestDistance)
                {
                    closestEnemy = hitCollider.gameObject;
                    closestDistance = distance;
                }
            }

            Shoot(closestEnemy, layerString);
        }

        private void Shoot(GameObject target, string layerString)
        {
            if(target == null)
            {
                return;
            }

            Vector3 targetPos = new Vector3(target.transform.position.x, transform.position.y, target.transform.position.z);
            Vector3 shootVector = targetPos - transform.position;

            
            if(shooterType != ShooterType.Boss)
            {
                GameObject bullet = Instantiate(shootObj, transform.position, Quaternion.LookRotation(shootVector, Vector3.up));
                bullet.transform.position = transform.position;
                bullet.GetComponent<ShooterBullet>().Initialize(shootVector, GetDamageValue(), GetSpeedValue(), layerString);
                return;
            }

            int spreadCount = GameManager.Instance.BossSpreadCount;
            float spreadAngle = GameManager.Instance.BossSpreadAngle;

            //Bosses shoot in a spread pattern.
            for (int i = 0; i < spreadCount; i++)
            {
                float angle = Mathf.Lerp(-spreadAngle, spreadAngle, i / (float)(spreadCount-1));
                Vector3 vector = Quaternion.AngleAxis(angle, Vector3.up) * shootVector;
                GameObject bullet = Instantiate(shootObj, transform.position, Quaternion.LookRotation(vector, Vector3.up));
                bullet.transform.position = transform.position;
                bullet.GetComponent<ShooterBullet>().Initialize(vector, GetDamageValue(), GetSpeedValue(), layerString);
            }
        }

        private string GetTargetLayerMask()
        {
            switch (shooterType)
            {
                case ShooterType.Boss:
                    return "Player";
                case ShooterType.Mushroom:
                    return "Enemies";
                default:
                    return "";
            }
        }

        private float GetDamageValue()
        {
            switch(shooterType)
            {
                case ShooterType.Boss:
                    return GameManager.Instance.BossProjectileDamage;
                case ShooterType.Mushroom:
                    return GameManager.Instance.MushroomProjectileDamage;
                default:
                    return 0;
            }
        }

        private float GetSpeedValue()
        {
            switch (shooterType)
            {
                case ShooterType.Boss:
                    return GameManager.Instance.BossProjectileSpeed;
                case ShooterType.Mushroom:
                    return GameManager.Instance.MushroomProjectileSpeed;
                default:
                    return 1;
            }
        }
    }
}
