using System;
using System.Collections.Generic;
using GooglePlayGames.BasicApi;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames;

public class PlayGamesLeaderboard : ILeaderboard
{
	private string mId;

	private UserScope mUserScope;

	private Range mRange;

	private TimeScope mTimeScope;

	private string[] mFilteredUserIds;

	private bool mLoading;

	private IScore mLocalUserScore;

	private uint mMaxRange;

	private List<PlayGamesScore> mScoreList;

	private string mTitle;

	public bool loading
	{
		get
		{
			throw null;
		}
		internal set
		{
			throw null;
		}
	}

	public string id
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public UserScope userScope
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public Range range
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public TimeScope timeScope
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public IScore localUserScore
	{
		get
		{
			throw null;
		}
	}

	public uint maxRange
	{
		get
		{
			throw null;
		}
	}

	public IScore[] scores
	{
		get
		{
			throw null;
		}
	}

	public string title
	{
		get
		{
			throw null;
		}
	}

	public int ScoreCount
	{
		get
		{
			throw null;
		}
	}

	public PlayGamesLeaderboard(string id)
	{
		throw null;
	}

	public void SetUserFilter(string[] userIDs)
	{
		throw null;
	}

	public void LoadScores(Action<bool> callback)
	{
		throw null;
	}

	internal bool SetFromData(LeaderboardScoreData data)
	{
		throw null;
	}

	internal void SetMaxRange(ulong val)
	{
		throw null;
	}

	internal void SetTitle(string value)
	{
		throw null;
	}

	internal void SetLocalUserScore(PlayGamesScore score)
	{
		throw null;
	}

	internal int AddScore(PlayGamesScore score)
	{
		throw null;
	}

	internal bool HasAllScores()
	{
		throw null;
	}
}
