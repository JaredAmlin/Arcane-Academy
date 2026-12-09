using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropItem : MonoBehaviour
{
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _moveSpeed;
    private Rigidbody _rb;
    private Transform _targetTransform;
    private bool _isMoving = false;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();

        _targetTransform = GameObject.FindGameObjectWithTag("Target").transform;

        if (_targetTransform != null)
        {
            StartCoroutine(MoveRoutine());
        }
        else
            Debug.LogWarning("The Move Target on the Drop Item is NULL.");
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(Vector3.up * _rotationSpeed * Time.deltaTime);
    }

    private IEnumerator MoveRoutine()
    {
        _isMoving = true;

        while(_isMoving & transform.position != _targetTransform.position)
        {
            transform.position = Vector3.MoveTowards(transform.position, _targetTransform.position, _moveSpeed * Time.deltaTime);

            if (transform.position == _targetTransform.position)
            {
                _isMoving = false;
                _rb.useGravity = true;
            }

            yield return null;
        }
    }
}
