using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private float _jumpForce;
    [SerializeField] private Vector2 _defaultScale;
    [SerializeField] private Vector2 _downScale;
    private bool _isGround = false;
    private float _dontJumpForce = 0f;
    private float _currentJumpForce;

    private void Awake()
    {
        _currentJumpForce = _jumpForce;
        transform.localScale = _defaultScale;
    }

    private void Update()
    {
        Jump();
        Down();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            _isGround = true;
        }
        if (other.gameObject.CompareTag("Enemy"))
        {
            Death();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Ground"))
        {
            _isGround = false;
        }
    }

    public void Jump()
    {
        if (_isGround && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.wKey.wasPressedThisFrame))
            {
                _rb.AddForce(Vector2.up * _currentJumpForce, ForceMode2D.Impulse);
            }
    }

    public void Down()
    {
        if (Keyboard.current.sKey.isPressed)
        {
            transform.localScale = _downScale;
            _currentJumpForce = _dontJumpForce;
        }
        else
        {
            transform.localScale = _defaultScale;
            _currentJumpForce = _jumpForce;
        }
    }

    private void Death()
    {
        Time.timeScale = 0f;
    }
}
