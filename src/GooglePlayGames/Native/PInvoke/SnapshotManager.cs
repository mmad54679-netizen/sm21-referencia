using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class SnapshotManager
{
	internal class OpenResponse : BaseReferenceHolder
	{
		internal OpenResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal bool RequestSucceeded()
		{
			throw null;
		}

		internal CommonErrorStatus.SnapshotOpenStatus ResponseStatus()
		{
			throw null;
		}

		internal string ConflictId()
		{
			throw null;
		}

		internal NativeSnapshotMetadata Data()
		{
			throw null;
		}

		internal NativeSnapshotMetadata ConflictOriginal()
		{
			throw null;
		}

		internal NativeSnapshotMetadata ConflictUnmerged()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static OpenResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}

		private UIntPtr _003CConflictId_003Eb__3_0(byte[] out_string, UIntPtr out_size)
		{
			throw null;
		}
	}

	internal class FetchAllResponse : BaseReferenceHolder
	{
		internal FetchAllResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.ResponseStatus ResponseStatus()
		{
			throw null;
		}

		internal bool RequestSucceeded()
		{
			throw null;
		}

		internal IEnumerable<NativeSnapshotMetadata> Data()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static FetchAllResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}

		private NativeSnapshotMetadata _003CData_003Eb__3_0(UIntPtr index)
		{
			throw null;
		}
	}

	internal class CommitResponse : BaseReferenceHolder
	{
		internal CommitResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.ResponseStatus ResponseStatus()
		{
			throw null;
		}

		internal bool RequestSucceeded()
		{
			throw null;
		}

		internal NativeSnapshotMetadata Data()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static CommitResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}
	}

	internal class ReadResponse : BaseReferenceHolder
	{
		internal ReadResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.ResponseStatus ResponseStatus()
		{
			throw null;
		}

		internal bool RequestSucceeded()
		{
			throw null;
		}

		internal byte[] Data()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static ReadResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}

		private UIntPtr _003CData_003Eb__3_0(byte[] out_bytes, UIntPtr out_size)
		{
			throw null;
		}
	}

	internal class SnapshotSelectUIResponse : BaseReferenceHolder
	{
		internal SnapshotSelectUIResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.UIStatus RequestStatus()
		{
			throw null;
		}

		internal bool RequestSucceeded()
		{
			throw null;
		}

		internal NativeSnapshotMetadata Data()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static SnapshotSelectUIResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}
	}

	private readonly GameServices mServices;

	internal SnapshotManager(GameServices services)
	{
		throw null;
	}

	internal void FetchAll(Types.DataSource source, Action<FetchAllResponse> callback)
	{
		throw null;
	}

	internal static void InternalFetchAllCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void SnapshotSelectUI(bool allowCreate, bool allowDelete, uint maxSnapshots, string uiTitle, Action<SnapshotSelectUIResponse> callback)
	{
		throw null;
	}

	internal static void InternalSnapshotSelectUICallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void Open(string fileName, Types.DataSource source, Types.SnapshotConflictPolicy conflictPolicy, Action<OpenResponse> callback)
	{
		throw null;
	}

	internal static void InternalOpenCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void Commit(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, byte[] updatedData, Action<CommitResponse> callback)
	{
		throw null;
	}

	internal void Resolve(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, string conflictId, Action<OpenResponse> callback)
	{
		throw null;
	}

	internal void Resolve(NativeSnapshotMetadata metadata, NativeSnapshotMetadataChange metadataChange, string conflictId, byte[] updatedData, Action<OpenResponse> callback)
	{
		throw null;
	}

	internal static void InternalCommitCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void Delete(NativeSnapshotMetadata metadata)
	{
		throw null;
	}

	internal void Read(NativeSnapshotMetadata metadata, Action<ReadResponse> callback)
	{
		throw null;
	}

	internal static void InternalReadCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}
}
