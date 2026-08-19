using UnityEngine;

public class EffectColorFlash : MonoBehaviour , IManualUpdatable
{
    [SerializeField]
    private Color _startingColor;

    [SerializeField]
    private Color _endingColor;

    [SerializeField]
    private float _fadeTime;

    private SpriteRenderer _spriteRenderer;

    private float _currentTime;

    public void ManualStart()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void ManualUpdate()
    {
        _spriteRenderer.color = Color.Lerp(_startingColor, _endingColor, _currentTime / _fadeTime);
        _currentTime += Time.deltaTime;
        if( _currentTime > _fadeTime )
        {
            _currentTime = 0;
        }
    }


}
