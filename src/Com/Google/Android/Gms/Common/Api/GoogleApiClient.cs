using System;
using Google.Developers;

namespace Com.Google.Android.Gms.Common.Api;

public class GoogleApiClient : JavaObjWrapper
{
	private const string CLASS_NAME = "com/google/android/gms/common/api/GoogleApiClient";

	public GoogleApiClient(IntPtr ptr)
	{
		throw null;
	}

	public GoogleApiClient()
	{
		throw null;
	}

	public object getContext()
	{
		throw null;
	}

	public void connect()
	{
		throw null;
	}

	public void disconnect()
	{
		throw null;
	}

	public void dump(string arg_string_1, object arg_object_2, object arg_object_3, string[] arg_string_4)
	{
		throw null;
	}

	public ConnectionResult blockingConnect(long arg_long_1, object arg_object_2)
	{
		throw null;
	}

	public ConnectionResult blockingConnect()
	{
		throw null;
	}

	public PendingResult<Status> clearDefaultAccountAndReconnect()
	{
		throw null;
	}

	public ConnectionResult getConnectionResult(object arg_object_1)
	{
		throw null;
	}

	public int getSessionId()
	{
		throw null;
	}

	public bool isConnecting()
	{
		throw null;
	}

	public bool isConnectionCallbacksRegistered(object arg_object_1)
	{
		throw null;
	}

	public bool isConnectionFailedListenerRegistered(object arg_object_1)
	{
		throw null;
	}

	public void reconnect()
	{
		throw null;
	}

	public void registerConnectionCallbacks(object arg_object_1)
	{
		throw null;
	}

	public void registerConnectionFailedListener(object arg_object_1)
	{
		throw null;
	}

	public void stopAutoManage(object arg_object_1)
	{
		throw null;
	}

	public void unregisterConnectionCallbacks(object arg_object_1)
	{
		throw null;
	}

	public void unregisterConnectionFailedListener(object arg_object_1)
	{
		throw null;
	}

	public bool hasConnectedApi(object arg_object_1)
	{
		throw null;
	}

	public object getLooper()
	{
		throw null;
	}

	public bool isConnected()
	{
		throw null;
	}
}
