using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private float _jumpForce;
    [SerializeField] private AudioSource _jumpSound;
    [SerializeField] private AudioSource _deathSound;
    private bool _isGround = false;
    private float _dontJumpForce = 0f;
    private float _currentJumpForce;

    private void Awake()
    {
        _currentJumpForce = _jumpForce;
    }

    private void Update()
    {
        Jump();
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
                _jumpSound.Play();
                _rb.AddForce(Vector2.up * _currentJumpForce, ForceMode2D.Impulse);
            }
    }

    private void Death()
    {
        _deathSound.Play();
        Time.timeScale = 0f;
    }
}
