using System;
using System.Collections.Generic;
using UnityEngine;

public class Club
{
	public class PlayedFixtureDetails
	{
		public DateTime fixturetime;

		public Fixture fixture;

		public PlayedFixtureDetails()
		{
			throw null;
		}
	}

	public class MaxValueData
	{
		public float value;

		public int playerID;

		public MaxValueData()
		{
			throw null;
		}
	}

	public class ClubMinMaxRating
	{
		public int Min;

		public int Max;

		public ClubMinMaxRating()
		{
			throw null;
		}
	}

	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<int, int> _003C_003E9__244_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__254_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__254_1;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__254_2;

		public static Func<int, int> _003C_003E9__258_0;

		public static Comparison<byte> _003C_003E9__262_0;

		public static Func<int, byte> _003C_003E9__281_0;

		public static Func<short, bool> _003C_003E9__290_0;

		public static Func<short, short> _003C_003E9__290_1;

		public static Func<short, short> _003C_003E9__290_2;

		public static Func<KeyValuePair<short, float>, float> _003C_003E9__298_0;

		public static Func<KeyValuePair<short, float>, short> _003C_003E9__298_1;

		public static Func<KeyValuePair<short, float>, float> _003C_003E9__298_2;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__299_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__299_1;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__299_2;

		public static Func<int, float> _003C_003E9__305_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__306_0;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__306_1;

		public static Func<KeyValuePair<int, int>, int> _003C_003E9__306_2;

		public static Func<ClubScheduleInfo, bool> _003C_003E9__310_2;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal int _003CGetAverageAge_003Eb__244_0(int i)
		{
			throw null;
		}

		internal int _003CGetAveragePotenial_003Eb__254_0(KeyValuePair<int, int> kpv)
		{
			throw null;
		}

		internal int _003CGetAveragePotenial_003Eb__254_1(KeyValuePair<int, int> kpv)
		{
			throw null;
		}

		internal int _003CGetAveragePotenial_003Eb__254_2(KeyValuePair<int, int> kpv)
		{
			throw null;
		}

		internal int _003CGetTopFifteenTeamRating_003Eb__258_0(int i)
		{
			throw null;
		}

		internal int _003CGetPlayersMaxMinRating_003Eb__262_0(byte a, byte b)
		{
			throw null;
		}

		internal byte _003CGetTopPlayer_003Eb__281_0(int i)
		{
			throw null;
		}

		internal bool _003CGetPredictedLeaguePosition_003Eb__290_0(short x)
		{
			throw null;
		}

		internal short _003CGetPredictedLeaguePosition_003Eb__290_1(short x)
		{
			throw null;
		}

		internal short _003CGetPredictedLeaguePosition_003Eb__290_2(short x)
		{
			throw null;
		}

		internal float _003CGetClubDifficulty_003Eb__298_0(KeyValuePair<short, float> kpv)
		{
			throw null;
		}

		internal short _003CGetClubDifficulty_003Eb__298_1(KeyValuePair<short, float> kpv)
		{
			throw null;
		}

		internal float _003CGetClubDifficulty_003Eb__298_2(KeyValuePair<short, float> kpv)
		{
			throw null;
		}

		internal int _003CGetExpectedCupPosition_003Eb__299_0(KeyValuePair<int, int> kpv)
		{
			throw null;
		}

		internal int _003CGetExpectedCupPosition_003Eb__299_1(KeyValuePair<int, int> kpv)
		{
			throw null;
		}

		internal int _003CGetExpectedCupPosition_003Eb__299_2(KeyValuePair<int, int> kpv)
		{
			throw null;
		}

		internal float _003CGetAverageSquadValue_003Eb__305_0(int i)
		{
			throw null;
		}

		internal int _003CGetTop5Earners_003Eb__306_0(KeyValuePair<int, int> x)
		{
			throw null;
		}

