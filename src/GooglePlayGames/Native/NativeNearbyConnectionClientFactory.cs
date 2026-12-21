using System;
using GooglePlayGames.BasicApi.Nearby;
using GooglePlayGames.Native.Cwrapper;
using GooglePlayGames.Native.PInvoke;

namespace GooglePlayGames.Native;

public class NativeNearbyConnectionClientFactory
{
	private static NearbyConnectionsManager sManager;

	private static Action<INearbyConnectionClient> sCreationCallback;

	internal static NearbyConnectionsManager GetManager()
	{
		throw null;
	}

	public static void Create(Action<INearbyConnectionClient> callback)
	{
		throw null;
	}

	internal static void InitializeFactory()
	{
		throw null;
	}

	internal static void OnManagerInitialized(NearbyConnectionsStatus.InitializationStatus status)
	{
		throw null;
	}

	public NativeNearbyConnectionClientFactory()
	{
		throw null;
	}
}
