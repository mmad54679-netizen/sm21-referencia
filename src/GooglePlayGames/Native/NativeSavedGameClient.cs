using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native;

internal class NativeSavedGameClient : ISavedGameClient
{
	private class NativeConflictResolver : IConflictResolver
	{
		private readonly GooglePlayGames.Native.PInvoke.SnapshotManager mManager;

		private readonly string mConflictId;

		private readonly NativeSnapshotMetadata mOriginal;

		private readonly NativeSnapshotMetadata mUnmerged;

		private readonly Action<SavedGameRequestStatus, ISavedGameMetadata> mCompleteCallback;

		private readonly Action mRetryFileOpen;

		internal NativeConflictResolver(GooglePlayGames.Native.PInvoke.SnapshotManager manager, string conflictId, NativeSnapshotMetadata original, NativeSnapshotMetadata unmerged, Action<SavedGameRequestStatus, ISavedGameMetadata> completeCallback, Action retryOpen)
		{
			throw null;
		}

		public void ResolveConflict(ISavedGameMetadata chosenMetadata, SavedGameMetadataUpdate metadataUpdate, byte[] updatedData)
		{
			throw null;
		}

		public void ChooseMetadata(ISavedGameMetadata chosenMetadata)
		{
			throw null;
		}

		private void _003CResolveConflict_003Eb__7_0(GooglePlayGames.Native.PInvoke.SnapshotManager.OpenResponse response)
		{
			throw null;
		}

		private void _003CChooseMetadata_003Eb__8_0(GooglePlayGames.Native.PInvoke.SnapshotManager.OpenResponse response)
		{
			throw null;
		}
	}

	private class Prefetcher
	{
		[Serializable]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9;

			public static Action<SavedGameRequestStatus, ISavedGameMetadata> _003C_003E9__8_0;

			public static Action<SavedGameRequestStatus, ISavedGameMetadata> _003C_003E9__9_0;

			static _003C_003Ec()
			{
				throw null;
			}

			public _003C_003Ec()
			{
				throw null;
			}

			internal void _003COnOriginalDataRead_003Eb__8_0(SavedGameRequestStatus _003Cp0_003E, ISavedGameMetadata _003Cp1_003E)
			{
				throw null;
			}

			internal void _003COnUnmergedDataRead_003Eb__9_0(SavedGameRequestStatus _003Cp0_003E, ISavedGameMetadata _003Cp1_003E)
			{
				throw null;
			}
		}

		private readonly object mLock;

		private bool mOriginalDataFetched;

		private byte[] mOriginalData;

		private bool mUnmergedDataFetched;

		private byte[] mUnmergedData;

		private Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback;

		private readonly Action<byte[], byte[]> mDataFetchedCallback;

