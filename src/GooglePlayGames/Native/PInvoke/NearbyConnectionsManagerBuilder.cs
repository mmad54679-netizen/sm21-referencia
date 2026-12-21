using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class NearbyConnectionsManagerBuilder : BaseReferenceHolder
{
	internal NearbyConnectionsManagerBuilder()
	{
		throw null;
	}

	internal NearbyConnectionsManagerBuilder SetOnInitializationFinished(Action<NearbyConnectionsStatus.InitializationStatus> callback)
	{
		throw null;
	}

	private static void InternalOnInitializationFinishedCallback(NearbyConnectionsStatus.InitializationStatus status, IntPtr userData)
	{
		throw null;
	}

	internal NearbyConnectionsManagerBuilder SetLocalClientId(long localClientId)
	{
		throw null;
	}

	internal NearbyConnectionsManagerBuilder SetDefaultLogLevel(Types.LogLevel minLevel)
	{
		throw null;
	}

	internal NearbyConnectionsManager Build(PlatformConfiguration configuration)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}
}
