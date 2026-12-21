using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class CaptureOverlayStateListenerHelper
{
	internal delegate void OnCaptureOverlayStateChangedCallback(Types.VideoCaptureOverlayState arg0, IntPtr arg1);

	[PreserveSig]
	internal static extern void CaptureOverlayStateListenerHelper_SetOnCaptureOverlayStateChangedCallback(HandleRef self, OnCaptureOverlayStateChangedCallback callback, IntPtr callback_arg);

	[PreserveSig]
	internal static extern IntPtr CaptureOverlayStateListenerHelper_Construct();

	[PreserveSig]
	internal static extern void CaptureOverlayStateListenerHelper_Dispose(HandleRef self);
}
