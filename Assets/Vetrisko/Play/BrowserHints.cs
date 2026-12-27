namespace Vetrisko.Play
{
    internal static class BrowserHints
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        [System.Runtime.InteropServices.DllImport("__Internal")]
        static extern int ValleyInputPreferences();
        [System.Runtime.InteropServices.DllImport("__Internal")]
        static extern void ValleyPage(string name, int flags);
        [System.Runtime.InteropServices.DllImport("__Internal")]
        static extern void ValleyAnnounce(string message);
#endif
        internal static int Preferences()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            return ValleyInputPreferences();
#else
            return 0;
#endif
        }
        internal static void Read(string message)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            if (!string.IsNullOrWhiteSpace(message)) ValleyAnnounce(message);
#endif
        }
        internal static void Show(Journey journey)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            int flags = (journey.Touch ? 1 : 0) | (journey.Calm ? 2 : 0) | (journey.English ? 4 : 0);
            ValleyPage(journey.Current.ToString(), flags);
#endif
        }
    }
}
