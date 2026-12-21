// namespace: (global)
// kind: class
// source: dump.cs lines 485301-485896

public class PlayerData : PlayerStaticData // TypeDefIndex: 9451
{
	// Fields
	public const int YouthPlayerMaxAge = 22;
	public const byte CONST_POTENTIAL_AGE_RATING_60_TO_93 = 0;
	public const byte CONST_POTENTIAL_AGE_RATING_94_TO_99 = 1;
	public static Dictionary<byte, byte[,][]> _potentialAgeData; // 0x0
	private static readonly short[,] _averageRetirementAge; // 0x8
	private const int NumPeakYears = 2;
	[CompilerGeneratedAttribute] // RVA: 0xE411C0 Offset: 0xE411C0 VA: 0xE411C0
	private byte <Rating>k__BackingField; // 0x6C
	[CompilerGeneratedAttribute] // RVA: 0xE411D0 Offset: 0xE411D0 VA: 0xE411D0
	private short <ClubId>k__BackingField; // 0x6E
	[CompilerGeneratedAttribute] // RVA: 0xE411E0 Offset: 0xE411E0 VA: 0xE411E0
	private byte <CacheRating>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE411F0 Offset: 0xE411F0 VA: 0xE411F0
	private bool <TransferPlanned>k__BackingField; // 0x71
	[CompilerGeneratedAttribute] // RVA: 0xE41200 Offset: 0xE41200 VA: 0xE41200
	private DateTime <ContractExpiryDate>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE41210 Offset: 0xE41210 VA: 0xE41210
	private int <ContractWage>k__BackingField; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE41220 Offset: 0xE41220 VA: 0xE41220
	private ePlayerSquadStatus <SquadStatus>k__BackingField; // 0x84
	[CompilerGeneratedAttribute] // RVA: 0xE41230 Offset: 0xE41230 VA: 0xE41230
	private DateTime <LastTransferDate>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE41240 Offset: 0xE41240 VA: 0xE41240
	private DateTime <RespawnDate>k__BackingField; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xE41250 Offset: 0xE41250 VA: 0xE41250
	private bool <IsRespawned>k__BackingField; // 0x98
	[CompilerGeneratedAttribute] // RVA: 0xE41260 Offset: 0xE41260 VA: 0xE41260
	private short <LoanParentClubId>k__BackingField; // 0x9A
	[CompilerGeneratedAttribute] // RVA: 0xE41270 Offset: 0xE41270 VA: 0xE41270
	private bool <PendingTransferExists>k__BackingField; // 0x9C
	[CompilerGeneratedAttribute] // RVA: 0xE41280 Offset: 0xE41280 VA: 0xE41280
	private ePlayerStatus <Status>k__BackingField; // 0xA0
	[CompilerGeneratedAttribute] // RVA: 0xE41290 Offset: 0xE41290 VA: 0xE41290
	private bool <InDecline>k__BackingField; // 0xA4
	[CompilerGeneratedAttribute] // RVA: 0xE412A0 Offset: 0xE412A0 VA: 0xE412A0
	private byte <SquadNo>k__BackingField; // 0xA5
	[CompilerGeneratedAttribute] // RVA: 0xE412B0 Offset: 0xE412B0 VA: 0xE412B0
	private List<short> <PreviousClubs>k__BackingField; // 0xA8
	[CompilerGeneratedAttribute] // RVA: 0xE412C0 Offset: 0xE412C0 VA: 0xE412C0
	private PlayerHiddenAttributes <HiddenAttributes>k__BackingField; // 0xB0
	[CompilerGeneratedAttribute] // RVA: 0xE412D0 Offset: 0xE412D0 VA: 0xE412D0
	private PlayerConcernsManager <Concerns>k__BackingField; // 0xB8
	private const int StartMorale = 5;
	[TupleElementNamesAttribute] // RVA: 0xE412E0 Offset: 0xE412E0 VA: 0xE412E0
	private static readonly ValueTuple<byte, byte> MinMax; // 0x10
	public const int MinRating = 60;

