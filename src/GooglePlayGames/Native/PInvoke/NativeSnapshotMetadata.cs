using System;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.SavedGame;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeSnapshotMetadata : BaseReferenceHolder, ISavedGameMetadata
{
	public bool IsOpen
	{
		get
		{
			throw null;
		}
	}

	public string Filename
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

	public string CoverImageURL
	{
		get
		{
			throw null;
		}
	}

	public TimeSpan TotalTimePlayed
	{
		get
		{
			throw null;
		}
	}

	public DateTime LastModifiedTimestamp
	{
		get
		{
			throw null;
		}
	}

	internal NativeSnapshotMetadata(IntPtr selfPointer)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	private UIntPtr _003Cget_Filename_003Eb__4_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}

	private UIntPtr _003Cget_Description_003Eb__6_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}

	private UIntPtr _003Cget_CoverImageURL_003Eb__8_0(byte[] out_string, UIntPtr out_size)
	{
		throw null;
	}
}
