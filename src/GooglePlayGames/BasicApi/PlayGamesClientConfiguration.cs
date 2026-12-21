using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi.Multiplayer;

namespace GooglePlayGames.BasicApi;

public struct PlayGamesClientConfiguration
{
	public class Builder
	{
		[Serializable]
		private sealed class _003C_003Ec
		{
			public static readonly _003C_003Ec _003C_003E9;

			public static InvitationReceivedDelegate _003C_003E9__30_0;

			public static MatchDelegate _003C_003E9__30_1;

			static _003C_003Ec()
			{
				throw null;
			}

			public _003C_003Ec()
			{
				throw null;
			}

			internal void _003C_002Ector_003Eb__30_0(Invitation _003Cp0_003E, bool _003Cp1_003E)
			{
				throw null;
			}

			internal void _003C_002Ector_003Eb__30_1(TurnBasedMatch _003Cp0_003E, bool _003Cp1_003E)
			{
				throw null;
			}
		}

		private bool mEnableSaveGames;

		private List<string> mScopes;

		private bool mHidePopups;

		private bool mRequestAuthCode;

		private bool mForceRefresh;

		private bool mRequestEmail;

		private bool mRequestIdToken;

		private string mAccountName;

		private InvitationReceivedDelegate mInvitationDelegate;

		private MatchDelegate mMatchDelegate;

		public Builder EnableSavedGames()
		{
			throw null;
		}

		public Builder EnableHidePopups()
		{
			throw null;
		}

		public Builder RequestServerAuthCode(bool forceRefresh)
		{
			throw null;
		}

		public Builder RequestEmail()
		{
			throw null;
		}

		public Builder RequestIdToken()
		{
			throw null;
		}

		public Builder SetAccountName(string accountName)
		{
			throw null;
		}

		public Builder AddOauthScope(string scope)
		{
			throw null;
		}

		public Builder WithInvitationDelegate(InvitationReceivedDelegate invitationDelegate)
		{
			throw null;
		}

		public Builder WithMatchDelegate(MatchDelegate matchDelegate)
		{
			throw null;
		}

		public PlayGamesClientConfiguration Build()
		{
			throw null;
		}

		internal bool HasEnableSaveGames()
		{
			throw null;
		}

		internal bool IsRequestingAuthCode()
		{
			throw null;
		}

		internal bool IsHidingPopups()
		{
			throw null;
		}

		internal bool IsForcingRefresh()
		{
			throw null;
		}

		internal bool IsRequestingEmail()
		{
			throw null;
		}

		internal bool IsRequestingIdToken()
		{
			throw null;
		}

		internal string GetAccountName()
		{
			throw null;
		}

		internal string[] getScopes()
		{
			throw null;
		}

		internal MatchDelegate GetMatchDelegate()
		{
			throw null;
		}

		internal InvitationReceivedDelegate GetInvitationDelegate()
		{
			throw null;
		}

		public Builder()
		{
			throw null;
		}
	}

	public static readonly PlayGamesClientConfiguration DefaultConfiguration;

	private readonly bool mEnableSavedGames;

	private readonly string[] mScopes;

	private readonly bool mRequestAuthCode;

	private readonly bool mForceRefresh;

	private readonly bool mHidePopups;

	private readonly bool mRequestEmail;

	private readonly bool mRequestIdToken;

	private readonly string mAccountName;

	private readonly InvitationReceivedDelegate mInvitationDelegate;

	private readonly MatchDelegate mMatchDelegate;

	public bool EnableSavedGames
	{
		get
		{
			throw null;
		}
	}

	public bool IsHidingPopups
	{
		get
		{
			throw null;
		}
	}

	public bool IsRequestingAuthCode
	{
		get
		{
			throw null;
		}
	}

	public bool IsForcingRefresh
	{
		get
		{
			throw null;
		}
	}

	public bool IsRequestingEmail
	{
		get
		{
			throw null;
		}
	}

	public bool IsRequestingIdToken
	{
		get
		{
			throw null;
		}
	}

	public string AccountName
	{
		get
		{
			throw null;
		}
	}

	public string[] Scopes
	{
		get
		{
			throw null;
		}
	}

	public InvitationReceivedDelegate InvitationDelegate
	{
		get
		{
			throw null;
		}
	}

	public MatchDelegate MatchDelegate
	{
		get
		{
			throw null;
		}
	}

	private PlayGamesClientConfiguration(Builder builder)
	{
		throw null;
	}

	static PlayGamesClientConfiguration()
	{
		throw null;
	}
}
