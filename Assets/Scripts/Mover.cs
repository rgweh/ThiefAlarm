using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _maxSpeed;
    [SerializeField] private float _currentSpeed;
    [SerializeField] private float _speedIncreaseStep;
    [SerializeField] private Transform[] _targets;

    private int _targetNum = 0;

    public IEnumerator MoveToTarget()
    {
        _currentSpeed = 0;

        while (true)
        {
            _currentSpeed = Mathf.MoveTowards(_currentSpeed, _maxSpeed, _speedIncreaseStep);
            transform.position = Vector3.MoveTowards(transform.position, _targets[_targetNum].position, _currentSpeed * Time.deltaTime);
            yield return null;
        }
    }

    public bool TrySelectNextTarget()
    {
        if(++_targetNum < _targets.Length)
            return true;

        return false;
    }
}
