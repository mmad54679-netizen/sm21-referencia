using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.Cwrapper;

internal static class InternalHooks
{
	[PreserveSig]
	internal static extern void InternalHooks_ConfigureForUnityPlugin(HandleRef builder, string unity_version);

	[PreserveSig]
	internal static extern IntPtr InternalHooks_GetApiClient(HandleRef services);
}
