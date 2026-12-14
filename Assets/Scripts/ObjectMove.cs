using UnityEngine;

public class ObjectMove : MonoBehaviour
{
    [SerializeField] private GameObject _object;
    [SerializeField] private float _speed;

    void Update()
    {
        _speed = ChangeSpeed(gameObject, 0);
        transform.Translate(Vector2.left * (_speed * Time.deltaTime), Space.World);
    }

    public float ChangeSpeed(GameObject _object, float _upgradeSpeed)
    {
        return _speed += _upgradeSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Barrier"))
        {
            Destroy(gameObject);
        }
    }
}
