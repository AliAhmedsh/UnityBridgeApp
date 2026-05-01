using UnityEngine;
using System.Runtime.InteropServices;

public static class NativeAPI
{
#if UNITY_ANDROID && !UNITY_EDITOR
    private static AndroidJavaClass _unityPlayer;
    private static AndroidJavaObject _currentActivity;

    public static void SendMessageToMobileApp(string method, string message)
    {
        if (_unityPlayer == null)
        {
            _unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            _currentActivity = _unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        }

        _currentActivity.Call("onUnityMessage", method, message);
    }
#elif UNITY_IOS && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void onUnityMessage(string method, string message);

    public static void SendMessageToMobileApp(string method, string message)
    {
        onUnityMessage(method, message);
    }
#else
    public static void SendMessageToMobileApp(string method, string message)
    {
        Debug.Log($"[NativeAPI] {method}: {message}");
    }
#endif
}