		internal Prefetcher(Action<byte[], byte[]> dataFetchedCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
		{
			throw null;
		}

		internal void OnOriginalDataRead(GooglePlayGames.Native.PInvoke.SnapshotManager.ReadResponse readResponse)
		{
			throw null;
		}

		internal void OnUnmergedDataRead(GooglePlayGames.Native.PInvoke.SnapshotManager.ReadResponse readResponse)
		{
			throw null;
		}

		private void MaybeProceed()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public ConflictResolutionStrategy resolutionStrategy;

		public Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback;

		public _003C_003Ec__DisplayClass3_0()
		{
			throw null;
		}

		internal void _003COpenWithAutomaticConflictResolution_003Eb__0(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public ConflictCallback conflictCallback;

		public _003C_003Ec__DisplayClass6_0()
		{
			throw null;
		}

		internal void _003CToOnGameThread_003Eb__0(IConflictResolver resolver, ISavedGameMetadata original, byte[] originalData, ISavedGameMetadata unmerged, byte[] unmergedData)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass6_1
	{
		public IConflictResolver resolver;

		public ISavedGameMetadata original;

		public byte[] originalData;

		public ISavedGameMetadata unmerged;

		public byte[] unmergedData;

		public _003C_003Ec__DisplayClass6_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass6_1()
		{
			throw null;
		}

		internal void _003CToOnGameThread_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback;

		public NativeSavedGameClient _003C_003E4__this;

		public string filename;

		public DataSource source;

		public ConflictResolutionStrategy resolutionStrategy;

		public bool prefetchDataOnConflict;

		public ConflictCallback conflictCallback;

		public Action _003C_003E9__1;

		public _003C_003Ec__DisplayClass8_0()
		{
			throw null;
		}

		internal void _003CInternalOpen_003Eb__0(GooglePlayGames.Native.PInvoke.SnapshotManager.OpenResponse response)
		{
			throw null;
		}

		internal void _003CInternalOpen_003Eb__1()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass8_1
	{
		public NativeConflictResolver resolver;

		public NativeSnapshotMetadata original;

		public NativeSnapshotMetadata unmerged;

		public _003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass8_1()
		{
			throw null;
		}

		internal void _003CInternalOpen_003Eb__2(byte[] originalData, byte[] unmergedData)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public Action<SavedGameRequestStatus, byte[]> completedCallback;

		public _003C_003Ec__DisplayClass9_0()
		{
			throw null;
		}

		internal void _003CReadBinaryData_003Eb__0(GooglePlayGames.Native.PInvoke.SnapshotManager.ReadResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public Action<SelectUIStatus, ISavedGameMetadata> callback;

		public _003C_003Ec__DisplayClass10_0()
		{
			throw null;
		}

		internal void _003CShowSelectSavedGameUI_003Eb__0(GooglePlayGames.Native.PInvoke.SnapshotManager.SnapshotSelectUIResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public Action<SavedGameRequestStatus, ISavedGameMetadata> callback;

		public _003C_003Ec__DisplayClass11_0()
		{
			throw null;
		}

		internal void _003CCommitUpdate_003Eb__0(GooglePlayGames.Native.PInvoke.SnapshotManager.CommitResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public Action<SavedGameRequestStatus, List<ISavedGameMetadata>> callback;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}

		internal void _003CFetchAllSavedGames_003Eb__0(GooglePlayGames.Native.PInvoke.SnapshotManager.FetchAllResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass22_0<T1, T2>
	{
		public Action<T1, T2> toConvert;

		public _003C_003Ec__DisplayClass22_0()
		{
			throw null;
		}

		internal void _003CToOnGameThread_003Eb__0(T1 val1, T2 val2)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass22_1<T1, T2>
	{
		public T1 val1;

		public T2 val2;

		public _003C_003Ec__DisplayClass22_0<T1, T2> CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass22_1()
		{
			throw null;
		}

		internal void _003CToOnGameThread_003Eb__1()
		{
			throw null;
		}
	}

	private static readonly Regex ValidFilenameRegex;

	private readonly GooglePlayGames.Native.PInvoke.SnapshotManager mSnapshotManager;

	internal NativeSavedGameClient(GooglePlayGames.Native.PInvoke.SnapshotManager manager)
	{
		throw null;
	}

	public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
	{
		throw null;
	}

	public void OpenWithAutomaticConflictResolution(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
	{
		throw null;
	}

	private ConflictCallback ToOnGameThread(ConflictCallback conflictCallback)
	{
		throw null;
	}

	public void OpenWithManualConflictResolution(string filename, DataSource source, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
	{
		throw null;
	}

	private void InternalOpen(string filename, DataSource source, ConflictResolutionStrategy resolutionStrategy, bool prefetchDataOnConflict, ConflictCallback conflictCallback, Action<SavedGameRequestStatus, ISavedGameMetadata> completedCallback)
	{
		throw null;
	}

	public void ReadBinaryData(ISavedGameMetadata metadata, Action<SavedGameRequestStatus, byte[]> completedCallback)
	{
		throw null;
	}

	public void ShowSelectSavedGameUI(string uiTitle, uint maxDisplayedSavedGames, bool showCreateSaveUI, bool showDeleteSaveUI, Action<SelectUIStatus, ISavedGameMetadata> callback)
	{
		throw null;
	}

	public void CommitUpdate(ISavedGameMetadata metadata, SavedGameMetadataUpdate updateForMetadata, byte[] updatedBinaryData, Action<SavedGameRequestStatus, ISavedGameMetadata> callback)
	{
		throw null;
	}

	public void FetchAllSavedGames(DataSource source, Action<SavedGameRequestStatus, List<ISavedGameMetadata>> callback)
	{
		throw null;
	}

	public void Delete(ISavedGameMetadata metadata)
	{
		throw null;
	}

	internal static bool IsValidFilename(string filename)
	{
		throw null;
	}

	private static Types.SnapshotConflictPolicy AsConflictPolicy(ConflictResolutionStrategy strategy)
	{
		throw null;
	}

	private static SavedGameRequestStatus AsRequestStatus(CommonErrorStatus.SnapshotOpenStatus status)
	{
		throw null;
	}

	private static Types.DataSource AsDataSource(DataSource source)
	{
		throw null;
	}

	private static SavedGameRequestStatus AsRequestStatus(CommonErrorStatus.ResponseStatus status)
	{
		throw null;
	}

	private static SelectUIStatus AsUIStatus(CommonErrorStatus.UIStatus uiStatus)
	{
		throw null;
	}

	private static NativeSnapshotMetadataChange AsMetadataChange(SavedGameMetadataUpdate update)
	{
		throw null;
	}

	private static Action<T1, T2> ToOnGameThread<T1, T2>(Action<T1, T2> toConvert)
	{
		throw null;
	}

	static NativeSavedGameClient()
	{
		throw null;
	}
}
