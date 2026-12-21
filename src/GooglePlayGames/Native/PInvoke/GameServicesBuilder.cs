using System;
using System.Runtime.InteropServices;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class GameServicesBuilder : BaseReferenceHolder
{
	internal delegate void AuthFinishedCallback(Types.AuthOperation operation, CommonErrorStatus.AuthStatus status);

	internal delegate void AuthStartedCallback(Types.AuthOperation operation);

	private GameServicesBuilder(IntPtr selfPointer)
	{
		throw null;
	}

	internal void SetOnAuthFinishedCallback(AuthFinishedCallback callback)
	{
		throw null;
	}

	internal void EnableSnapshots()
	{
		throw null;
	}

	internal void AddOauthScope(string scope)
	{
		throw null;
	}

	private static void InternalAuthFinishedCallback(Types.AuthOperation op, CommonErrorStatus.AuthStatus status, IntPtr data)
	{
		throw null;
	}

	internal void SetOnAuthStartedCallback(AuthStartedCallback callback)
	{
		throw null;
	}

	private static void InternalAuthStartedCallback(Types.AuthOperation op, IntPtr data)
	{
		throw null;
	}

	internal void SetShowConnectingPopup(bool flag)
	{
		throw null;
	}

	protected override void CallDispose(HandleRef selfPointer)
	{
		throw null;
	}

	private static void InternalOnTurnBasedMatchEventCallback(Types.MultiplayerEvent eventType, string matchId, IntPtr match, IntPtr userData)
	{
		throw null;
	}

	internal void SetOnTurnBasedMatchEventCallback(Action<Types.MultiplayerEvent, string, NativeTurnBasedMatch> callback)
	{
		throw null;
	}

	private static void InternalOnMultiplayerInvitationEventCallback(Types.MultiplayerEvent eventType, string matchId, IntPtr match, IntPtr userData)
	{
		throw null;
	}

	internal void SetOnMultiplayerInvitationEventCallback(Action<Types.MultiplayerEvent, string, MultiplayerInvitation> callback)
	{
		throw null;
	}

	internal GameServices Build(PlatformConfiguration configRef)
	{
		throw null;
	}

	internal static GameServicesBuilder Create()
	{
		throw null;
	}
}
