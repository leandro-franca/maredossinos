using UnityEngine;

namespace MareDosSinos
{
    internal static class FramePacing
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Configure()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 120;
            Debug.Log("Frame cap: " + Application.targetFrameRate + " vSync: " + QualitySettings.vSyncCount);
        }
    }
}
