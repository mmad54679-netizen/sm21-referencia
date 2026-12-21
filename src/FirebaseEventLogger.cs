using System.Collections.Generic;
using System.Runtime.InteropServices;

public static class FirebaseEventLogger
{
	[StructLayout(0, Size = 1)]
	public struct EventName
	{
		public const string LanguageSettings = "languageSettings";

		public const string LoadGame = "loadgame";

		public const string MatchComplete = "matchcomplete";

		public const string MatchComplete_5 = "matchcomplete_x5";

		public const string MatchComplete_10 = "matchcomplete_x10";

		public const string MatchComplete_25 = "matchcomplete_x25";

		public const string MatchComplete_50 = "matchcomplete_x50";

		public const string MatchComplete_100 = "matchcomplete_x100";

		public const string MatchComplete_150 = "matchcomplete_x150";

		public const string MatchComplete_250 = "matchcomplete_x250";

		public const string MatchComplete_500 = "matchcomplete_x500";

		public const string MatchDraw = "matchdraw";

		public const string MatchLose = "matchlose";

		public const string MatchStart = "matchstart";

		public const string MatchSkipped = "matchskipped";

		public const string MatchWin = "matchwin";

		public const string NewGame = "newgame";

		public const string NewGame_Arabic = "newGame_Arabic";

		public const string NewGame_English = "newGame_English";

		public const string NewGame_German = "newGame_German";

		public const string NewGame_French = "newGame_French";

		public const string NewGame_Italian = "newGame_Italian";

		public const string NewGame_Spanish = "newGame_Spanish";

		public const string NewGame_Dutch = "newGame_Dutch";

		public const string NewGame_Turkish = "newGame_Turkish";

		public const string NewGame_Portugese = "newGame_Portugese";

		public const string NewGame_Indonesian = "newGame_Indonesian";

		public const string NewGame_Japanese = "newGame_Japanese";

		public const string NewGame_Korean = "newGame_Korean";

		public const string NewGame_Russian = "newGame_Russian";

		public const string NewGame_Thai = "newGame_Thai";

		public const string NewGame_ChineseSimplified = "newGame_ChineseSimplified";

		public const string NewGame_ChineseTraditional = "newGame_ChineseTraditional";

		public const string SeasonComplete_1 = "seasoncomplete_x1";

		public const string SeasonComplete_2 = "seasoncomplete_x2";

		public const string SeasonComplete_3 = "seasoncomplete_x3";

		public const string SeasonComplete_4 = "seasoncomplete_x4";

		public const string SeasonComplete_5 = "seasoncomplete_x5";

		public const string SeasonComplete_10 = "seasoncomplete_x10";

		public const string SeasonComplete_15 = "seasoncomplete_x15";

		public const string SeasonComplete_20 = "seasoncomplete_x20";

		public const string StartChooseLeagues = "startChooseLeagues";

		public const string StartDataPack = "startDataPack";

		public const string StartNewGamePressed = "startNewGamePressed";

		public const string StartPickManagerType = "startPickManagerType";

		public const string TransferWindowOpen = "transferwindowopen";

		public const string TransferWindowShut = "transferwindowshut";
	}

	public static readonly string SCREEN_VIEW_EVENT;

	public static readonly string SCREEN_NAME_PARAM;

	public static string GetMatchPlayedString()
	{
		throw null;
	}

	public static string GetClubString()
	{
		throw null;
	}

	public static void LogInGamePurchaseEvent(string itemName, int creditsSpent)
	{
		throw null;
	}

	public static void LogEvent(string eventName, Dictionary<string, string> parameters)
	{
		throw null;
	}

	public static void LogEvent(string eventName, string paramName, string paramVal)
	{
		throw null;
	}

	public static void LogEvent(string eventName)
	{
		throw null;
	}

	public static void LogScreenChange(int screenId)
	{
		throw null;
	}

	private static string GetScreenEventName(int screenId)
	{
		throw null;
	}

	public static string GetScreenName(int screenId)
	{
		throw null;
	}

	static FirebaseEventLogger()
	{
		throw null;
	}
}
