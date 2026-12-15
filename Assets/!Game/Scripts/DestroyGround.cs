using UnityEngine;
using System.Collections;
using Unity.VisualScripting;
using System;
public class DestroyGround : MonoBehaviour
{
    [SerializeField] private float _timer;
    [SerializeField] private GameObject _destroyedGround;

    private void Start()
    {
        StartCoroutine(Timer());
    }
    private IEnumerator Timer()
    {
        yield return new WaitForSeconds(_timer);
        _destroyedGround.SetActive(false);

    }
}
