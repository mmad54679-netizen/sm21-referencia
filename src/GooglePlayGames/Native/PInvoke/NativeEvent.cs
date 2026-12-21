using System;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.Events;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeEvent : BaseReferenceHolder, IEvent
{
	public string Id
	{
		get
		{
			throw null;
		}
	}

	public string Name
	{
		get
		{
			throw null;
		}
	}

	public string Description
	{
		get
		{
			throw null;
		}
	}

	public string ImageUrl
	{
		get
		{
			throw null;
		}
	}

	public ulong CurrentCount
	{
		get
		{
			throw null;
		}
	}

	public EventVisibility Visibility
	{
		get
		{
			throw null;
		}
	}

	internal NativeEvent(IntPtr selfPointer)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}

	private UIntPtr _003Cget_Id_003Eb__2_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}

	private UIntPtr _003Cget_Name_003Eb__4_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}

	private UIntPtr _003Cget_Description_003Eb__6_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}

	private UIntPtr _003Cget_ImageUrl_003Eb__8_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}
}
