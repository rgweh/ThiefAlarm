using System.Collections;
using UnityEngine;


public class Thief : MonoBehaviour
{
    [SerializeField] private float _reactionTime;
    [SerializeField] private Mover _mover;

    private void Awake()
    {
        StartCoroutine(_mover.MoveToTarget());
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<Alarm>(out Alarm alarm))
        {
            StartCoroutine(ReactToAlarm());
        }
    }

    private IEnumerator ReactToAlarm()
    {
        WaitForSeconds wait = new WaitForSeconds(_reactionTime);

        yield return wait;

        _mover.StopAllCoroutines();

        if (_mover.TrySelectNextTarget())
            StartCoroutine(_mover.MoveToTarget());
    }

    
}