		internal int _003CGetTop5Earners_003Eb__306_1(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal int _003CGetTop5Earners_003Eb__306_2(KeyValuePair<int, int> pair)
		{
			throw null;
		}

		internal bool _003CGetTotalPointsFromLastGames_003Eb__310_2(ClubScheduleInfo i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass280_0
	{
		public Dictionary<int, byte> playerRatings;

		public _003C_003Ec__DisplayClass280_0()
		{
			throw null;
		}

		internal int _003CGetTopPlayers_003Eb__0(int a, int b)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass290_0
	{
		public Dictionary<short, short> clubRating;

		public _003C_003Ec__DisplayClass290_0()
		{
			throw null;
		}

		internal int _003CGetPredictedLeaguePosition_003Eb__3(short a, short b)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass307_0
	{
		public List<Fixture> fixtures;

		public _003C_003Ec__DisplayClass307_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass307_1
	{
		public int j;

		public _003C_003Ec__DisplayClass307_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass307_1()
		{
			throw null;
		}

		internal bool _003CGetSchedule_003Eb__0(Cup x)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass308_0
	{
		public short clubID;

		public _003C_003Ec__DisplayClass308_0()
		{
			throw null;
		}

		internal bool _003CGetLastNumberOfPlayedFixtures_003Eb__0(ClubScheduleInfo i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass310_0
	{
		public short clubID;

		public _003C_003Ec__DisplayClass310_0()
		{
			throw null;
		}

		internal bool _003CGetTotalPointsFromLastGames_003Eb__0(ClubScheduleInfo i)
		{
			throw null;
		}

		internal bool _003CGetTotalPointsFromLastGames_003Eb__1(ClubScheduleInfo i)
		{
			throw null;
		}

		internal bool _003CGetTotalPointsFromLastGames_003Eb__3(ClubScheduleInfo i)
		{
			throw null;
		}

		internal bool _003CGetTotalPointsFromLastGames_003Eb__4(ClubScheduleInfo i)
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass311_0
	{
		public DateTime dateFrom;

		public DateTime dateTo;

		public _003C_003Ec__DisplayClass311_0()
		{
			throw null;
		}

		internal bool _003CGetFixturesInRange_003Eb__0(ClubScheduleInfo i)
		{
			throw null;
		}
	}

	public const int TopClubAverageRating = 93;

	public const byte MIN_NUM_GOALKEEPERS = 2;

	public const byte MIN_NUM_DEFENDERS = 5;

	public const byte MIN_NUM_MIDFIELDERS = 5;

	public const byte MIN_NUM_FORWARDS = 4;

	private short _003CClubDataID_003Ek__BackingField;

	private string _003CName_003Ek__BackingField;

	private short _003CCountryDataID_003Ek__BackingField;

	private short _003CAssociationID_003Ek__BackingField;

	private short _003CLeagueID_003Ek__BackingField;

	private short _003CStadiumDataID_003Ek__BackingField;

	private RGYBCode _003CRGYBCode_003Ek__BackingField;

	private int _003CManagerID_003Ek__BackingField;

	private short _003CYearFounded_003Ek__BackingField;

	private string _003CHomeColour1_003Ek__BackingField;

	private string _003CHomeColour2_003Ek__BackingField;

	private string _003CAwayColour1_003Ek__BackingField;

	private string _003CAwayColour2_003Ek__BackingField;

	private string _003CLogoFilename_003Ek__BackingField;

	private short _003CKitID_003Ek__BackingField;

	private short _003CAwayKitID_003Ek__BackingField;

	private string _003CKitDesignFilename_003Ek__BackingField;

	private string _003CKitDesignAwayFilename_003Ek__BackingField;

	private string _003CHomeShortsColour1_003Ek__BackingField;

	private string _003CHomeShortsColour2_003Ek__BackingField;

	private string _003CAwayShortsColour1_003Ek__BackingField;

	private string _003CAwayShortsColour2_003Ek__BackingField;

	private byte _003CShortsID_003Ek__BackingField;

	private byte _003CAwayShortsID_003Ek__BackingField;

	private byte _003CReputation_003Ek__BackingField;

	private int _003COrigFanbase_003Ek__BackingField;

	private int _003CCurrentFanbase_003Ek__BackingField;

	private string _003CShortName_003Ek__BackingField;

	private string _003CMediumName_003Ek__BackingField;

	private List<short> _003CRivals_003Ek__BackingField;

	private List<short> _003CBitterRivals_003Ek__BackingField;

	private bool _003CRichOwners_003Ek__BackingField;

	private byte _003CTeamFormation_003Ek__BackingField;

	private byte _003CTacklingStyle_003Ek__BackingField;

	private byte _003CMentality_003Ek__BackingField;

	private byte _003CPassingStyleID_003Ek__BackingField;

	private byte _003CAttackingStyle_003Ek__BackingField;

	private byte _003CTempoID_003Ek__BackingField;

	private byte _003CPressingID_003Ek__BackingField;

	private short _003CCaptain_003Ek__BackingField;

	private short _003CViceCaptain_003Ek__BackingField;

	private byte _003CCoEfficient_003Ek__BackingField;

	private byte _003CwinTally_003Ek__BackingField;

	private byte _003CunbeatenTally_003Ek__BackingField;

	private byte _003CcleanSheetsTally_003Ek__BackingField;

	private List<byte> _003CAvailableSquadNo_003Ek__BackingField;

	private byte _003COrigAverageRating_003Ek__BackingField;

	private List<short> _003CTopPlayers_003Ek__BackingField;

	private DateTime _003CLastTransferOutDate_003Ek__BackingField;

	private DateTime _003CLastTransferInDate_003Ek__BackingField;

	private byte _003CtransferTier_003Ek__BackingField;

	private List<int> _003Ctransferlist_003Ek__BackingField;

	private readonly TransferProfile _003Cprofile_003Ek__BackingField;

	private TransferTransactionsManager _003CtransferTransactionsManager_003Ek__BackingField;

	public short ClubDataID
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

	public string Name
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

	public short CountryDataID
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

	public short AssociationID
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

	public short LeagueID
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

	public short StadiumDataID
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

	public RGYBCode RGYBCode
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

	public int ManagerID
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

	public short YearFounded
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

	public string HomeColour1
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

	public string HomeColour2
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

	public string AwayColour1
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

	public string AwayColour2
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

	public string LogoFilename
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

	public short KitID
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

	public short AwayKitID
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

	public string KitDesignFilename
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

	public string KitDesignAwayFilename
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

	public string HomeShortsColour1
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

	public string HomeShortsColour2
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

	public string AwayShortsColour1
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

	public string AwayShortsColour2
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

	public byte ShortsID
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

	public byte AwayShortsID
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

	public byte Reputation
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

	public int OrigFanbase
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

	public int CurrentFanbase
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

	public string ShortName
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

	public string MediumName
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

	public List<short> Rivals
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

	public List<short> BitterRivals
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

	public bool RichOwners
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

	public byte TeamFormation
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

	public byte TacklingStyle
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

	public byte Mentality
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

	public byte PassingStyleID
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

	public byte AttackingStyle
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

	public byte TempoID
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

	public byte PressingID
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

	public short Captain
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

	public short ViceCaptain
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

	public byte CoEfficient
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

	public byte winTally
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

	public byte unbeatenTally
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

	public byte cleanSheetsTally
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

	public List<byte> AvailableSquadNo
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

	public byte OrigAverageRating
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

	public List<short> TopPlayers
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

	public DateTime LastTransferOutDate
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

	public DateTime LastTransferInDate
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

	public byte transferTier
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

	public List<int> transferlist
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

	public TransferProfile profile
	{
		get
		{
			throw null;
		}
	}

	public TransferTransactionsManager transferTransactionsManager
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

	public Club()
	{
		throw null;
	}

	public Club(string file, List<int> FieldsInFile)
	{
		throw null;
	}

	public static bool isClubActive(short clubId)
	{
		throw null;
	}

	public void removePlayerFromClubTransferList(int playerId, bool isManagedClub)
	{
		throw null;
	}

	public static void RetirePlayer(int playerId, short clubId, bool refreshClub = true)
	{
		throw null;
	}

	private void AssignValidFormationID()
	{
		throw null;
	}

	internal static bool WillBuyPlayers(short clubId, DateTime oneWeekAgo)
	{
		throw null;
	}

	public static byte GetCoefficient(short clubid)
	{
		throw null;
	}

	public static bool GetRichOwners(short clubid)
	{
		throw null;
	}

	public void LoadNamePack(string nameString, string shortNameString, string fileUrlString)
	{
		throw null;
	}

	public void LoadNamePack(string[] fields)
	{
		throw null;
	}

	public static void InitRGYBCodes()
	{
		throw null;
	}

	public static RGYBCode GetRGYBCode(short clubID)
	{
		throw null;
	}

	public static List<int> GetStaff(int clubid)
	{
		throw null;
	}

	public static List<int> GetStaff(int clubid, int stafftype)
	{
		throw null;
	}

	public static int GetWages(short clubID)
	{
		throw null;
	}

	public static List<PlayedFixtureDetails> GetPlayedFixtures(short clubid, DateTime startdate, DateTime enddate)
	{
		throw null;
	}

	public static Dictionary<int, string> GetAllPlayersForm(short clubid)
	{
		throw null;
	}

	public static List<byte> GetAvailableSquadNo(short clubid)
	{
		throw null;
	}

	public static void SetSquadNoAvailablity(short clubid, byte squadNo, bool available)
	{
		throw null;
	}

	public void SetSquadNoAvailability(byte squadNo, bool available)
	{
		throw null;
	}

	public static List<int> GetUnassignedPlayers(short clubid)
	{
		throw null;
	}

	public static int GetAverageWages(short clubid)
	{
		throw null;
	}

	public static int GetAverageAge(short clubid)
	{
		throw null;
	}

	public static int GetYouthPlayedMinutes(short clubid, string seasonID)
	{
		throw null;
	}

	public static int GetFanbaseSize(short clubid)
	{
		throw null;
	}

	public static void RecalcFanbaseSize(short clubid)
	{
		throw null;
	}

	public static MaxValueData GetMaxValuePlayer(short clubid)
	{
		throw null;
	}

	public static List<int> GetLoanedOutPlayers(short clubId)
	{
		throw null;
	}

	public static int GetTopScorer(short clubId)
	{
		throw null;
	}

	public static int GetPlayerWages(short clubid)
	{
		throw null;
	}

	public static byte GetPredictedLeaguePos(short clubid)
	{
		throw null;
	}

	public static byte GetAveragePotenial(short clubid)
	{
		throw null;
	}

	public static byte GetAverageRatingOrig(short clubid)
	{
		throw null;
	}

	public static byte GetAverageRating(short clubid, bool forceAccuratePlayerRating = false)
	{
		throw null;
	}

	public static float GetAverageRatingPrecise(short clubid)
	{
		throw null;
	}

	public static byte GetTopFifteenTeamRating(short clubid, int chosenPlayers = 15)
	{
		throw null;
	}

	public static bool CheckMaxFirstTeam(short clubID)
	{
		throw null;
	}

	public static bool CheckMinFirstTeam(short clubID)
	{
		throw null;
	}

	public static ClubMinMaxRating GetPlayersMaxMinRating(short clubid, int idxfrom, int idxto)
	{
		throw null;
	}

	public static int GetAttendance(short clubID)
	{
		throw null;
	}

	public bool WillSellPlayers(short clubId)
	{
		throw null;
	}

	public static int GetNumPlayers(short ID)
	{
		throw null;
	}

	public static string GetLink(short ID)
	{
		throw null;
	}

	public static string GetLogoFilename(short ID)
	{
		throw null;
	}

	public static string GetName(short ID)
	{
		throw null;
	}

	public static string GetName(short ID, bool appendClubID)
	{
		throw null;
	}

	public static string GetShortName(short ID)
	{
		throw null;
	}

	public static string GetMediumName(short ID)
	{
		throw null;
	}

	public static short GetClubDataID(short ID)
	{
		throw null;
	}

	public static int GetStadiumDataID(short ID)
	{
		throw null;
	}

	public static short GetReputation(short ID)
	{
		throw null;
	}

	public static short GetClubsLeagueNumTeams(short ID)
	{
		throw null;
	}

	public static PlayerSquad GetPlayers(short clubid)
	{
		throw null;
	}

	public static List<int> GetPlayersInclLoanedOut(short clubid)
	{
		throw null;
	}

	public static List<int> GetPlayersByPosition(short clubid, int requiredPosition, bool preferedPos = false)
	{
		throw null;
	}

	public static List<int> GetPlayersByDescription(short clubid, byte requiredDesc)
	{
		throw null;
	}

	public static List<int> GetTopPlayers(short clubid, short numTopPlayers = 11)
	{
		throw null;
	}

	public static int GetTopPlayer(short clubid)
	{
		throw null;
	}

	public static bool AreSimilarRatedTeams(short clubid1, short clubid2)
	{
		throw null;
	}

	public static bool IsKeyGame(short clubid1, short clubid2)
	{
		throw null;
	}

	public static bool AreRivals(short clubid1, short clubid2)
	{
		throw null;
	}

	public static bool AreBitterRivals(short clubid1, short clubid2)
	{
		throw null;
	}

	public static short GetCountryDataID(short clubID)
	{
		throw null;
	}

	public static short GetAssociationID(short clubID)
	{
		throw null;
	}

	public static short? GetContinentID(short clubID)
	{
		throw null;
	}

	public static byte GetDivision(short clubID)
	{
		throw null;
	}

	public static byte GetPredictedLeaguePosition(short clubId)
	{
		throw null;
	}

	public static int GetClubPerformanceInLeague(short clubId)
	{
		throw null;
	}

	public static short GetNumberOfLeagueGamesPlayed(int clubId)
	{
		throw null;
	}

	public static bool IsTeamPlayingWell(short ClubId)
	{
		throw null;
	}

	public static int GetCurrentInjuryCount(short clubId)
	{
		throw null;
	}

	public static int GetLeagueDataId(short clubID)
	{
		throw null;
	}

	public static int GetManagerID(int clubID)
	{
		throw null;
	}

	public static short GetNumberOfGamesPlayedThisSeason(short clubid)
	{
		throw null;
	}

	public static byte GetClubDifficulty(short clubid, int leagueid)
	{
		throw null;
	}

	public static short GetExpectedCupPosition(short clubid, Cup cup)
	{
		throw null;
	}

	public static int GetTakeoverPrice(short clubid)
	{
		throw null;
	}

	public static double GetSeasonProfits(short clubid, bool viewIncome = false)
	{
		throw null;
	}

	public static short GetFinancialDifficulty(short clubid)
	{
		throw null;
	}

	public static int GetSizeOfClub(short clubid)
	{
		throw null;
	}

	public static double GetSquadValue(short clubid)
	{
		throw null;
	}

	public static float GetAverageSquadValue(short clubID)
	{
		throw null;
	}

	public static List<int> GetTop5Earners(short clubid)
	{
		throw null;
	}

	public static List<ClubScheduleInfo> GetSchedule(short clubid)
	{
		throw null;
	}

	public static List<ClubScheduleInfo> GetLastNumberOfPlayedFixtures(short clubID, int numFixtures)
	{
		throw null;
	}

	public static bool DidWinLastMatch(short clubId)
	{
		throw null;
	}

	public static int GetTotalPointsFromLastGames(List<ClubScheduleInfo> clubsSchedule, short clubID)
	{
		throw null;
	}

	public static List<ClubScheduleInfo> GetFixturesInRange(short clubID, DateTime dateFrom, DateTime dateTo)
	{
		throw null;
	}

	public static List<Fixture> GetFullFixturesInRange(short clubID, DateTime dateFrom, DateTime dateTo)
	{
		throw null;
	}

	public static void populateTransferList(short clubid)
	{
		throw null;
	}

	public static int numberOfPlayersrequiredForPosition(short clubid, int position)
	{
		throw null;
	}

	public static void EnsureSquadAdequatePosition(short clubId, int playerPos)
	{
		throw null;
	}

	internal static void PostMatch(short clubID, Matchday.MatchResult result)
	{
		throw null;
	}

	public static void SquadHealthCheck(short clubId, Fixture fixture = null)
	{
		throw null;
	}

	public static ClubKitStyle GetKitStyle(short kitID, short clubID)
	{
		throw null;
	}

	public static Color GetHomePrimaryColour(short clubid)
	{
		throw null;
	}

	internal void InitLeagueData(LeagueData leagueData)
	{
		throw null;
	}
}
