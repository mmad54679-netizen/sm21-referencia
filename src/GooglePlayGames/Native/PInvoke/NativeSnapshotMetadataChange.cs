using System;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi.SavedGame;

namespace GooglePlayGames.Native.PInvoke;

internal class NativeSnapshotMetadataChange : BaseReferenceHolder
{
	internal class Builder : BaseReferenceHolder
	{
		internal Builder()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal Builder SetDescription(string description)
		{
			throw null;
		}

		internal Builder SetPlayedTime(ulong playedTime)
		{
			throw null;
		}

		internal Builder SetCoverImageFromPngData(byte[] pngData)
		{
			throw null;
		}

		internal Builder From(SavedGameMetadataUpdate update)
		{
			throw null;
		}

		internal NativeSnapshotMetadataChange Build()
		{
			throw null;
		}
	}

	internal NativeSnapshotMetadataChange(IntPtr selfPointer)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal static NativeSnapshotMetadataChange FromPointer(IntPtr pointer)
	{
		throw null;
	}
}
