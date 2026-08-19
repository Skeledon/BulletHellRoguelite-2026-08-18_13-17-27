using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    [SerializeField]
    private float _moveSpeed = 5f;

    private BasicBulletShooter[] _bulletShooters;

    private PlayerBulletPool _bulletPool;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _bulletPool = GetComponent<PlayerBulletPool>();
        _bulletShooters = GetComponentsInChildren<BasicBulletShooter>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Move(Vector2 direction)
    {
        transform.Translate(direction * _moveSpeed * Time.deltaTime);
    }

    public void Fire()
    {
        foreach (var shooter in _bulletShooters)
        {
            if (shooter.CanShoot)
            {
                _bulletPool.FireBullet(shooter.transform.position, shooter.transform.rotation);
                shooter.Shoot();
            }
        }
    }
}
