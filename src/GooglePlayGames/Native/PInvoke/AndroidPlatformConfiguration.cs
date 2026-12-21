using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke;

internal sealed class AndroidPlatformConfiguration : PlatformConfiguration
{
	private delegate void IntentHandlerInternal(IntPtr intent, IntPtr userData);

	private AndroidPlatformConfiguration(IntPtr selfPointer)
	{
		throw null;
	}

	internal void SetActivity(IntPtr activity)
	{
		throw null;
	}

	internal void SetOptionalIntentHandlerForUI(Action<IntPtr> intentHandler)
	{
		throw null;
	}

	internal void SetOptionalViewForPopups(IntPtr view)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	private static void InternalIntentHandler(IntPtr intent, IntPtr userData)
	{
		throw null;
	}

	internal static AndroidPlatformConfiguration Create()
	{
		throw null;
	}
}
