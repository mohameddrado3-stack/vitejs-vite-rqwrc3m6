using UnityEngine;

namespace TheShade.Diagnostics
{
    public static class InputBackendStatus
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void ReportActiveBackend()
        {
#if ENABLE_INPUT_SYSTEM
            Debug.Log("THE SHADE: Unity Input System backend is enabled.");
#else
            Debug.LogError("THE SHADE: Unity Input System backend is not enabled. Touch, keyboard and gamepad controls will not initialize correctly.");
#endif
        }
    }
}
