using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeEndpointDiscoveryListenerHelper : BaseReferenceHolder
{
	internal NativeEndpointDiscoveryListenerHelper()
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal void SetOnEndpointFound(Action<long, NativeEndpointDetails> callback)
	{
		throw null;
	}

	private static void InternalOnEndpointFoundCallback(long id, IntPtr data, IntPtr userData)
	{
		throw null;
	}

	internal void SetOnEndpointLostCallback(Action<long, string> callback)
	{
		throw null;
	}

	private static void InternalOnEndpointLostCallback(long id, string lostEndpointId, IntPtr userData)
	{
		throw null;
	}
}
