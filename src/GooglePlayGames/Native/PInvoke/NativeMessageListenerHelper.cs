using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeMessageListenerHelper : BaseReferenceHolder
{
	internal delegate void OnMessageReceived(long localClientId, string remoteEndpointId, byte[] data, bool isReliable);

	internal NativeMessageListenerHelper()
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal void SetOnMessageReceivedCallback(OnMessageReceived callback)
	{
		throw null;
	}

	private static void InternalOnMessageReceivedCallback(long id, string name, IntPtr data, UIntPtr dataLength, bool isReliable, IntPtr userData)
	{
		throw null;
	}

	internal void SetOnDisconnectedCallback(Action<long, string> callback)
	{
		throw null;
	}

	private static void InternalOnDisconnectedCallback(long id, string lostEndpointId, IntPtr userData)
	{
		throw null;
	}
}