	// Properties
	public bool ReachedPotential { get; }
	public byte Rating { get; set; }
	public short ClubId { get; set; }
	public byte CacheRating { get; set; }
	public bool TransferPlanned { get; set; }
	public DateTime ContractExpiryDate { get; set; }
	public int ContractWage { get; set; }
	public ePlayerSquadStatus SquadStatus { get; set; }
	public DateTime LastTransferDate { get; set; }
	public DateTime RespawnDate { get; set; }
	public bool IsRespawned { get; set; }
	public short LoanParentClubId { get; set; }
	public bool PendingTransferExists { get; set; }
	public ePlayerStatus Status { get; set; }
	public bool InDecline { get; set; }
	public byte SquadNo { get; set; }
	public List<short> PreviousClubs { get; set; }
	public PlayerHiddenAttributes HiddenAttributes { get; set; }
	public PlayerConcernsManager Concerns { get; set; }
	public PlayerConcernsManagedClub ConcernsManagedClub { get; }
	internal bool WillMoveOverseas { get; }

	// Methods

	// RVA: 0x146A3C0 Offset: 0x146A3C0 VA: 0x146A3C0
	public int Age() { }

	// RVA: 0x146A4E0 Offset: 0x146A4E0 VA: 0x146A4E0
	public byte Age(DateTime theDate) { }

	// RVA: 0x146A610 Offset: 0x146A610 VA: 0x146A610
	public int GetAgeInMonths() { }

	// RVA: 0x146A6FC Offset: 0x146A6FC VA: 0x146A6FC
	public static byte GetPotentialAgeRatingBracket(byte rating) { }

	// RVA: 0x146A70C Offset: 0x146A70C VA: 0x146A70C
	public byte GetPotentialAge() { }

	// RVA: 0x146AA2C Offset: 0x146AA2C VA: 0x146AA2C
	public bool get_ReachedPotential() { }

	// RVA: 0x146AA70 Offset: 0x146AA70 VA: 0x146AA70
	public PLAYER_LONGEVITY GetLongevity() { }

	// RVA: 0x146ABEC Offset: 0x146ABEC VA: 0x146ABEC
	public static PLAYER_LONGEVITY GetLongevityFromDesc(int description) { }

	// RVA: 0x146AC24 Offset: 0x146AC24 VA: 0x146AC24
	public byte RetirementAge() { }

	// RVA: 0x146AE60 Offset: 0x146AE60 VA: 0x146AE60
	public static PlayerConcernSummary IsHappyWithClubStatus(int playerID, short clubID) { }

	// RVA: 0x146AF0C Offset: 0x146AF0C VA: 0x146AF0C
	public static int GetDesiredClubAverageRatingDiff(int playerID, short clubID) { }

	// RVA: 0x146B170 Offset: 0x146B170 VA: 0x146B170
	public float CalculatePlayerCompensationFee() { }

	// RVA: 0x146B5CC Offset: 0x146B5CC VA: 0x146B5CC
	public float GetYearsRemainingOnContract() { }

	// RVA: 0x146B6A4 Offset: 0x146B6A4 VA: 0x146B6A4
	public int GenerateNewContractWageForUnmanagedClub(PlayerContractHelper helper, int contractLength) { }

	// RVA: 0x146B828 Offset: 0x146B828 VA: 0x146B828
	public int GenerateInitialPlayerContractLength(PlayerContractHelper helper) { }

	// RVA: 0x146BA44 Offset: 0x146BA44 VA: 0x146BA44
	internal bool WillManagedPlayerRenewContract() { }

	// RVA: 0x146BB88 Offset: 0x146BB88 VA: 0x146BB88
	private bool WillUnmanagedPlayerRenewContract() { }

	// RVA: 0x146BBEC Offset: 0x146BBEC VA: 0x146BBEC
	public bool WillPlayerRenewContract() { }

	// RVA: 0x146BC90 Offset: 0x146BC90 VA: 0x146BC90
	public ePlayerSquadStatus GetWantedSquadStatusForAge() { }

