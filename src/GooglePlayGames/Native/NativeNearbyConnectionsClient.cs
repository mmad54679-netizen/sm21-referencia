using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native;

internal class NativeNearbyConnectionsClient : INearbyConnectionClient
{
	protected class OnGameThreadMessageListener : IMessageListener
	{
		private sealed class _003C_003Ec__DisplayClass2_0
		{
			public OnGameThreadMessageListener _003C_003E4__this;

			public string remoteEndpointId;

			public byte[] data;

			public bool isReliableMessage;

			public _003C_003Ec__DisplayClass2_0()
			{
				throw null;
			}

			internal void _003COnMessageReceived_003Eb__0()
			{
				throw null;
			}
		}

		private sealed class _003C_003Ec__DisplayClass3_0
		{
			public OnGameThreadMessageListener _003C_003E4__this;

			public string remoteEndpointId;

			public _003C_003Ec__DisplayClass3_0()
			{
				throw null;
			}

			internal void _003COnRemoteEndpointDisconnected_003Eb__0()
			{
				throw null;
			}
		}

		private readonly IMessageListener mListener;

		public OnGameThreadMessageListener(IMessageListener listener)
		{
			throw null;
		}

		public void OnMessageReceived(string remoteEndpointId, byte[] data, bool isReliableMessage)
		{
			throw null;
		}

		public void OnRemoteEndpointDisconnected(string remoteEndpointId)
		{
			throw null;
		}
	}

	protected class OnGameThreadDiscoveryListener : IDiscoveryListener
	{
		private sealed class _003C_003Ec__DisplayClass2_0
		{
			public OnGameThreadDiscoveryListener _003C_003E4__this;

			public EndpointDetails discoveredEndpoint;

			public _003C_003Ec__DisplayClass2_0()
			{
				throw null;
			}

			internal void _003COnEndpointFound_003Eb__0()
			{
				throw null;
			}
		}

		private sealed class _003C_003Ec__DisplayClass3_0
		{
			public OnGameThreadDiscoveryListener _003C_003E4__this;

			public string lostEndpointId;

			public _003C_003Ec__DisplayClass3_0()
			{
				throw null;
			}

			internal void _003COnEndpointLost_003Eb__0()
			{
				throw null;
			}
		}

		private readonly IDiscoveryListener mListener;

		public OnGameThreadDiscoveryListener(IDiscoveryListener listener)
		{
			throw null;
		}

		public void OnEndpointFound(EndpointDetails discoveredEndpoint)
		{
			throw null;
		}

		public void OnEndpointLost(string lostEndpointId)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public Action<AdvertisingResult> resultCallback;

		public Action<ConnectionRequest> requestCallback;

		public _003C_003Ec__DisplayClass7_0()
		{
			throw null;
		}

		internal void _003CStartAdvertising_003Eb__0(long localClientId, NativeStartAdvertisingResult result)
		{
			throw null;
		}

		internal void _003CStartAdvertising_003Eb__1(long localClientId, NativeConnectionRequest request)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass10_0
	{
		public Action<ConnectionResponse> responseCallback;

		public _003C_003Ec__DisplayClass10_0()
		{
			throw null;
		}

		internal void _003CSendConnectionRequest_003Eb__0(long localClientId, NativeConnectionResponse response)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public IMessageListener listener;

		public _003C_003Ec__DisplayClass11_0()
		{
			throw null;
		}

		internal void _003CToMessageListener_003Eb__0(long localClientId, string endpointId, byte[] data, bool isReliable)
		{
			throw null;
		}

		internal void _003CToMessageListener_003Eb__1(long localClientId, string endpointId)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass14_0
	{
		public IDiscoveryListener listener;

		public _003C_003Ec__DisplayClass14_0()
		{
			throw null;
		}

		internal void _003CToDiscoveryListener_003Eb__0(long localClientId, NativeEndpointDetails endpoint)
		{
			throw null;
		}

		internal void _003CToDiscoveryListener_003Eb__1(long localClientId, string lostEndpointId)
		{
			throw null;
		}
	}

	private readonly NearbyConnectionsManager mManager;

	internal NativeNearbyConnectionsClient(NearbyConnectionsManager manager)
	{
		throw null;
	}

	public int MaxUnreliableMessagePayloadLength()
	{
		throw null;
	}

	public int MaxReliableMessagePayloadLength()
	{
		throw null;
	}

	public void SendReliable(List<string> recipientEndpointIds, byte[] payload)
	{
		throw null;
	}

	public void SendUnreliable(List<string> recipientEndpointIds, byte[] payload)
	{
		throw null;
	}

	private void InternalSend(List<string> recipientEndpointIds, byte[] payload, bool isReliable)
	{
		throw null;
	}

	public void StartAdvertising(string name, List<string> appIdentifiers, TimeSpan? advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> requestCallback)
	{
		throw null;
	}

	private static long ToTimeoutMillis(TimeSpan? span)
	{
		throw null;
	}

	public void StopAdvertising()
	{
		throw null;
	}

	public void SendConnectionRequest(string name, string remoteEndpointId, byte[] payload, Action<ConnectionResponse> responseCallback, IMessageListener listener)
	{
		throw null;
	}

	private static NativeMessageListenerHelper ToMessageListener(IMessageListener listener)
	{
		throw null;
	}

	public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener)
	{
		throw null;
	}

	public void StartDiscovery(string serviceId, TimeSpan? advertisingTimeout, IDiscoveryListener listener)
	{
		throw null;
	}

	private static NativeEndpointDiscoveryListenerHelper ToDiscoveryListener(IDiscoveryListener listener)
	{
		throw null;
	}

	public void StopDiscovery(string serviceId)
	{
		throw null;
	}

	public void RejectConnectionRequest(string requestingEndpointId)
	{
		throw null;
	}

	public void DisconnectFromEndpoint(string remoteEndpointId)
	{
		throw null;
	}

	public void StopAllConnections()
	{
		throw null;
	}

	public string GetAppBundleId()
	{
		throw null;
	}

	public string GetServiceId()
	{
		throw null;
	}
}
