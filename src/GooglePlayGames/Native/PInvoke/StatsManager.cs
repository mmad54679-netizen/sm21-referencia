using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class StatsManager
{
	internal class FetchForPlayerResponse : BaseReferenceHolder
	{
		internal FetchForPlayerResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.ResponseStatus Status()
		{
			throw null;
		}

		internal NativePlayerStats PlayerStats()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static FetchForPlayerResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}
	}

	private readonly GameServices mServices;

	internal StatsManager(GameServices services)
	{
		throw null;
	}

	internal void FetchForPlayer(Action<FetchForPlayerResponse> callback)
	{
		throw null;
	}

	private static void InternalFetchForPlayerCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}
}
