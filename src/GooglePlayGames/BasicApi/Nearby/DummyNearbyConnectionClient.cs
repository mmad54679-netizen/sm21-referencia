using System;
using System.Collections.Generic;

namespace GooglePlayGames.BasicApi.Nearby;

public class DummyNearbyConnectionClient : INearbyConnectionClient
{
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

	public void StartAdvertising(string name, List<string> appIdentifiers, TimeSpan? advertisingDuration, Action<AdvertisingResult> resultCallback, Action<ConnectionRequest> connectionRequestCallback)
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

	public void AcceptConnectionRequest(string remoteEndpointId, byte[] payload, IMessageListener listener)
	{
		throw null;
	}

	public void StartDiscovery(string serviceId, TimeSpan? advertisingTimeout, IDiscoveryListener listener)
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

	public string LocalEndpointId()
	{
		throw null;
	}

	public string LocalDeviceId()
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

	public DummyNearbyConnectionClient()
	{
		throw null;
	}
}
