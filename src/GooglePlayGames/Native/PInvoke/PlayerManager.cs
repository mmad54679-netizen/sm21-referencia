using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Multiplayer;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class PlayerManager
{
	internal class FetchListResponse : BaseReferenceHolder, IEnumerable<NativePlayer>, IEnumerable
	{
		internal FetchListResponse(IntPtr selfPointer)
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.ResponseStatus Status()
		{
			throw null;
		}

		public IEnumerator<NativePlayer> GetEnumerator()
		{
			throw null;
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw null;
		}

		internal UIntPtr Length()
		{
			throw null;
		}

		internal NativePlayer GetElement(UIntPtr index)
		{
			throw null;
		}

		internal static FetchListResponse FromPointer(IntPtr selfPointer)
		{
			throw null;
		}

		private NativePlayer _003CGetEnumerator_003Eb__3_0(UIntPtr index)
		{
			throw null;
		}
	}

	internal class FetchResponseCollector
	{
		internal int pendingCount;

		internal List<NativePlayer> results;

		internal Action<NativePlayer[]> callback;

		public FetchResponseCollector()
		{
			throw null;
		}
	}

	internal class FetchResponse : BaseReferenceHolder
	{
		internal FetchResponse(IntPtr selfPointer)
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal NativePlayer GetPlayer()
		{
			throw null;
		}

		internal CommonErrorStatus.ResponseStatus Status()
		{
			throw null;
		}

		internal static FetchResponse FromPointer(IntPtr selfPointer)
		{
			throw null;
		}
	}

	internal class FetchSelfResponse : BaseReferenceHolder
	{
		internal FetchSelfResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.ResponseStatus Status()
		{
			throw null;
		}

		internal NativePlayer Self()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static FetchSelfResponse FromPointer(IntPtr selfPointer)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public PlayerManager _003C_003E4__this;

		public FetchResponseCollector coll;

		public Action<FetchResponse> _003C_003E9__0;

		public _003C_003Ec__DisplayClass4_0()
		{
			throw null;
		}

		internal void _003CFetchList_003Eb__0(FetchResponse rsp)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public PlayerManager _003C_003E4__this;

		public Action<ResponseStatus, List<GooglePlayGames.BasicApi.Multiplayer.Player>> callback;

		public _003C_003Ec__DisplayClass7_0()
		{
			throw null;
		}

		internal void _003CFetchFriends_003Eb__0(FetchListResponse rsp)
		{
			throw null;
		}
	}

	private readonly GameServices mGameServices;

	internal PlayerManager(GameServices services)
	{
		throw null;
	}

	internal void FetchSelf(Action<FetchSelfResponse> callback)
	{
		throw null;
	}

	private static void InternalFetchSelfCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void FetchList(string[] userIds, Action<NativePlayer[]> callback)
	{
		throw null;
	}

	private static void InternalFetchCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void HandleFetchResponse(FetchResponseCollector collector, FetchResponse resp)
	{
		throw null;
	}

	internal void FetchFriends(Action<ResponseStatus, List<GooglePlayGames.BasicApi.Multiplayer.Player>> callback)
	{
		throw null;
	}

	private static void InternalFetchConnectedCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void HandleFetchCollected(FetchListResponse rsp, Action<ResponseStatus, List<GooglePlayGames.BasicApi.Multiplayer.Player>> callback)
	{
		throw null;
	}
}
