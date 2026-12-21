// namespace: (global)
// kind: class
// source: dump.cs lines 489586-489663

public class PlayerRespawnProfile // TypeDefIndex: 9554
{
	// Fields
	public const byte CONST_AGECAT_U18 = 0;
	public const byte CONST_AGECAT_U21 = 1;
	public const byte CONST_AGECAT_ALL = 2;
	public const byte CONST_NUM_AGE_CATEGORIES = 3;
	public const byte CONST_NUM_YOUTH_AGE_CATEGORIES = 2;
	public const byte CONST_NUM_RATING_BANDINGS = 6;
	public const byte CONST_RATING_BANDING_60_69 = 0;
	public const byte CONST_RATING_BANDING_70_79 = 1;
	public const byte CONST_RATING_BANDING_80_84 = 2;
	public const byte CONST_RATING_BANDING_85_89 = 3;
	public const byte CONST_RATING_BANDING_90_94 = 4;
	public const byte CONST_RATING_BANDING_95_99 = 5;
	private bool isInitialised; // 0x10
	public DateTime lastupdate; // 0x18
	public int[,] origsummary; // 0x20
	public int[,] currsummary; // 0x28
	public int[,] diffsummary; // 0x30
	public PlayerNationalityProfile[,,] origprofile; // 0x38
	public PlayerNationalityProfile[,,] currprofile; // 0x40
	public List<int> orderedAssociationIds; // 0x48
	public int lastassocrespawn; // 0x50
	public PlayerNationalityChance[,] nationalitychance; // 0x58
	public int firstRespawnPlayerId; // 0x60

	// Methods

	// RVA: 0x13EF76C Offset: 0x13EF76C VA: 0x13EF76C
	public void .ctor() { }

	// RVA: 0x13EF9F0 Offset: 0x13EF9F0 VA: 0x13EF9F0
	public void Init() { }

	// RVA: 0x13F07C8 Offset: 0x13F07C8 VA: 0x13F07C8
	public void ReInit() { }

	// RVA: 0x13EFE8C Offset: 0x13EFE8C VA: 0x13EFE8C
	internal void FillRespawnProfile(bool setOriginalRatings = False) { }

	// RVA: 0x13F07F0 Offset: 0x13F07F0 VA: 0x13F07F0
	public void ResetRespawnProfile() { }

	// RVA: 0x13F0584 Offset: 0x13F0584 VA: 0x13F0584
	public void RespawnProfileSetNationalityChance() { }

	// RVA: 0x13F01C8 Offset: 0x13F01C8 VA: 0x13F01C8
	public void RespawnProfileOrderNationalitiesByQuantity() { }

	// RVA: 0x13F0A1C Offset: 0x13F0A1C VA: 0x13F0A1C
	public void RespawnProfileAddPlayer(PlayerNationalityProfile[,,] profile, int position, byte age, byte rating, int countrydataid) { }

	// RVA: 0x13F0C70 Offset: 0x13F0C70 VA: 0x13F0C70
	public void RespawnProfileAddPlayerSummary(int[,] profile, byte age, byte rating) { }

	// RVA: 0x13EE664 Offset: 0x13EE664 VA: 0x13EE664
	public bool FillSummaryForRequiredRespawns() { }

	// RVA: 0x13EE8CC Offset: 0x13EE8CC VA: 0x13EE8CC
	public bool CheckSummaryForRequiredRespawns() { }

	// RVA: 0x13EE8AC Offset: 0x13EE8AC VA: 0x13EE8AC
	public static int GetRespawnProfileAgeCategory(int age) { }

	// RVA: 0x13EE854 Offset: 0x13EE854 VA: 0x13EE854
	public static byte GetRespawnProfileRatingBrand(byte rating) { }

	// RVA: 0x13EFC00 Offset: 0x13EFC00 VA: 0x13EFC00
	public static List<int[]> GetAssociationsPlayerCount() { }

	// RVA: 0x13F0D3C Offset: 0x13F0D3C VA: 0x13F0D3C
	public static string GetRatingBandString(int band) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3A068 Offset: 0xE3A068 VA: 0xE3A068
[Serializable]
