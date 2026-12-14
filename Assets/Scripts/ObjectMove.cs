using UnityEngine;

public class ObjectMove : MonoBehaviour
{
    [SerializeField] private GameObject _object;
    [SerializeField] private PlayerController _player;
    [SerializeField] private float _speed;

    void Update()
    {
        transform.Translate(Vector2.left * (_speed * Time.deltaTime), Space.World);
    }
}
