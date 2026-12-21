using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.Native.Cwrapper;

namespace GooglePlayGames.Native.PInvoke;

internal class LeaderboardManager
{
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public LeaderboardManager _003C_003E4__this;

		public ScorePageToken token;

		public string playerId;

		public int rowCount;

		public Action<LeaderboardScoreData> callback;

		public _003C_003Ec__DisplayClass7_0()
		{
			throw null;
		}

		internal void _003CLoadLeaderboardData_003Eb__0(FetchResponse rsp)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public LeaderboardManager _003C_003E4__this;

		public LeaderboardScoreData data;

		public string selfPlayerId;

		public int maxResults;

		public ScorePageToken token;

		public Action<LeaderboardScoreData> callback;

		public _003C_003Ec__DisplayClass9_0()
		{
			throw null;
		}

		internal void _003CHandleFetch_003Eb__0(FetchScoreSummaryResponse rsp)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass12_0
	{
		public LeaderboardManager _003C_003E4__this;

		public LeaderboardScoreData data;

		public ScorePageToken token;

		public Action<LeaderboardScoreData> callback;

		public _003C_003Ec__DisplayClass12_0()
		{
			throw null;
		}

		internal void _003CLoadScorePage_003Eb__0(FetchScorePageResponse rsp)
		{
			throw null;
		}
	}

	private readonly GameServices mServices;

	internal int LeaderboardMaxResults
	{
		get
		{
			throw null;
		}
	}

	internal LeaderboardManager(GameServices services)
	{
		throw null;
	}

	internal void SubmitScore(string leaderboardId, long score, string metadata)
	{
		throw null;
	}

	internal void ShowAllUI(Action<CommonErrorStatus.UIStatus> callback)
	{
		throw null;
	}

	internal void ShowUI(string leaderboardId, LeaderboardTimeSpan span, Action<CommonErrorStatus.UIStatus> callback)
	{
		throw null;
	}

	public void LoadLeaderboardData(string leaderboardId, LeaderboardStart start, int rowCount, LeaderboardCollection collection, LeaderboardTimeSpan timeSpan, string playerId, Action<LeaderboardScoreData> callback)
	{
		throw null;
	}

	private static void InternalFetchCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void HandleFetch(ScorePageToken token, FetchResponse response, string selfPlayerId, int maxResults, Action<LeaderboardScoreData> callback)
	{
		throw null;
	}

	private static void InternalFetchSummaryCallback(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void HandleFetchScoreSummary(LeaderboardScoreData data, FetchScoreSummaryResponse response, string selfPlayerId, int maxResults, ScorePageToken token, Action<LeaderboardScoreData> callback)
	{
		throw null;
	}

	public void LoadScorePage(LeaderboardScoreData data, int maxResults, ScorePageToken token, Action<LeaderboardScoreData> callback)
	{
		throw null;
	}

	private static void InternalFetchScorePage(IntPtr response, IntPtr data)
	{
		throw null;
	}

	internal void HandleFetchScorePage(LeaderboardScoreData data, ScorePageToken token, FetchScorePageResponse rsp, Action<LeaderboardScoreData> callback)
	{
		throw null;
	}
}
