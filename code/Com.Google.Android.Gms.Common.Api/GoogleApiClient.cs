// namespace: Com.Google.Android.Gms.Common.Api
// kind: class
// source: dump.cs lines 556092-556169

public class GoogleApiClient : JavaObjWrapper // TypeDefIndex: 11025
{
	// Fields
	private const string CLASS_NAME = "com/google/android/gms/common/api/GoogleApiClient";

	// Methods

	// RVA: 0x1849A74 Offset: 0x1849A74 VA: 0x1849A74
	public void .ctor(IntPtr ptr) { }

	// RVA: 0x1849A7C Offset: 0x1849A7C VA: 0x1849A7C
	public void .ctor() { }

	// RVA: 0x1849AD0 Offset: 0x1849AD0 VA: 0x1849AD0
	public object getContext() { }

	// RVA: 0x1849BCC Offset: 0x1849BCC VA: 0x1849BCC
	public void connect() { }

	// RVA: 0x1849CC0 Offset: 0x1849CC0 VA: 0x1849CC0
	public void disconnect() { }

	// RVA: 0x1849DB4 Offset: 0x1849DB4 VA: 0x1849DB4
	public void dump(string arg_string_1, object arg_object_2, object arg_object_3, string[] arg_string_4) { }

	// RVA: 0x1849F0C Offset: 0x1849F0C VA: 0x1849F0C
	public ConnectionResult blockingConnect(long arg_long_1, object arg_object_2) { }

	// RVA: 0x184A034 Offset: 0x184A034 VA: 0x184A034
	public ConnectionResult blockingConnect() { }

	// RVA: 0x184A130 Offset: 0x184A130 VA: 0x184A130
	public PendingResult<Status> clearDefaultAccountAndReconnect() { }

	// RVA: 0x184A22C Offset: 0x184A22C VA: 0x184A22C
	public ConnectionResult getConnectionResult(object arg_object_1) { }

	// RVA: 0x184A300 Offset: 0x184A300 VA: 0x184A300
	public int getSessionId() { }

	// RVA: 0x184A3FC Offset: 0x184A3FC VA: 0x184A3FC
	public bool isConnecting() { }

	// RVA: 0x184A4F8 Offset: 0x184A4F8 VA: 0x184A4F8
	public bool isConnectionCallbacksRegistered(object arg_object_1) { }

	// RVA: 0x184A5CC Offset: 0x184A5CC VA: 0x184A5CC
	public bool isConnectionFailedListenerRegistered(object arg_object_1) { }

	// RVA: 0x184A6A0 Offset: 0x184A6A0 VA: 0x184A6A0
	public void reconnect() { }

	// RVA: 0x184A794 Offset: 0x184A794 VA: 0x184A794
	public void registerConnectionCallbacks(object arg_object_1) { }

	// RVA: 0x184A860 Offset: 0x184A860 VA: 0x184A860
	public void registerConnectionFailedListener(object arg_object_1) { }

	// RVA: 0x184A92C Offset: 0x184A92C VA: 0x184A92C
	public void stopAutoManage(object arg_object_1) { }

	// RVA: 0x184A9F8 Offset: 0x184A9F8 VA: 0x184A9F8
	public void unregisterConnectionCallbacks(object arg_object_1) { }

	// RVA: 0x184AAC4 Offset: 0x184AAC4 VA: 0x184AAC4
	public void unregisterConnectionFailedListener(object arg_object_1) { }

	// RVA: 0x184AB90 Offset: 0x184AB90 VA: 0x184AB90
	public bool hasConnectedApi(object arg_object_1) { }

	// RVA: 0x184AC64 Offset: 0x184AC64 VA: 0x184AC64
	public object getLooper() { }

	// RVA: 0x184AD60 Offset: 0x184AD60 VA: 0x184AD60
	public bool isConnected() { }
}

// Namespace: Com.Google.Android.Gms.Common.Api
