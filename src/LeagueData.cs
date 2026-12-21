using System;
using System.Collections.Generic;

public class LeagueData
{
	[Serializable]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9;

		public static Func<short, byte> _003C_003E9__146_0;

		public static Func<short, short> _003C_003E9__146_1;

		static _003C_003Ec()
		{
			throw null;
		}

		public _003C_003Ec()
		{
			throw null;
		}

		internal byte _003CGetTopRatedClubsForLeague_003Eb__146_0(short x)
		{
			throw null;
		}

		internal short _003CGetTopRatedClubsForLeague_003Eb__146_1(short x)
		{
			throw null;
		}
	}

	private const int BundesligaLeagueID = 39;

	private const int Bundesliga2LeagueID = 40;

	private short _003CLeagueID_003Ek__BackingField;

	private string _003CName_003Ek__BackingField;

	private string _003CPhotoFilename_003Ek__BackingField;

	private short _003CBaseImgURLType_003Ek__BackingField;

	private short _003CAssociationID_003Ek__BackingField;

	private byte _003CDivision_003Ek__BackingField;

	private byte _003CNumPromoted_003Ek__BackingField;

	private byte _003CNumRelegated_003Ek__BackingField;

	private byte _003CNumPlayoffPromoted_003Ek__BackingField;

	private byte _003CNumPlayoffRelegated_003Ek__BackingField;

	private byte _003CNumRounds_003Ek__BackingField;

	private byte _003CNumTeams_003Ek__BackingField;

	private byte _003CTransferTier_003Ek__BackingField;

	private byte _003CSeasonOneStart_003Ek__BackingField;

	private byte _003CSeasonOneEnd_003Ek__BackingField;

	private byte _003CSeasonOneBreak_003Ek__BackingField;

	private byte _003CSeasonOneBreakLength_003Ek__BackingField;

	private byte _003CSeasonTwoStart_003Ek__BackingField;

	private byte _003CSeasonTwoEnd_003Ek__BackingField;

	private byte _003CSeasonTwoBreak_003Ek__BackingField;

	private byte _003CSeasonTwoBreakLength_003Ek__BackingField;

	private short _003CBeginTransferMonth_003Ek__BackingField;

	private short _003CBeginTransferDay_003Ek__BackingField;

	private short _003CEndTransferMonth_003Ek__BackingField;

	private short _003CEndTransferDay_003Ek__BackingField;

	private byte _003CTopTierContAuto_003Ek__BackingField;

	private byte _003CTopTierContQual_003Ek__BackingField;

	private byte _003CSecTierContAuto_003Ek__BackingField;

	private byte _003CSecTierContQual_003Ek__BackingField;

	public List<KeyValuePair<int, DateTime>> GameTimes;

	private List<short> _003CClubIDs_003Ek__BackingField;

	private Dictionary<short, short> _003CHonours_003Ek__BackingField;

	public static Dictionary<short, IntValueCache> LeagueRatingCache;

	private readonly List<short> _003CinternationalTransferLeaguePartners_003Ek__BackingField;

	public byte OrigAverageRating;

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

	public string PhotoFilename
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

	public short BaseImgURLType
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

	public byte Division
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

	public byte NumPromoted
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

	public byte NumRelegated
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

	public byte NumPlayoffPromoted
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

	public byte NumPlayoffRelegated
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

	public byte NumRounds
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

	public byte NumTeams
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

	public byte TransferTier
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

	public byte SeasonOneStart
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

	public byte SeasonOneEnd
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

	public byte SeasonOneBreak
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

	public byte SeasonOneBreakLength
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

	public byte SeasonTwoStart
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

	public byte SeasonTwoEnd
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

	public byte SeasonTwoBreak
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

	public byte SeasonTwoBreakLength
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

	public short BeginTransferMonth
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

	public short BeginTransferDay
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

	public short EndTransferMonth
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

	public short EndTransferDay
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

	public byte TopTierContAuto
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

	public byte TopTierContQual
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

	public byte SecTierContAuto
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

	public byte SecTierContQual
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

	public List<short> ClubIDs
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

	public Dictionary<short, short> Honours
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

	public List<short> internationalTransferLeaguePartners
	{
		get
		{
			throw null;
		}
	}

	public LeagueData()
	{
		throw null;
	}

	public LeagueData(string file, List<int> FieldsInFile, List<short> clubIDs, List<short> honours)
	{
		throw null;
	}

	public LeagueData(string[] fields, short[] clubIDs, short[] honours)
	{
		throw null;
	}

	public static string GetLink(int ID)
	{
		throw null;
	}

	public static string GetName(int id)
	{
		throw null;
	}

	public static string GetLogoFilename(int id)
	{
		throw null;
	}

	public static void Init(int id)
	{
		throw null;
	}

	public static int GetRatingOrig(int id)
	{
		throw null;
	}

	public static int GetRating(int id)
	{
		throw null;
	}

	public static int GetRatingQuick(short id)
	{
		throw null;
	}

	public static int GetTopLeagueRating()
	{
		throw null;
	}

	public static int GetTopLeagueRatingQuick()
	{
		throw null;
	}

	public void LoadNamePack(string nameString, string photoURLString)
	{
		throw null;
	}

	public static bool IsLeagueForDFLLicense(int leagueID)
	{
		throw null;
	}

	public static List<short> GetTopRatedClubsForLeague(int leagueId, int count)
	{
		throw null;
	}

	public static LeagueData GetLeague(int division, int associd, bool inclUnplayable = false)
	{
		throw null;
	}

	public static LeagueData GetLeague(int leagueId)
	{
		throw null;
	}

	public static short GetDivision(int leagueID)
	{
		throw null;
	}

	public static int GetAssocID(int leagueID)
	{
		throw null;
	}

	public static LeagueData GetLeagueData(int leagueId)
	{
		throw null;
	}

	public static List<LeagueData> GetAllPlayableAndUnplayableLeagueData()
	{
		throw null;
	}

	public static string GetLastWinnerClubName(int leagueID)
	{
		throw null;
	}

	public static int GetLastWinnerClubID(int leagueID)
	{
		throw null;
	}

	public bool IsLeagueValidTransferPartner(short leagueId)
	{
		throw null;
	}

	static LeagueData()
	{
		throw null;
	}
}
