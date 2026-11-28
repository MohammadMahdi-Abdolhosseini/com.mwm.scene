using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Mwm.Scene
{
    public sealed class SceneTransition
    {
        private const float ReadyToActivate = 0.9f;
        private readonly ISceneLoadingScreen loadingScreen;

        public SceneTransition(ISceneLoadingScreen loadingScreen = null)
        {
            this.loadingScreen = loadingScreen;
        }

        public bool IsLoading { get; private set; }

        /// <summary>Loads and activates a scene. Call from Unity's main thread.</summary>
        public Task LoadAsync(string destinationScene, Action<float> onProgress = null)
        {
            return LoadAsync(destinationScene, onProgress, 0f);
        }

        internal async Task LoadAsync(string destinationScene, Action<float> onProgress,
            float minimumPreloadSeconds)
        {
            if (IsLoading)
                throw new InvalidOperationException("This transition already has a scene load in progress.");

            if (string.IsNullOrWhiteSpace(destinationScene) ||
                !Application.CanStreamedLevelBeLoaded(destinationScene))
            {
                throw new ArgumentException("Use a destination scene included in the active build profile.",
                    nameof(destinationScene));
            }

            IsLoading = true;
            AsyncOperation operation = null;
            try
            {
                if (loadingScreen != null)
                    await loadingScreen.ShowAsync();

                ReportProgress(0f, onProgress);
                double activateAt = Time.realtimeSinceStartupAsDouble + minimumPreloadSeconds;
                operation = SceneManager.LoadSceneAsync(destinationScene, LoadSceneMode.Single);
                if (minimumPreloadSeconds > 0f)
                    operation.allowSceneActivation = false;

                float previousProgress = 0f;
                while (!operation.isDone)
                {
                    if (!operation.allowSceneActivation && Time.realtimeSinceStartupAsDouble >= activateAt)
                        operation.allowSceneActivation = true;

                    float progress = Mathf.Clamp01(operation.progress / ReadyToActivate);
                    if (progress > previousProgress)
                    {
                        ReportProgress(progress, onProgress);
                        previousProgress = progress;
                    }
                    await Awaitable.NextFrameAsync();
                }

                if (previousProgress < 1f)
                    ReportProgress(1f, onProgress);
            }
            finally
            {
                try
                {
                    // A callback may fail after the Unity load has already started.
                    if (operation != null && !operation.isDone)
                    {
                        operation.allowSceneActivation = true;
                        while (!operation.isDone)
                            await Awaitable.NextFrameAsync();
                    }

                    if (loadingScreen != null)
                        await loadingScreen.HideAsync();
                }
                finally
                {
                    IsLoading = false;
                }
            }
        }

        private void ReportProgress(float progress, Action<float> onProgress)
        {
            loadingScreen?.ReportProgress(progress);
            onProgress?.Invoke(progress);
        }
    }
}
