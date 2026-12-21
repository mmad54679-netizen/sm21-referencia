using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeAppIdentifier : BaseReferenceHolder
{
	[PreserveSig]
	internal static extern IntPtr NearbyUtils_ConstructAppIdentifier(string appId);

	internal NativeAppIdentifier(IntPtr pointer)
	{
		throw null;
	}

	internal string Id()
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal static NativeAppIdentifier FromString(string appId)
	{
		throw null;
	}

	private UIntPtr _003CId_003Eb__2_0(byte[] out_arg, UIntPtr out_size)
	{
		throw null;
	}
}
