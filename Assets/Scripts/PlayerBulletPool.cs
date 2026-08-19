using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBulletPool : MonoBehaviour
{
    [SerializeField]
    private int _poolSize = 200;

    [SerializeField]
    private GameObject _bulletPrefab;

    private List<BasicBullet> _availableBullets = new List<BasicBullet>();
    private List<BasicBullet> _busyBullets = new List<BasicBullet>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int i = 0; i < _poolSize; i++)
        {
            GameObject bulletObj = Instantiate(_bulletPrefab);
            BasicBullet bullet = bulletObj.GetComponent<BasicBullet>();
            bullet.OnBulletHit += OnBulletHit;
            bullet.ManualStart();
            bulletObj.SetActive(false);
            _availableBullets.Add(bullet);
        }
    }

    // Update is called once per frame
    void Update()
    {
        foreach(BasicBullet bullet in _busyBullets)
        {
            bullet.ManualUpdate();
        }
    }

    void OnBulletHit(BasicBullet bullet, GameObject hitObject)
    {
        bullet.ResetBullet();
        _busyBullets.Remove(bullet);
        _availableBullets.Add(bullet);
    }

    public void FireBullet(Vector2 position, Quaternion rotation)
    {
        if (_availableBullets.Count > 0)
        {
            BasicBullet bullet = _availableBullets[0];
            _availableBullets.RemoveAt(0);
            _busyBullets.Add(bullet);
            bullet.ActivateBullet(position, rotation);
        }
        else
        {
            Debug.LogWarning("No available bullets in the pool!");
        }
    }
}
