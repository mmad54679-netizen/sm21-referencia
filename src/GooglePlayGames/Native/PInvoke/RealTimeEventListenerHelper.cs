using System;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke;

internal class RealTimeEventListenerHelper : BaseReferenceHolder
{
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		public Action<NativeRealTimeRoom> callback;

		public _003C_003Ec__DisplayClass15_0()
		{
			throw null;
		}

		internal void _003CToCallbackPointer_003Eb__0(IntPtr result)
		{
			throw null;
		}
	}

	internal RealTimeEventListenerHelper(IntPtr selfPointer)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal RealTimeEventListenerHelper SetOnRoomStatusChangedCallback(Action<NativeRealTimeRoom> callback)
	{
		throw null;
	}

	internal static void InternalOnRoomStatusChangedCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal RealTimeEventListenerHelper SetOnRoomConnectedSetChangedCallback(Action<NativeRealTimeRoom> callback)
	{
		throw null;
	}

	internal static void InternalOnRoomConnectedSetChangedCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal RealTimeEventListenerHelper SetOnP2PConnectedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant> callback)
	{
		throw null;
	}

	internal static void InternalOnP2PConnectedCallback(IntPtr room, IntPtr participant, IntPtr data)
	{
		throw null;
	}

	internal RealTimeEventListenerHelper SetOnP2PDisconnectedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant> callback)
	{
		throw null;
	}

	internal static void InternalOnP2PDisconnectedCallback(IntPtr room, IntPtr participant, IntPtr data)
	{
		throw null;
	}

	internal RealTimeEventListenerHelper SetOnParticipantStatusChangedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant> callback)
	{
		throw null;
	}

	internal static void InternalOnParticipantStatusChangedCallback(IntPtr room, IntPtr participant, IntPtr data)
	{
		throw null;
	}

	internal static void PerformRoomAndParticipantCallback(string callbackName, IntPtr room, IntPtr participant, IntPtr data)
	{
		throw null;
	}

	internal RealTimeEventListenerHelper SetOnDataReceivedCallback(Action<NativeRealTimeRoom, MultiplayerParticipant, byte[], bool> callback)
	{
		throw null;
	}

	internal static void InternalOnDataReceived(IntPtr room, IntPtr participant, IntPtr data, UIntPtr dataLength, bool isReliable, IntPtr userData)
	{
		throw null;
	}

	private static IntPtr ToCallbackPointer(Action<NativeRealTimeRoom> callback)
	{
		throw null;
	}

	internal static RealTimeEventListenerHelper Create()
	{
		throw null;
	}
}
