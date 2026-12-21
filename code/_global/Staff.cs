// namespace: (global)
// kind: class
// source: dump.cs lines 538474-538625

public class Staff // TypeDefIndex: 10604
{
	// Fields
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
	public int Type; // 0x10
	public int CountryDataID; // 0x14
	public int Attributes; // 0x18
	public int Rating; // 0x1C
	public short ClubID; // 0x20

	// Methods

	// RVA: 0x1421D78 Offset: 0x1421D78 VA: 0x1421D78
	public static bool ProcessTransfers() { }

	// RVA: 0x142274C Offset: 0x142274C VA: 0x142274C
	public static void CompleteTransferToClub(int staffid, int clubidfrom) { }

	// RVA: 0x1421EC8 Offset: 0x1421EC8 VA: 0x1421EC8
	public static void ProcessContractOffers() { }

	// RVA: 0x1423AAC Offset: 0x1423AAC VA: 0x1423AAC
	public static bool HappyAtCurrentClub(int staffid, int currentclub) { }

	// RVA: 0x1423BB4 Offset: 0x1423BB4 VA: 0x1423BB4
	public static bool WillMoveCountry(int staffid, short parentclub, short biddingclub) { }

	// RVA: 0x1422214 Offset: 0x1422214 VA: 0x1422214
	public static void ProcessTransferBids() { }

	// RVA: 0x1424374 Offset: 0x1424374 VA: 0x1424374
	public static void GenerateStaff() { }

	// RVA: 0x1424444 Offset: 0x1424444 VA: 0x1424444
	public static void SetCountryDataID(int staffid, int countrydataid) { }

	// RVA: 0x1423D14 Offset: 0x1423D14 VA: 0x1423D14
	public static int GetCountryDataID(int staffid) { }

	// RVA: 0x14230DC Offset: 0x14230DC VA: 0x14230DC
	public static void GenerateStaffForClub(short clubid) { }

	// RVA: 0x1424710 Offset: 0x1424710 VA: 0x1424710
	public static void CreateCoachAttributes(int[] attributes, int rating, int coachexpertise) { }

	// RVA: 0x1424A18 Offset: 0x1424A18 VA: 0x1424A18
	public static void CreateScoutAttributes(int[] attributes, int rating) { }

	// RVA: 0x1424B7C Offset: 0x1424B7C VA: 0x1424B7C
	public static void CreatePhysioAttributes(int[] attributes, int rating) { }

	// RVA: 0x1424BB0 Offset: 0x1424BB0 VA: 0x1424BB0
	public static int GetStaffFacilityType(int staffid) { }

	// RVA: 0x1424CCC Offset: 0x1424CCC VA: 0x1424CCC
	public static int GetWages(int staffID, short clubID = -1) { }

	// RVA: 0x1424624 Offset: 0x1424624 VA: 0x1424624
	public static void SetRating(int staffID, int rating) { }

	// RVA: 0x1423DFC Offset: 0x1423DFC VA: 0x1423DFC
	public static int GetRating(int staffID) { }

	// RVA: 0x1423EE4 Offset: 0x1423EE4 VA: 0x1423EE4
	public static int CalcWages(int staffID, short clubID) { }

	// RVA: 0x1424DEC Offset: 0x1424DEC VA: 0x1424DEC
	public static string GetName(int staffid) { }

	// RVA: 0x1425048 Offset: 0x1425048 VA: 0x1425048
	public static string GetForename(int staffid) { }

	// RVA: 0x14250FC Offset: 0x14250FC VA: 0x14250FC
	public static string GetSurname(int staffid) { }

	// RVA: 0x1424D04 Offset: 0x1424D04 VA: 0x1424D04
	public static short GetClubID(int staffID) { }

	// RVA: 0x1422F58 Offset: 0x1422F58 VA: 0x1422F58
	public static void SetClubID(int staffID, short clubID) { }

	// RVA: 0x1424538 Offset: 0x1424538 VA: 0x1424538
	public static void SetType(int staffID, int type) { }

	// RVA: 0x1424BE4 Offset: 0x1424BE4 VA: 0x1424BE4
	public static int GetType(int staffID) { }

	// RVA: 0x14251B4 Offset: 0x14251B4 VA: 0x14251B4
	public static bool ReleaseStaff(int clubidfrom, int staffid) { }

	// RVA: 0x14255C8 Offset: 0x14255C8 VA: 0x14255C8
	public static bool Exists(int staffid) { }

	// RVA: 0x1424220 Offset: 0x1424220 VA: 0x1424220
	public static int CalculateCompensationFee(int staffid) { }

	// RVA: 0x1422E78 Offset: 0x1422E78 VA: 0x1422E78
	public static bool ValidateTransferBid(int clubidfrom, int staffid) { }

	// RVA: 0x1423718 Offset: 0x1423718 VA: 0x1423718
	public static bool MakeTransferBid(short clubidfrom, int staffid) { }

	// RVA: 0x1422C80 Offset: 0x1422C80 VA: 0x1422C80
	public static int GetUnprocessedBidIndex(int staffid, int clubidfrom) { }

	// RVA: 0x1425654 Offset: 0x1425654 VA: 0x1425654
	public static bool WithdrawTransferBid(int clubidfrom, int staffid) { }

	// RVA: 0x1423044 Offset: 0x1423044 VA: 0x1423044
	public static void RemoveNegotiationsClubMessage(int staffid) { }

	// RVA: 0x14258AC Offset: 0x14258AC VA: 0x14258AC
	public static void BidConfirmed(int staffid, int clubidfrom) { }

	// RVA: 0x1425A90 Offset: 0x1425A90 VA: 0x1425A90
	public static void BidCancelled(int staffid, int clubidfrom) { }

	// RVA: 0x1425CC4 Offset: 0x1425CC4 VA: 0x1425CC4
	public static TransferBid GetTransferBid(int staffid, int clubid) { }

	// RVA: 0x1424530 Offset: 0x1424530 VA: 0x1424530
	public void .ctor() { }
}

// Namespace: 
