using System;
using Com.Google.Android.Gms.Common.Api;
using Com.Google.Android.Gms.Games.Stats;
using GooglePlayGames.BasicApi;
using GooglePlayGames.Native.PInvoke;
using UnityEngine;

namespace GooglePlayGames.Native.Android;

internal class AndroidClient : IClientImpl
{
	private class StatsResultCallback : ResultCallbackProxy<Stats_LoadPlayerStatsResultObject>
	{
		private Action<int, Com.Google.Android.Gms.Games.Stats.PlayerStats> callback;

		public StatsResultCallback(Action<int, Com.Google.Android.Gms.Games.Stats.PlayerStats> callback)
		{
			throw null;
		}

		public override void OnResult(Stats_LoadPlayerStatsResultObject arg_Result_1)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass5_0
	{
		public IntPtr intentRef;

		public _003C_003Ec__DisplayClass5_0()
		{
			throw null;
		}

		internal void _003CCreatePlatformConfiguration_003Eb__1()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Action<IntPtr> _003C_003E9__5_0;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal void _003CCreatePlatformConfiguration_003Eb__5_0(IntPtr intent)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public Action<CommonStatusCodes, GooglePlayGames.BasicApi.PlayerStats> callback;

		public _003C_003Ec__DisplayClass9_0()
		{
			throw null;
		}

		internal void _003CGetPlayerStats_003Eb__0(int result, Com.Google.Android.Gms.Games.Stats.PlayerStats stats)
		{
			throw null;
		}
	}

	internal const string BridgeActivityClass = "com.google.games.bridge.NativeBridgeActivity";

	private const string LaunchBridgeMethod = "launchBridgeIntent";

	private const string LaunchBridgeSignature = "(Landroid/app/Activity;Landroid/content/Intent;)V";

	private TokenClient tokenClient;

	private static AndroidJavaObject invisible;

	public PlatformConfiguration CreatePlatformConfiguration(PlayGamesClientConfiguration clientConfig)
	{
		throw null;
	}

	public TokenClient CreateTokenClient(bool reset)
	{
		throw null;
	}

	private static void LaunchBridgeIntent(IntPtr bridgedIntent)
	{
		throw null;
	}

	public void Signout()
	{
		throw null;
	}

	public void GetPlayerStats(IntPtr apiClient, Action<CommonStatusCodes, GooglePlayGames.BasicApi.PlayerStats> callback)
	{
		throw null;
	}

	public void SetGravityForPopups(IntPtr apiClient, Gravity gravity)
	{
		throw null;
	}

	public AndroidClient()
	{
		throw null;
	}
}
