using System;
using UnityEngine.SocialPlatforms;

namespace GooglePlayGames;

public class PlayGamesScore : IScore
{
	private string mLbId;

	private long mValue;

	private ulong mRank;

	private string mPlayerId;

	private string mMetadata;

	private DateTime mDate;

	public string leaderboardID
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

	public long value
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

	public DateTime date
	{
		get
		{
			throw null;
		}
	}

	public string formattedValue
	{
		get
		{
			throw null;
		}
	}

	public string userID
	{
		get
		{
			throw null;
		}
	}

	public int rank
	{
		get
		{
			throw null;
		}
	}

	public string metaData
	{
		get
		{
			throw null;
		}
	}

	internal PlayGamesScore(DateTime date, string leaderboardId, ulong rank, string playerId, ulong value, string metadata)
	{
		throw null;
	}

	public void ReportScore(Action<bool> callback)
	{
		throw null;
	}
}
