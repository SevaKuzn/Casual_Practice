using System.Runtime.CompilerServices;
using UnityEngine;

public class ObjectMove : MonoBehaviour
{
    [SerializeField] private GameObject _object;
    [SerializeField] public float _speed;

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

    public void UpgradeSpeed(float updateSpeed)
    {
        _speed += updateSpeed;
        Debug.Log("upgrade");
    }

    public void SetSpeed(float newSpeed)
    {
        _speed += newSpeed;
    }
}
