using UnityEngine;
using Rewired;

public class PlayerInput : MonoBehaviour
{
    [SerializeField]
    private int _playerId = 0; // The ID of the Rewired player

    private Player _player;

    private CharacterMovement _characterMovement;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _player = ReInput.players.GetPlayer(_playerId);
        _characterMovement = GetComponent<CharacterMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if(_player.GetAxis2D("MoveX", "MoveY") != Vector2.zero)
        {
            Vector2 moveDirection = _player.GetAxis2D("MoveX", "MoveY");
            // Call the Move method on the CharacterMovement component
            _characterMovement.Move(moveDirection);
        }
        if(_player.GetButton("Fire"))
        {
            // Call the Fire method on the CharacterMovement component
            _characterMovement.Fire();
        }
    }
}
