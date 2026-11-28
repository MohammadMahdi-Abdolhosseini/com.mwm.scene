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
        [SerializeField, Min(0f), Tooltip("Hold scene activation for this long after loading starts.")]
        private float minimumPreloadSeconds;
        [SerializeField] private UnityEvent<float> onProgress = new();

        private SceneTransition transition;
        private bool started;

        /// <summary>Supplies the game's shared transition. Call before Start, such as from Awake.</summary>
        public void Initialize(SceneTransition sceneTransition)
        {
            if (started)
                throw new InvalidOperationException("Initialize the automatic scene loader before Start.");

            transition = sceneTransition ?? throw new ArgumentNullException(nameof(sceneTransition));
        }

        private IEnumerator Start()
        {
            started = true;
            transition ??= new SceneTransition();

            if (secondsBeforeLoading > 0f)
            {
                onProgress.Invoke(0f);
                yield return new WaitForSecondsRealtime(secondsBeforeLoading);
            }

            // When entering a dedicated loading scene, the previous transition may still be hiding its screen.
            while (transition.IsLoading)
                yield return null;

            LoadDestination();
        }

        private async void LoadDestination()
        {
            try
            {
                await transition.LoadAsync(destinationScene, progress =>
                {
                    if (this && (progress > 0f || secondsBeforeLoading <= 0f))
                        onProgress.Invoke(progress);
                }, minimumPreloadSeconds);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
        }
    }
}
