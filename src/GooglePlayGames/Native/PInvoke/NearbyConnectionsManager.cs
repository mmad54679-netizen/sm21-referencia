using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace GooglePlayGames.Native.PInvoke;

internal class NearbyConnectionsManager : BaseReferenceHolder
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<NativeAppIdentifier, IntPtr> _003C_003E9__5_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal IntPtr _003CStartAdvertising_003Eb__5_0(NativeAppIdentifier id)
		{
			throw null;
		}
	}

	private static readonly string sServiceId;

	public string AppBundleId
	{
		get
		{
			throw null;
		}
	}

	public static string ServiceId
	{
		get
		{
			throw null;
		}
	}

	internal NearbyConnectionsManager(IntPtr selfPointer)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	internal void SendUnreliable(string remoteEndpointId, byte[] payload)
	{
		throw null;
	}

	internal void SendReliable(string remoteEndpointId, byte[] payload)
	{
		throw null;
	}

	internal void StartAdvertising(string name, List<NativeAppIdentifier> appIds, long advertisingDuration, Action<long, NativeStartAdvertisingResult> advertisingCallback, Action<long, NativeConnectionRequest> connectionRequestCallback)
	{
		throw null;
	}

	private static void InternalStartAdvertisingCallback(long id, IntPtr result, IntPtr userData)
	{
		throw null;
	}

	private static void InternalConnectionRequestCallback(long id, IntPtr result, IntPtr userData)
	{
		throw null;
	}

	internal void StopAdvertising()
	{
		throw null;
	}

	internal void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<long, NativeConnectionResponse> callback, NativeMessageListenerHelper listener)
	{
		throw null;
	}

	private static void InternalConnectResponseCallback(long localClientId, IntPtr response, IntPtr userData)
	{
		throw null;
	}

	internal void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, NativeMessageListenerHelper listener)
	{
		throw null;
	}

	internal void DisconnectFromEndpoint(string remoteEndpointId)
	{
		throw null;
	}

	internal void StopAllConnections()
	{
		throw null;
	}

	internal void StartDiscovery(string serviceId, long duration, NativeEndpointDiscoveryListenerHelper listener)
	{
		throw null;
	}

	internal void StopDiscovery(string serviceId)
	{
		throw null;
	}

	internal void RejectConnectionRequest(string remoteEndpointId)
	{
		throw null;
	}

	internal void Shutdown()
	{
		throw null;
	}

	internal static string ReadServiceId()
	{
		throw null;
	}

	static NearbyConnectionsManager()
	{
		throw null;
	}
}
