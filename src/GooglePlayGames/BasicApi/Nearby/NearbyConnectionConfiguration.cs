using System;

namespace GooglePlayGames.BasicApi.Nearby;

public struct NearbyConnectionConfiguration
{
	public const int MaxUnreliableMessagePayloadLength = 1168;

	public const int MaxReliableMessagePayloadLength = 4096;

	private readonly Action<InitializationStatus> mInitializationCallback;

	private readonly long mLocalClientId;

	public long LocalClientId
	{
		get
		{
			throw null;
		}
	}

	public Action<InitializationStatus> InitializationCallback
	{
		get
		{
			throw null;
		}
	}

	public NearbyConnectionConfiguration(Action<InitializationStatus> callback, long localClientId)
	{
		throw null;
	}
}
