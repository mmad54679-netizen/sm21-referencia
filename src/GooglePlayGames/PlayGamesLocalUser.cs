using System;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames;

public class PlayGamesLocalUser : PlayGamesUserProfile, ILocalUser, IUserProfile
{
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		public PlayGamesLocalUser _003C_003E4__this;

		public Action<CommonStatusCodes, PlayerStats> callback;

		public _003C_003Ec__DisplayClass28_0()
		{
			throw null;
		}

		internal void _003CGetStats_003Eb__0(CommonStatusCodes rc, PlayerStats stats)
		{
			throw null;
		}
	}

	internal PlayGamesPlatform mPlatform;

	private string emailAddress;

	private PlayerStats mStats;

	public IUserProfile[] friends
	{
		get
		{
			throw null;
		}
	}

	public bool authenticated
	{
		get
		{
			throw null;
		}
	}

	public bool underage
	{
		get
		{
			throw null;
		}
	}

	public new string userName
	{
		get
		{
			throw null;
		}
	}

	public new string id
	{
		get
		{
			throw null;
		}
	}

	public new bool isFriend
	{
		get
		{
			throw null;
		}
	}

	public new UserState state
	{
		get
		{
			throw null;
		}
	}

	public new string AvatarURL
	{
		get
		{
			throw null;
		}
	}

	public string Email
	{
		get
		{
			throw null;
		}
	}

	internal PlayGamesLocalUser(PlayGamesPlatform plaf)
	{
		throw null;
	}

	public void Authenticate(Action<bool> callback)
	{
		throw null;
	}

	public void Authenticate(Action<bool, string> callback)
	{
		throw null;
	}

	public void Authenticate(Action<bool> callback, bool silent)
	{
		throw null;
	}

	public void Authenticate(Action<bool, string> callback, bool silent)
	{
		throw null;
	}

	public void LoadFriends(Action<bool> callback)
	{
		throw null;
	}

	public string GetIdToken()
	{
		throw null;
	}

	public void GetStats(Action<CommonStatusCodes, PlayerStats> callback)
	{
		throw null;
	}
}
