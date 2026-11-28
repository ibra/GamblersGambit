using System.Collections;
using UnityEngine;

namespace Casino.General
{
    public class CameraShake : MonoBehaviour
    {
        private static CameraShake _instance;

        private Vector3 _restPosition;
        private Coroutine _shake;

        public static void Shake(float duration, float magnitude)
        {
            if (_instance == null)
            {
                Camera mainCamera = Camera.main;
                if (mainCamera == null)
                    return;

                _instance = mainCamera.gameObject.AddComponent<CameraShake>();
                _instance._restPosition = mainCamera.transform.localPosition;
            }

            _instance.StartShake(duration, magnitude);
        }

        private void StartShake(float duration, float magnitude)
        {
            if (_shake != null)
                StopCoroutine(_shake);

            _shake = StartCoroutine(ShakeEffect(duration, magnitude));
        }

        private IEnumerator ShakeEffect(float duration, float magnitude)
        {
            float time = 0f;
            while (time < duration)
            {
                float strength = magnitude * (1f - time / duration);
                transform.localPosition = _restPosition + (Vector3)(Random.insideUnitCircle * strength);
                time += Time.unscaledDeltaTime;
                yield return null;
            }

            transform.localPosition = _restPosition;
            _shake = null;
        }
    }
}
