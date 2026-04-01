using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Alarm : MonoBehaviour
{
    [SerializeField] private AudioSource _alarmAudioSource;

    [SerializeField] private float _volumeChangeStep;
    [SerializeField] private float _volumeStepWait;

    private Coroutine _alarmCourutine;

    private void Awake()
    {
        _alarmAudioSource = GetComponent<AudioSource>();
        _alarmAudioSource.volume = 0;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.TryGetComponent(out Thief thief))
        {
            if (_alarmCourutine != null)
                StopCoroutine(_alarmCourutine);

            _alarmCourutine = StartCoroutine(AlarmOn());
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Thief thief))
        {
            if(_alarmCourutine != null)
                StopCoroutine(_alarmCourutine);

            _alarmCourutine = StartCoroutine(AlarmOff());
        }
    }

    private IEnumerator AlarmOn()
    {
        WaitForSeconds wait = new WaitForSeconds(_volumeStepWait);
        _alarmAudioSource.Play();

        while(_alarmAudioSource.volume < 1)
        {
            _alarmAudioSource.volume += _volumeChangeStep;

            yield return wait;
        }
    }

    private IEnumerator AlarmOff()
    {
        WaitForSeconds wait = new WaitForSeconds(_volumeStepWait);

        while (_alarmAudioSource.volume > 0)
        {
            _alarmAudioSource.volume -= _volumeChangeStep;

            yield return wait;
        }

        _alarmAudioSource.Stop();
    }
}
