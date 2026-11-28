using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Mwm.Scene
{
    [DisallowMultipleComponent]
    public sealed class AutoSceneLoader : MonoBehaviour
    {
        [SerializeField] private string destinationScene;
        [SerializeField, Min(0f)] private float secondsBeforeLoading;
        [SerializeField] private UnityEvent<float> onProgress = new();

        private IEnumerator Start()
        {
            if (string.IsNullOrWhiteSpace(destinationScene) ||
                !Application.CanStreamedLevelBeLoaded(destinationScene))
            {
                Debug.LogError($"Cannot load scene '{destinationScene}'. Check the destination and build scene list.", this);
                yield break;
            }

            onProgress.Invoke(0f);

            if (secondsBeforeLoading > 0f)
                yield return new WaitForSecondsRealtime(secondsBeforeLoading);

            AsyncOperation operation = SceneManager.LoadSceneAsync(destinationScene, LoadSceneMode.Single);

            const float readyToActivate = 0.9f;
            while (!operation.isDone)
            {
                onProgress.Invoke(Mathf.Clamp01(operation.progress / readyToActivate));
                yield return null;
            }
        }
    }
}
