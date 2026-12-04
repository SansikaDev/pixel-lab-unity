using System;
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
using System.Runtime.InteropServices;
#endif

namespace BugSquash
{
    /// <summary>
    /// macOS-only bridge to the BugSquashHaptics native plugin (Apple GameController + CoreHaptics), which can
    /// rumble Xbox and other controllers on a Mac where Unity's Input System can't. Every call is a safe no-op
    /// (returns false) on other platforms or if the plugin is missing, so callers can fall back.
    /// </summary>
    internal static class MacNativeHaptics
    {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        private const string PluginName = "BugSquashHaptics";

        [DllImport(PluginName)] private static extern int BSH_Prepare();
        [DllImport(PluginName)] private static extern int BSH_SetMotorSpeeds(float low, float high);
        [DllImport(PluginName)] private static extern void BSH_Stop();

        private static bool pluginMissing;
#endif

        /// <summary>Warms up the haptic engines so the first pulse isn't delayed. Safe to call repeatedly.</summary>
        public static void Prepare()
        {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
            Call(() => BSH_Prepare() == 1);
#endif
        }

        /// <summary>Sets motor speeds (0..1). Returns true if a Mac haptic controller handled it.</summary>
        public static bool TrySetMotorSpeeds(float low, float high)
        {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
            bool handled = Call(() => BSH_SetMotorSpeeds(low, high) == 1);
            ReportStatus(handled);
            return handled;
#else
            return false;
#endif
        }

        /// <summary>Stops native vibration.</summary>
        public static void Stop()
        {
#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
            Call(() =>
            {
                BSH_Stop();
                return true;
            });
#endif
        }

#if UNITY_EDITOR_OSX || UNITY_STANDALONE_OSX
        private static bool Call(Func<bool> nativeCall)
        {
            if (pluginMissing) return false;
            try
            {
                return nativeCall();
            }
            catch (Exception exception) when (exception is DllNotFoundException || exception is EntryPointNotFoundException)
            {
                pluginMissing = true;
                return false;
            }
        }

        /// <summary>Editor-only: logs when Mac vibration starts or stops reaching a controller, to make setup problems visible.</summary>
        [System.Diagnostics.Conditional("UNITY_EDITOR")]
        private static void ReportStatus(bool handled)
        {
            int status = pluginMissing ? StatusPluginMissing : handled ? StatusActive : StatusNoController;
            if (status == lastStatus) return;
            lastStatus = status;

            switch (status)
            {
                case StatusActive:
                    UnityEngine.Debug.Log("[BugSquash] Mac controller vibration is active.");
                    break;
                case StatusNoController:
                    UnityEngine.Debug.Log("[BugSquash] Mac vibration: no controller with haptics found yet (falling back to the Input System).");
                    break;
                default:
                    UnityEngine.Debug.LogWarning("[BugSquash] Mac vibration plugin BugSquashHaptics.bundle was not found; controller vibration is unavailable on macOS.");
                    break;
            }
        }

        private const int StatusUnknown = 0;
        private const int StatusActive = 1;
        private const int StatusNoController = 2;
        private const int StatusPluginMissing = 3;
        private static int lastStatus = StatusUnknown;

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            pluginMissing = false;
            lastStatus = StatusUnknown;
        }
#endif
    }
}
