using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class EventManager
{
	internal class FetchResponse : BaseReferenceHolder
	{
		internal FetchResponse(IntPtr selfPointer)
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

		internal NativeEvent Data()
		{
			throw null;
		}

		protected override void CallDispose(HandleRef selfPointer)
		{
			throw null;
		}

		internal static FetchResponse FromPointer(IntPtr pointer)
		{
			throw null;
		}
	}

	internal class FetchAllResponse : BaseReferenceHolder
	{
		[Serializable]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9;

			public static Func<IntPtr, NativeEvent> _003C_003E9__2_1;

			static _003C_003Ec()
			{
				throw null;
			}

			public _003C_003Ec()
			{
				throw null;
			}

			internal NativeEvent _003CData_003Eb__2_1(IntPtr ptr)
			{
				throw null;
			}
		}

		internal FetchAllResponse(IntPtr selfPointer)
		{
			throw null;
		}

		internal CommonErrorStatus.ResponseStatus ResponseStatus()
		{
			throw null;
		}

		internal List<NativeEvent> Data()
		{
			throw null;
		}

		internal bool RequestSucceeded()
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

		private UIntPtr _003CData_003Eb__2_0(IntPtr[] out_arg, UIntPtr out_size)
		{
			throw null;
		}
	}

	private readonly GameServices mServices;

	internal EventManager(GameServices services)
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

	internal void Fetch(Types.DataSource source, string eventId, Action<FetchResponse> callback)
	{
		throw null;
	}

	internal static void InternalFetchCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void Increment(string eventId, uint steps)
	{
		throw null;
	}
}
