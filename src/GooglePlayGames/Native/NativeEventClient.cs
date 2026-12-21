using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.Events;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native;

internal class NativeEventClient : IEventsClient
{
	private sealed class _003C_003Ec__DisplayClass2_0
	{
		public Action<ResponseStatus, List<IEvent>> callback;

		public _003C_003Ec__DisplayClass2_0()
		{
			throw null;
		}

		internal void _003CFetchAllEvents_003Eb__0(EventManager.FetchAllResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass3_0
	{
		public Action<ResponseStatus, IEvent> callback;

		public _003C_003Ec__DisplayClass3_0()
		{
			throw null;
		}

		internal void _003CFetchEvent_003Eb__0(EventManager.FetchResponse response)
		{
			throw null;
		}
	}

	private readonly EventManager mEventManager;

	internal NativeEventClient(EventManager manager)
	{
		throw null;
	}

	public void FetchAllEvents(DataSource source, Action<ResponseStatus, List<IEvent>> callback)
	{
		throw null;
	}

	public void FetchEvent(DataSource source, string eventId, Action<ResponseStatus, IEvent> callback)
	{
		throw null;
	}

	public void IncrementEvent(string eventId, uint stepsToIncrement)
	{
		throw null;
	}
}
