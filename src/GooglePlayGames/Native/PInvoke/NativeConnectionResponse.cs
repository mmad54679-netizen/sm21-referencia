using System;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeConnectionResponse : BaseReferenceHolder
{
	internal NativeConnectionResponse(IntPtr pointer)
	{
		throw null;
	}

	internal string RemoteEndpointId()
	{
		throw null;
	}

	internal NearbyConnectionTypes.ConnectionResponse_ResponseCode ResponseCode()
	{
		throw null;
	}

	internal byte[] Payload()
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal ConnectionResponse AsResponse(long localClientId)
	{
		throw null;
	}

	internal static NativeConnectionResponse FromPointer(IntPtr pointer)
	{
		throw null;
	}

	private UIntPtr _003CRemoteEndpointId_003Eb__1_0(byte[] out_arg, UIntPtr out_size)
	{
		throw null;
	}

	private UIntPtr _003CPayload_003Eb__3_0(byte[] out_arg, UIntPtr out_size)
	{
		throw null;
	}
}
