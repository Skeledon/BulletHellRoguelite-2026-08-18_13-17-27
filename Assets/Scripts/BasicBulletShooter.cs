using System.Collections;
using UnityEngine;

public class BasicBulletShooter : MonoBehaviour
{
    public bool CanShoot { get; private set; }

    [SerializeField]
    private float _shootCooldown = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Start()
    {
        CanShoot = true;
    }

    public void Shoot()
    {
        if(CanShoot)
        {
            StartCoroutine(ShootCooldownRoutine());
        }
    }

    IEnumerator ShootCooldownRoutine()
    {
        CanShoot = false;
        yield return new WaitForSeconds(_shootCooldown);
        CanShoot = true;
    }
}
