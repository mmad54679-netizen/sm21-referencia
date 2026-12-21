public class Staff
{
	public const short TYPE_ALL = -1;

	public const byte ASSISTANT_MANAGER = 0;

	public const byte COACH = 1;

	public const byte SCOUT = 2;

	public const byte PHYSIO = 3;

	public const byte DEFENSIVE_COACHING = 0;

	public const byte ATTACKING_COACHING = 1;

	public const byte TECHNICAL_COACHING = 2;

	public const byte PHYSICAL_COACHING = 3;

	public const byte FITNESS_COACHING = 4;

	public const byte SETPIECE_COACHING = 5;

	public const byte GOALKEEPER_COACHING = 6;

	public const byte JUDGING_PLAYER_ABILITY = 7;

	public const byte JUDGING_PLAYER_POTENTIAL = 8;

	public const byte PHYSIOTHERAPY = 9;

	public const byte COACHING_ATTRIBUTE_OFFSET = 0;

	public const byte SCOUTING_ATTRIBUTE_OFFSET = 7;

	public const byte PHYSIO_ATTRIBUTE_OFFSET = 9;

	public const byte NUM_STAFF_ATTRIBUTES = 10;

	public const byte NUM_COACHING_ATTRIBUTES = 7;

	public const byte NUM_SCOUTING_ATTRIBUTES = 2;

	public const byte NUM_PHYSIO_ATTRIBUTES = 1;

	public const byte MAX_COACHES = 7;

	public const byte MIN_COACHES = 1;

	public const byte MAX_SCOUTS = 10;

	public const byte MIN_SCOUTS = 1;

	public const byte MAX_PHYSIOS = 1;

	public const byte MIN_PHYSIOS = 1;

	public int Type;

	public int CountryDataID;

	public int Attributes;

	public int Rating;

	public short ClubID;

	public static bool ProcessTransfers()
	{
		throw null;
	}

	public static void CompleteTransferToClub(int staffid, int clubidfrom)
	{
		throw null;
	}

	public static void ProcessContractOffers()
	{
		throw null;
	}

	public static bool HappyAtCurrentClub(int staffid, int currentclub)
	{
		throw null;
	}

	public static bool WillMoveCountry(int staffid, short parentclub, short biddingclub)
	{
		throw null;
	}

	public static void ProcessTransferBids()
	{
		throw null;
	}

	public static void GenerateStaff()
	{
		throw null;
	}

	public static void SetCountryDataID(int staffid, int countrydataid)
	{
		throw null;
	}

	public static int GetCountryDataID(int staffid)
	{
		throw null;
	}

	public static void GenerateStaffForClub(short clubid)
	{
		throw null;
	}

	public static void CreateCoachAttributes(int[] attributes, int rating, int coachexpertise)
	{
		throw null;
	}

	public static void CreateScoutAttributes(int[] attributes, int rating)
	{
		throw null;
	}

	public static void CreatePhysioAttributes(int[] attributes, int rating)
	{
		throw null;
	}

	public static int GetStaffFacilityType(int staffid)
	{
		throw null;
	}

	public static int GetWages(int staffID, short clubID = -1)
	{
		throw null;
	}

	public static void SetRating(int staffID, int rating)
	{
		throw null;
	}

	public static int GetRating(int staffID)
	{
		throw null;
	}

	public static int CalcWages(int staffID, short clubID)
	{
		throw null;
	}

	public static string GetName(int staffid)
	{
		throw null;
	}

	public static string GetForename(int staffid)
	{
		throw null;
	}

	public static string GetSurname(int staffid)
	{
		throw null;
	}

	public static short GetClubID(int staffID)
	{
		throw null;
	}

	public static void SetClubID(int staffID, short clubID)
	{
		throw null;
	}

	public static void SetType(int staffID, int type)
	{
		throw null;
	}

	public static int GetType(int staffID)
	{
		throw null;
	}

	public static bool ReleaseStaff(int clubidfrom, int staffid)
	{
		throw null;
	}

	public static bool Exists(int staffid)
	{
		throw null;
	}

	public static int CalculateCompensationFee(int staffid)
	{
		throw null;
	}

	public static bool ValidateTransferBid(int clubidfrom, int staffid)
	{
		throw null;
	}

	public static bool MakeTransferBid(short clubidfrom, int staffid)
	{
		throw null;
	}

	public static int GetUnprocessedBidIndex(int staffid, int clubidfrom)
	{
		throw null;
	}

	public static bool WithdrawTransferBid(int clubidfrom, int staffid)
	{
		throw null;
	}

	public static void RemoveNegotiationsClubMessage(int staffid)
	{
		throw null;
	}

	public static void BidConfirmed(int staffid, int clubidfrom)
	{
		throw null;
	}

	public static void BidCancelled(int staffid, int clubidfrom)
	{
		throw null;
	}

	public static TransferBid GetTransferBid(int staffid, int clubid)
	{
		throw null;
	}

	public Staff()
	{
		throw null;
	}
}
