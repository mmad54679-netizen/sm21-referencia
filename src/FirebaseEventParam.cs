using System.Runtime.InteropServices;

public static class FirebaseEventParam
{
	[StructLayout(0, Size = 1)]
	public struct ParamKey
	{
		public const string CurrentLeague = "currentLeague";

		public const string ClubName = "clubName";

		public const string LeagueName = "leagueName";

		public const string GameMode = "gameMode";

		public const string ManagerType = "managerType";

		public const string MatchesPlayed = "matchesPlayed";

		public const string GameLanguage = "gameLanguage";

		public const string StartingLeague = "startingLeague";
	}

	public static string GetClubNameParamValue()
	{
		throw null;
	}

	public static string GetOpponentClubNameParamValue(short clubID)
	{
		throw null;
	}

	public static string GetLeagueNameParamValue()
	{
		throw null;
	}

	public static string GetOpponentClubLeagueParamValue(short clubID)
	{
		throw null;
	}

	public static string GetGameModeParamValue()
	{
		throw null;
	}

	public static string GetManagerTypeParamValue(ManagerType managerType)
	{
		throw null;
	}

	public static string GetMatchesPlayedParamValue()
	{
		throw null;
	}

	public static string GetStartingLeagueParamValue()
	{
		throw null;
	}

	public static string GetGameLanguageParamValue()
	{
		throw null;
	}
}
