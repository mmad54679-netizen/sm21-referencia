namespace GooglePlayGames.BasicApi.Nearby;

public struct ConnectionResponse
{
	public enum Status
	{
		Accepted,
		Rejected,
		ErrorInternal,
		ErrorNetworkNotConnected,
		ErrorEndpointNotConnected,
		ErrorAlreadyConnected
	}

	private static readonly byte[] EmptyPayload;

	private readonly long mLocalClientId;

	private readonly string mRemoteEndpointId;

	private readonly Status mResponseStatus;

	private readonly byte[] mPayload;

	public long LocalClientId
	{
		get
		{
			throw null;
		}
	}

	public string RemoteEndpointId
	{
		get
		{
			throw null;
		}
	}

	public Status ResponseStatus
	{
		get
		{
			throw null;
		}
	}

	public byte[] Payload
	{
		get
		{
			throw null;
		}
	}

	private ConnectionResponse(long localClientId, string remoteEndpointId, Status code, byte[] payload)
	{
		throw null;
	}

	public static ConnectionResponse Rejected(long localClientId, string remoteEndpointId)
	{
		throw null;
	}

	public static ConnectionResponse NetworkNotConnected(long localClientId, string remoteEndpointId)
	{
		throw null;
	}

	public static ConnectionResponse InternalError(long localClientId, string remoteEndpointId)
	{
		throw null;
	}

	public static ConnectionResponse EndpointNotConnected(long localClientId, string remoteEndpointId)
	{
		throw null;
	}

	public static ConnectionResponse Accepted(long localClientId, string remoteEndpointId, byte[] payload)
	{
		throw null;
	}

	public static ConnectionResponse AlreadyConnected(long localClientId, string remoteEndpointId)
	{
		throw null;
	}

	static ConnectionResponse()
	{
		throw null;
	}
}
