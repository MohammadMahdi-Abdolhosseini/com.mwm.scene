using System.Threading.Tasks;

namespace Mwm.Scene
{
    public interface ISceneLoadingScreen
    {
        Task ShowAsync();
        void ReportProgress(float progress);
        Task HideAsync();
    }
}
