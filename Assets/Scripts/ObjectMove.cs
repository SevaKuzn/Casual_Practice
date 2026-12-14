using System.Runtime.CompilerServices;
using UnityEngine;

public class ObjectMove : MonoBehaviour
{
    [SerializeField] private GameObject _object;
    [SerializeField] public float _speed;
    [SerializeField] private float _updateSpeed;
    private void Start()
    {
        _speed = 5f;
    }

    void Update()
    {
        transform.Translate(Vector2.left * (_speed * Time.deltaTime), Space.World);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Barrier"))
        {
            Destroy(gameObject);
        }
    }
}
