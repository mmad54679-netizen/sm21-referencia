using System.Collections.Generic;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames.BasicApi;

public class LeaderboardScoreData
{
	private string mId;

	private ResponseStatus mStatus;

	private ulong mApproxCount;

	private string mTitle;

	private IScore mPlayerScore;

	private ScorePageToken mPrevPage;

	private ScorePageToken mNextPage;

	private List<PlayGamesScore> mScores;

	public bool Valid
	{
		get
		{
			throw null;
		}
	}

	public ResponseStatus Status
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

	public ulong ApproximateCount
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

	public string Title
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

	public string Id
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

	public IScore PlayerScore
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

	public IScore[] Scores
	{
		get
		{
			throw null;
		}
	}

	public ScorePageToken PrevPageToken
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

	public ScorePageToken NextPageToken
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

	internal LeaderboardScoreData(string leaderboardId)
	{
		throw null;
	}

	internal LeaderboardScoreData(string leaderboardId, ResponseStatus status)
	{
		throw null;
	}

	internal int AddScore(PlayGamesScore score)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}
}
