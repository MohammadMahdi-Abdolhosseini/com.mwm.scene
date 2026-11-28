using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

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
            if (secondsBeforeLoading > 0f)
            {
                onProgress.Invoke(0f);
                yield return new WaitForSecondsRealtime(secondsBeforeLoading);
            }

            LoadDestination();
        }

        private async void LoadDestination()
        {
            try
            {
                await new SceneTransition().LoadAsync(destinationScene, progress =>
                {
                    if (this && (progress > 0f || secondsBeforeLoading <= 0f))
                        onProgress.Invoke(progress);
                });
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
        }
    }
}
