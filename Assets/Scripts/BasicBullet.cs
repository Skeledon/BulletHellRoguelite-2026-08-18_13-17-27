using System;
using Unity.VisualScripting;
using UnityEngine;

public class BasicBullet : MonoBehaviour, IManualUpdatable
{
    [SerializeField]
    private float _speed = 10f;

    [SerializeField]
    private GameObject Effects;
    
    public event Action<BasicBullet,GameObject> OnBulletHit;

    private IManualUpdatable[] _manualUpdatables;

    public void ManualUpdate()
    {
        transform.Translate(Vector2.up * _speed * Time.deltaTime);
        foreach (var updatable in _manualUpdatables)
        {
            updatable.ManualUpdate();
        }
    }

    public void ManualStart()
    {
        IManualUpdatable[] t;
        t = GetComponents<IManualUpdatable>();
        _manualUpdatables = Array.FindAll(t, x => x != this);
        foreach (var updatable in _manualUpdatables)
        {
            updatable.ManualStart();
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        OnBulletHit?.Invoke(this, collision.gameObject);
    }

    public void ResetBullet()
    {
        gameObject.SetActive(false);
    }

    public void ActivateBullet(Vector2 position, Quaternion rotation)
    {
        transform.position = position;
        transform.rotation = rotation;
        gameObject.SetActive(true);
    }


}