	// RVA: 0x146BD14 Offset: 0x146BD14 VA: 0x146BD14
	public bool IsPlayerHappyWithReducedSquadStatus(short clubID) { }

	// RVA: 0x146BE4C Offset: 0x146BE4C VA: 0x146BE4C
	public float CalculatePlayerSigningFee(short toClubId) { }

	// RVA: 0x146C0FC Offset: 0x146C0FC VA: 0x146C0FC
	internal ePlayerSquadStatus GetExpectedSquadStatusInClubSquad(short clubID) { }

	// RVA: 0x146C218 Offset: 0x146C218 VA: 0x146C218
	public ePlayerSquadStatus GetExpectedSquadStatusForClub(short clubID) { }

	// RVA: 0x146C2BC Offset: 0x146C2BC VA: 0x146C2BC
	public void CheckIfContractExpired() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52A1C Offset: 0xE52A1C VA: 0xE52A1C
	// RVA: 0x146C750 Offset: 0x146C750 VA: 0x146C750
	public byte get_Rating() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52A2C Offset: 0xE52A2C VA: 0xE52A2C
	// RVA: 0x146C758 Offset: 0x146C758 VA: 0x146C758
	public void set_Rating(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52A3C Offset: 0xE52A3C VA: 0xE52A3C
	// RVA: 0x146C760 Offset: 0x146C760 VA: 0x146C760
	public short get_ClubId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52A4C Offset: 0xE52A4C VA: 0xE52A4C
	// RVA: 0x146C768 Offset: 0x146C768 VA: 0x146C768
	public void set_ClubId(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52A5C Offset: 0xE52A5C VA: 0xE52A5C
	// RVA: 0x146C770 Offset: 0x146C770 VA: 0x146C770
	public byte get_CacheRating() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52A6C Offset: 0xE52A6C VA: 0xE52A6C
	// RVA: 0x146C778 Offset: 0x146C778 VA: 0x146C778
	public void set_CacheRating(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52A7C Offset: 0xE52A7C VA: 0xE52A7C
	// RVA: 0x146C780 Offset: 0x146C780 VA: 0x146C780
	public bool get_TransferPlanned() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52A8C Offset: 0xE52A8C VA: 0xE52A8C
	// RVA: 0x146C788 Offset: 0x146C788 VA: 0x146C788
	public void set_TransferPlanned(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52A9C Offset: 0xE52A9C VA: 0xE52A9C
	// RVA: 0x146C794 Offset: 0x146C794 VA: 0x146C794
	public DateTime get_ContractExpiryDate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52AAC Offset: 0xE52AAC VA: 0xE52AAC
	// RVA: 0x146C79C Offset: 0x146C79C VA: 0x146C79C
	public void set_ContractExpiryDate(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52ABC Offset: 0xE52ABC VA: 0xE52ABC
	// RVA: 0x146C7A4 Offset: 0x146C7A4 VA: 0x146C7A4
	public int get_ContractWage() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52ACC Offset: 0xE52ACC VA: 0xE52ACC
	// RVA: 0x146C7AC Offset: 0x146C7AC VA: 0x146C7AC
	public void set_ContractWage(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52ADC Offset: 0xE52ADC VA: 0xE52ADC
	// RVA: 0x146C7B4 Offset: 0x146C7B4 VA: 0x146C7B4
	public ePlayerSquadStatus get_SquadStatus() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52AEC Offset: 0xE52AEC VA: 0xE52AEC
	// RVA: 0x146C7BC Offset: 0x146C7BC VA: 0x146C7BC
	public void set_SquadStatus(ePlayerSquadStatus value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52AFC Offset: 0xE52AFC VA: 0xE52AFC
	// RVA: 0x146C7C4 Offset: 0x146C7C4 VA: 0x146C7C4
	public DateTime get_LastTransferDate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52B0C Offset: 0xE52B0C VA: 0xE52B0C
	// RVA: 0x146C7CC Offset: 0x146C7CC VA: 0x146C7CC
	public void set_LastTransferDate(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52B1C Offset: 0xE52B1C VA: 0xE52B1C
	// RVA: 0x146C7D4 Offset: 0x146C7D4 VA: 0x146C7D4
	public DateTime get_RespawnDate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52B2C Offset: 0xE52B2C VA: 0xE52B2C
	// RVA: 0x146C7DC Offset: 0x146C7DC VA: 0x146C7DC
	public void set_RespawnDate(DateTime value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52B3C Offset: 0xE52B3C VA: 0xE52B3C
	// RVA: 0x146C7E4 Offset: 0x146C7E4 VA: 0x146C7E4
	public bool get_IsRespawned() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52B4C Offset: 0xE52B4C VA: 0xE52B4C
	// RVA: 0x146C7EC Offset: 0x146C7EC VA: 0x146C7EC
	public void set_IsRespawned(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52B5C Offset: 0xE52B5C VA: 0xE52B5C
	// RVA: 0x146C7F8 Offset: 0x146C7F8 VA: 0x146C7F8
	public short get_LoanParentClubId() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52B6C Offset: 0xE52B6C VA: 0xE52B6C
	// RVA: 0x146C800 Offset: 0x146C800 VA: 0x146C800
	public void set_LoanParentClubId(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52B7C Offset: 0xE52B7C VA: 0xE52B7C
	// RVA: 0x146C808 Offset: 0x146C808 VA: 0x146C808
	public bool get_PendingTransferExists() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52B8C Offset: 0xE52B8C VA: 0xE52B8C
	// RVA: 0x146C810 Offset: 0x146C810 VA: 0x146C810
	public void set_PendingTransferExists(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52B9C Offset: 0xE52B9C VA: 0xE52B9C
	// RVA: 0x146C81C Offset: 0x146C81C VA: 0x146C81C
	public ePlayerStatus get_Status() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52BAC Offset: 0xE52BAC VA: 0xE52BAC
	// RVA: 0x146C824 Offset: 0x146C824 VA: 0x146C824
	public void set_Status(ePlayerStatus value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52BBC Offset: 0xE52BBC VA: 0xE52BBC
	// RVA: 0x146C82C Offset: 0x146C82C VA: 0x146C82C
	public bool get_InDecline() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52BCC Offset: 0xE52BCC VA: 0xE52BCC
	// RVA: 0x146C834 Offset: 0x146C834 VA: 0x146C834
	public void set_InDecline(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52BDC Offset: 0xE52BDC VA: 0xE52BDC
	// RVA: 0x146C840 Offset: 0x146C840 VA: 0x146C840
	public byte get_SquadNo() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52BEC Offset: 0xE52BEC VA: 0xE52BEC
	// RVA: 0x146C848 Offset: 0x146C848 VA: 0x146C848
	public void set_SquadNo(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52BFC Offset: 0xE52BFC VA: 0xE52BFC
	// RVA: 0x146C850 Offset: 0x146C850 VA: 0x146C850
	public List<short> get_PreviousClubs() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52C0C Offset: 0xE52C0C VA: 0xE52C0C
	// RVA: 0x146C858 Offset: 0x146C858 VA: 0x146C858
	public void set_PreviousClubs(List<short> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52C1C Offset: 0xE52C1C VA: 0xE52C1C
	// RVA: 0x146C860 Offset: 0x146C860 VA: 0x146C860
	public PlayerHiddenAttributes get_HiddenAttributes() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52C2C Offset: 0xE52C2C VA: 0xE52C2C
	// RVA: 0x146C868 Offset: 0x146C868 VA: 0x146C868
	public void set_HiddenAttributes(PlayerHiddenAttributes value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE52C3C Offset: 0xE52C3C VA: 0xE52C3C
	// RVA: 0x146C870 Offset: 0x146C870 VA: 0x146C870
	public PlayerConcernsManager get_Concerns() { }

	[CompilerGeneratedAttribute] // RVA: 0xE52C4C Offset: 0xE52C4C VA: 0xE52C4C
	// RVA: 0x146C878 Offset: 0x146C878 VA: 0x146C878
	public void set_Concerns(PlayerConcernsManager value) { }

	// RVA: 0x146BB0C Offset: 0x146BB0C VA: 0x146BB0C
	public PlayerConcernsManagedClub get_ConcernsManagedClub() { }

	// RVA: 0x146C880 Offset: 0x146C880 VA: 0x146C880
	public void .ctor() { }

	// RVA: 0x146C948 Offset: 0x146C948 VA: 0x146C948
	public void .ctor(string file, List<int> FieldsInFile, int end) { }

	// RVA: 0x146D1E4 Offset: 0x146D1E4 VA: 0x146D1E4
	public void SetAttributeData(string file, List<int> FieldsInFile, int endLine) { }

	// RVA: 0x146D2C8 Offset: 0x146D2C8 VA: 0x146D2C8
	public void LoadNamePack(string forenameString, string surNameString, string urlString) { }

	// RVA: 0x146D2D4 Offset: 0x146D2D4 VA: 0x146D2D4
	public void LoadNamePack(string[] fields) { }

	// RVA: 0x146D3D0 Offset: 0x146D3D0 VA: 0x146D3D0
	public static void RemovePlayer(int playerID) { }

	// RVA: 0x146D45C Offset: 0x146D45C VA: 0x146D45C
	public bool willSignforClub(short clubFromId) { }

	// RVA: 0x146D5FC Offset: 0x146D5FC VA: 0x146D5FC
	public static void AddAward(int playerID, AwardType type, int compType = 0, int compId = 0, int AvgRating = 0) { }

	// RVA: 0x146D6C0 Offset: 0x146D6C0 VA: 0x146D6C0
	public static void AddMonthAward(int playerID, AwardType type, int compType, int compId) { }

	// RVA: 0x146D7BC Offset: 0x146D7BC VA: 0x146D7BC
	public static List<PlayerAwardContainer> GetCurrentSeasonAwards(int playerId, string seasonId) { }

	// RVA: 0x146D86C Offset: 0x146D86C VA: 0x146D86C
	public static void SetSquadNo(int playerID, byte squadNo) { }

	// RVA: 0x146D910 Offset: 0x146D910 VA: 0x146D910
	public static byte GetSquadNo(int PlayerID) { }

	// RVA: 0x146D9A8 Offset: 0x146D9A8 VA: 0x146D9A8
	public static void SetSquadStatus(int playerID, ePlayerSquadStatus status) { }

	// RVA: 0x146625C Offset: 0x146625C VA: 0x146625C
	public static ePlayerSquadStatus GetSquadStatus(int playerID) { }

	// RVA: 0x1468E54 Offset: 0x1468E54 VA: 0x1468E54
	public static PlayerHiddenAttributes GetHiddenAttributes(int playerID) { }

	// RVA: 0x146DA4C Offset: 0x146DA4C VA: 0x146DA4C
	public static bool HasConcern(int playerID) { }

	// RVA: 0x146DB58 Offset: 0x146DB58 VA: 0x146DB58
	public static void ResetConcerns(int playerID) { }

	// RVA: 0x1467F68 Offset: 0x1467F68 VA: 0x1467F68
	public static PlayerConcernsManagedClub GetConcernsManagedClub(int playerID) { }

	// RVA: 0x1466C10 Offset: 0x1466C10 VA: 0x1466C10
	public static PlayerConcernsPromiseManager GetPromiseManager(int playerID) { }

	// RVA: 0x146DC58 Offset: 0x146DC58 VA: 0x146DC58
	public bool IsTransferWanted() { }

	// RVA: 0x146DC74 Offset: 0x146DC74 VA: 0x146DC74
	public ePlayerWantsTransferReason GetTransferWantedReason() { }

	// RVA: 0x146DCFC Offset: 0x146DCFC VA: 0x146DCFC
	private ePlayerWantsTransferReason DoesManagedPlayerWantTransfer() { }

	// RVA: 0x146DDF0 Offset: 0x146DDF0 VA: 0x146DDF0
	private ePlayerWantsTransferReason DoesUnmanagedPlayerWantTransfer() { }

	// RVA: 0x146DE60 Offset: 0x146DE60 VA: 0x146DE60
	public static bool HasGameTimeConcerns(int playerID) { }

	// RVA: 0x146AA08 Offset: 0x146AA08 VA: 0x146AA08
	public byte GetDescription() { }

	// RVA: 0x146E0C4 Offset: 0x146E0C4 VA: 0x146E0C4
	public void setLastBidDate(DateTime theDate) { }

	// RVA: 0x146E1C8 Offset: 0x146E1C8 VA: 0x146E1C8
	public int GenerateNewContractLengthForUnmanagedClub(int minimum = 1) { }

	// RVA: 0x146DF74 Offset: 0x146DF74 VA: 0x146DF74
	public byte GetPlayerDescriptionFromPosition(int position) { }

	// RVA: 0x146E2D4 Offset: 0x146E2D4 VA: 0x146E2D4
	public DateTime GetPotentialDate() { }

	// RVA: 0x146E4A0 Offset: 0x146E4A0 VA: 0x146E4A0
	public int GetDeclineAge() { }

	// RVA: 0x146E734 Offset: 0x146E734 VA: 0x146E734
	public int GetDeclineAge(int seed, int potentialAge, DateTime startDate, byte startAge) { }

	// RVA: 0x146E8C0 Offset: 0x146E8C0 VA: 0x146E8C0
	public PlayerRatingState GetRatingState() { }

	// RVA: 0x146E980 Offset: 0x146E980 VA: 0x146E980
	public static string GetStatusName(int transferAmount) { }

	// RVA: 0x146EA14 Offset: 0x146EA14 VA: 0x146EA14
	public static string GetSurname(int playerID) { }

	// RVA: 0x146EAC4 Offset: 0x146EAC4 VA: 0x146EAC4
	public static string GetPhotoFilename(int playerID) { }

	// RVA: 0x146EB5C Offset: 0x146EB5C VA: 0x146EB5C
	public static string GetForename(int playerID) { }

	// RVA: 0x146EBF4 Offset: 0x146EBF4 VA: 0x146EBF4
	public static void SetPendingTransferExists(int playerId, bool val) { }

	// RVA: 0x146EC9C Offset: 0x146EC9C VA: 0x146EC9C
	public static DateTime GetLastTransferDate(int playerID) { }

	// RVA: 0x146ED34 Offset: 0x146ED34 VA: 0x146ED34
	public static short GetCountryDataID(int playerID) { }

	// RVA: 0x146ADAC Offset: 0x146ADAC VA: 0x146ADAC
	public static int GetPosition(int playerID, bool preferred = False) { }

	// RVA: 0x146DF5C Offset: 0x146DF5C VA: 0x146DF5C
	public int GetPosition(bool preferred = False) { }

	// RVA: 0x146BD04 Offset: 0x146BD04 VA: 0x146BD04
	public bool IsGoalKeeper() { }

	// RVA: 0x146EDCC Offset: 0x146EDCC VA: 0x146EDCC
	public static int GetPreferredPosition(int playerID) { }

	// RVA: 0x146EE64 Offset: 0x146EE64 VA: 0x146EE64
	public static bool IsGoalKeeper(int playerID) { }

	// RVA: 0x146EED8 Offset: 0x146EED8 VA: 0x146EED8
	public static DateTime GetDateOfBirth(int playerID) { }

	// RVA: 0x146EF70 Offset: 0x146EF70 VA: 0x146EF70
	public static byte GetFoot(int playerID) { }

	// RVA: 0x146F008 Offset: 0x146F008 VA: 0x146F008
	public static byte GetHeight(int playerID) { }

	// RVA: 0x146F0A0 Offset: 0x146F0A0 VA: 0x146F0A0
	public static byte GetWeight(int playerID) { }

	// RVA: 0x146F138 Offset: 0x146F138 VA: 0x146F138
	public static byte GetSkinColour(int playerID) { }

	// RVA: 0x146F1D0 Offset: 0x146F1D0 VA: 0x146F1D0
	public static byte GetHairStyle(int playerID) { }

	// RVA: 0x146F268 Offset: 0x146F268 VA: 0x146F268
	public static byte GetHairColour(int playerID) { }

	// RVA: 0x146F300 Offset: 0x146F300 VA: 0x146F300
	public static byte GetFacialHair(int playerID) { }

	// RVA: 0x146F398 Offset: 0x146F398 VA: 0x146F398
	public byte GetPotential() { }

	// RVA: 0x146F3A0 Offset: 0x146F3A0 VA: 0x146F3A0
	public static RGYBCode GetRGYBCode(int playerID) { }

	// RVA: 0x146F438 Offset: 0x146F438 VA: 0x146F438
	public static bool GetIndecline(int playerID) { }

	// RVA: 0x146AB54 Offset: 0x146AB54 VA: 0x146AB54
	public static byte GetDescription(int playerID) { }

	// RVA: 0x146F4D0 Offset: 0x146F4D0 VA: 0x146F4D0
	public static string GetPlayerDescriptionString(int playerID) { }

	// RVA: 0x146F540 Offset: 0x146F540 VA: 0x146F540
	public static int GetPlayerDataID(int playerID) { }

	// RVA: 0x146F5E4 Offset: 0x146F5E4 VA: 0x146F5E4
	public static bool IsRespawn(int playerID) { }

	// RVA: 0x146F688 Offset: 0x146F688 VA: 0x146F688
	public static DateTime GetPlayerRespawnDate(int playerID) { }

	// RVA: 0x146F720 Offset: 0x146F720 VA: 0x146F720
	public bool HasRespawnedAnotherPlayer(int playerID) { }

	// RVA: 0x146F7B8 Offset: 0x146F7B8 VA: 0x146F7B8
	public static bool GetRetired(int playerID) { }

	// RVA: 0x146F858 Offset: 0x146F858 VA: 0x146F858
	public bool GetRetired() { }

	// RVA: 0x146F868 Offset: 0x146F868 VA: 0x146F868
	public int YearsToRetirement() { }

	// RVA: 0x146F89C Offset: 0x146F89C VA: 0x146F89C
	public static bool IsLoanedToClub(int playerID) { }

	// RVA: 0x146BA34 Offset: 0x146BA34 VA: 0x146BA34
	public bool IsLoanedToClub() { }

	// RVA: 0x146B928 Offset: 0x146B928 VA: 0x146B928
	public bool IsTransferBanned() { }

	// RVA: 0x146F93C Offset: 0x146F93C VA: 0x146F93C
	public bool IsInjured() { }

	// RVA: 0x146FB70 Offset: 0x146FB70 VA: 0x146FB70
	public bool NameContains(string searchString) { }

	// RVA: 0x146FC74 Offset: 0x146FC74 VA: 0x146FC74
	public bool IsSuitableForLoan() { }

	// RVA: 0x146FDB0 Offset: 0x146FDB0 VA: 0x146FDB0
	public bool HasBeenTransferedRecently() { }

	// RVA: 0x146FE88 Offset: 0x146FE88 VA: 0x146FE88
	public void CreateNewContract(int wage, DateTime expiryDate) { }

	// RVA: 0x146FE94 Offset: 0x146FE94 VA: 0x146FE94
	public bool IsSuspended(int assocID, int competitionType, int competitionID) { }

	// RVA: 0x14700A0 Offset: 0x14700A0 VA: 0x14700A0
	public double SeasonGameTimePercentage() { }

	// RVA: 0x1470160 Offset: 0x1470160 VA: 0x1470160
	public double SeasonForm() { }

	// RVA: 0x14701C4 Offset: 0x14701C4 VA: 0x14701C4
	public void NotAvailableForMatch(int assocID, int competitionType, int competitionID) { }

	// RVA: 0x14702C8 Offset: 0x14702C8 VA: 0x14702C8
	public void ReturnFromLoan(short clubId) { }

	// RVA: 0x147034C Offset: 0x147034C VA: 0x147034C
	public float GetRemainingContractYears() { }

	// RVA: 0x1470424 Offset: 0x1470424 VA: 0x1470424
	internal bool get_WillMoveOverseas() { }

	// RVA: 0x1470588 Offset: 0x1470588 VA: 0x1470588
	public bool IsBidable() { }

	// RVA: 0x1470690 Offset: 0x1470690 VA: 0x1470690
	internal void GenerateRating(byte maxPotential) { }

	// RVA: 0x146B1D4 Offset: 0x146B1D4 VA: 0x146B1D4
	public float GetValue() { }

	// RVA: 0x1470724 Offset: 0x1470724 VA: 0x1470724
	public static byte GetMorale(int playerID) { }

	// RVA: 0x1470AD4 Offset: 0x1470AD4 VA: 0x1470AD4
	public static byte CalcMorale(int playerID) { }

	// RVA: 0x1470928 Offset: 0x1470928 VA: 0x1470928
	public int CalcMoraleFromConcerns() { }

	// RVA: 0x1470BEC Offset: 0x1470BEC VA: 0x1470BEC
	public void IncrementMoraleBoost(int amount = 1) { }

	// RVA: 0x1470CB8 Offset: 0x1470CB8 VA: 0x1470CB8
	public byte GetRating(DateTime theDate) { }

	// RVA: 0x146B7B8 Offset: 0x146B7B8 VA: 0x146B7B8
	public byte GetRatingQuick() { }

	// RVA: 0x146C0F4 Offset: 0x146C0F4 VA: 0x146C0F4
	public byte GetRating() { }

	// RVA: 0x1470CDC Offset: 0x1470CDC VA: 0x1470CDC
	public double GetRatingPrecise(DateTime theDate, bool getTrainingIncrease = False) { }

	// RVA: 0x1471A8C Offset: 0x1471A8C VA: 0x1471A8C
	public static double GetIncreasingRatingFromSinWavePrecise(byte startRating, byte potentialRating, int startAge, int potentialAge, int currentAge) { }

	// RVA: 0x1471BA0 Offset: 0x1471BA0 VA: 0x1471BA0
	public static double GetDecreasingRatingFromSinWavePrecise(byte startRating, byte lowestRating, double startAge, double lowestRatingAge, int currentAge) { }

	// RVA: 0x1471600 Offset: 0x1471600 VA: 0x1471600
	private static bool ShouldUseIncreasingWave(bool inDecline, byte startRating, byte potentialRating, DateTime theDate, DateTime potentialDate) { }

	// RVA: 0x14716B4 Offset: 0x14716B4 VA: 0x14716B4
	private static double UseIncreasingWave(byte startRating, byte potentialRating, int currentDateDays, DateTime potentialDate, DateTime startDate) { }

	// RVA: 0x14717D8 Offset: 0x14717D8 VA: 0x14717D8
	private static double UseDecreasingWave(DateTime declineDate, DateTime startDate, int currentDateDays, byte potentialRating, bool longevity) { }

	// RVA: 0x1471BD0 Offset: 0x1471BD0 VA: 0x1471BD0
	public int GetRatingChangeDate(int year, int month) { }

	// RVA: 0x1471D20 Offset: 0x1471D20 VA: 0x1471D20
	public int GetTransferRating() { }

	// RVA: 0x1471E70 Offset: 0x1471E70 VA: 0x1471E70
	public double GetDisplayRatingPrecise() { }

	// RVA: 0x1472008 Offset: 0x1472008 VA: 0x1472008
	public double GetDisplayRatingAfterTraining() { }

	// RVA: 0x1472168 Offset: 0x1472168 VA: 0x1472168
	private static void .cctor() { }
}

// Namespace: 
