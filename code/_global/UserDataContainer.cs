// namespace: (global)
// kind: class
// source: dump.cs lines 519828-520119

public class UserDataContainer // TypeDefIndex: 10167
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xE46DB8 Offset: 0xE46DB8 VA: 0xE46DB8
	private long <LastClaim>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE46DC8 Offset: 0xE46DC8 VA: 0xE46DC8
	private int <CurObtainedManagerPoints>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE46DD8 Offset: 0xE46DD8 VA: 0xE46DD8
	private long <LastItemRequest>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE46DE8 Offset: 0xE46DE8 VA: 0xE46DE8
	private bool <DailyLoginReset>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE46DF8 Offset: 0xE46DF8 VA: 0xE46DF8
	private long <NextAvailableDailyLoginReward>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE46E08 Offset: 0xE46E08 VA: 0xE46E08
	private List<long> <ClaimedDates>k__BackingField; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xE46E18 Offset: 0xE46E18 VA: 0xE46E18
	private int <ClaimedDays>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xE46E28 Offset: 0xE46E28 VA: 0xE46E28
	private long <FreePackDate>k__BackingField; // 0x48
	[CompilerGeneratedAttribute] // RVA: 0xE46E38 Offset: 0xE46E38 VA: 0xE46E38
	private int <Credits>k__BackingField; // 0x50
	[CompilerGeneratedAttribute] // RVA: 0xE46E48 Offset: 0xE46E48 VA: 0xE46E48
	private int <ManagerLevel>k__BackingField; // 0x54
	[CompilerGeneratedAttribute] // RVA: 0xE46E58 Offset: 0xE46E58 VA: 0xE46E58
	private UserManagerProfileContainer <UserManagerProfile>k__BackingField; // 0x58
	[CompilerGeneratedAttribute] // RVA: 0xE46E68 Offset: 0xE46E68 VA: 0xE46E68
	private long <RegistrationDate>k__BackingField; // 0x60
	[CompilerGeneratedAttribute] // RVA: 0xE46E78 Offset: 0xE46E78 VA: 0xE46E78
	private List<PurchasedShopItem> <PurchasedShopItems>k__BackingField; // 0x68
	[CompilerGeneratedAttribute] // RVA: 0xE46E88 Offset: 0xE46E88 VA: 0xE46E88
	private double <PurchaseTotal>k__BackingField; // 0x70
	[CompilerGeneratedAttribute] // RVA: 0xE46E98 Offset: 0xE46E98 VA: 0xE46E98
	private string <Uid>k__BackingField; // 0x78
	[CompilerGeneratedAttribute] // RVA: 0xE46EA8 Offset: 0xE46EA8 VA: 0xE46EA8
	private int <Boosts>k__BackingField; // 0x80
	[CompilerGeneratedAttribute] // RVA: 0xE46EB8 Offset: 0xE46EB8 VA: 0xE46EB8
	private int <SaveSlots>k__BackingField; // 0x84
	[CompilerGeneratedAttribute] // RVA: 0xE46EC8 Offset: 0xE46EC8 VA: 0xE46EC8
	private bool <VIP>k__BackingField; // 0x88
	[CompilerGeneratedAttribute] // RVA: 0xE46ED8 Offset: 0xE46ED8 VA: 0xE46ED8
	private bool <ReleaseRewardClaimed>k__BackingField; // 0x89
	[CompilerGeneratedAttribute] // RVA: 0xE46EE8 Offset: 0xE46EE8 VA: 0xE46EE8
	private int <NumSupportMsgs>k__BackingField; // 0x8C
	[CompilerGeneratedAttribute] // RVA: 0xE46EF8 Offset: 0xE46EF8 VA: 0xE46EF8
	private int <XPRewardedBoosts>k__BackingField; // 0x90
	[CompilerGeneratedAttribute] // RVA: 0xE46F08 Offset: 0xE46F08 VA: 0xE46F08
	private int <XPRewardedCredits>k__BackingField; // 0x94
	[CompilerGeneratedAttribute] // RVA: 0xE46F18 Offset: 0xE46F18 VA: 0xE46F18
	private int <XPRewardedManagerPoints>k__BackingField; // 0x98

	// Properties
	[JsonPropertyAttribute] // RVA: 0xE6D4C0 Offset: 0xE6D4C0 VA: 0xE6D4C0
	public long LastClaim { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D4F8 Offset: 0xE6D4F8 VA: 0xE6D4F8
	public int CurObtainedManagerPoints { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D530 Offset: 0xE6D530 VA: 0xE6D530
	public long LastItemRequest { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D568 Offset: 0xE6D568 VA: 0xE6D568
	[JsonConverterAttribute] // RVA: 0xE6D568 Offset: 0xE6D568 VA: 0xE6D568
	public bool DailyLoginReset { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D5F0 Offset: 0xE6D5F0 VA: 0xE6D5F0
	public long NextAvailableDailyLoginReward { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D628 Offset: 0xE6D628 VA: 0xE6D628
	public List<long> ClaimedDates { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D660 Offset: 0xE6D660 VA: 0xE6D660
	public int ClaimedDays { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D698 Offset: 0xE6D698 VA: 0xE6D698
	public long FreePackDate { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D6D0 Offset: 0xE6D6D0 VA: 0xE6D6D0
	public int Credits { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D708 Offset: 0xE6D708 VA: 0xE6D708
	public int ManagerLevel { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D740 Offset: 0xE6D740 VA: 0xE6D740
	public UserManagerProfileContainer UserManagerProfile { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D778 Offset: 0xE6D778 VA: 0xE6D778
	public long RegistrationDate { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D7B0 Offset: 0xE6D7B0 VA: 0xE6D7B0
	public List<PurchasedShopItem> PurchasedShopItems { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D7E8 Offset: 0xE6D7E8 VA: 0xE6D7E8
	public double PurchaseTotal { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D820 Offset: 0xE6D820 VA: 0xE6D820
	public string Uid { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D858 Offset: 0xE6D858 VA: 0xE6D858
	public int Boosts { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D890 Offset: 0xE6D890 VA: 0xE6D890
	public int SaveSlots { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D8C8 Offset: 0xE6D8C8 VA: 0xE6D8C8
	[JsonConverterAttribute] // RVA: 0xE6D8C8 Offset: 0xE6D8C8 VA: 0xE6D8C8
	public bool VIP { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D950 Offset: 0xE6D950 VA: 0xE6D950
	[JsonConverterAttribute] // RVA: 0xE6D950 Offset: 0xE6D950 VA: 0xE6D950
	public bool ReleaseRewardClaimed { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6D9D8 Offset: 0xE6D9D8 VA: 0xE6D9D8
	public int NumSupportMsgs { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6DA10 Offset: 0xE6DA10 VA: 0xE6DA10
	public int XPRewardedBoosts { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6DA48 Offset: 0xE6DA48 VA: 0xE6DA48
	public int XPRewardedCredits { get; set; }
	[JsonPropertyAttribute] // RVA: 0xE6DA80 Offset: 0xE6DA80 VA: 0xE6DA80
	public int XPRewardedManagerPoints { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5D21C Offset: 0xE5D21C VA: 0xE5D21C
	// RVA: 0x162367C Offset: 0x162367C VA: 0x162367C
	public long get_LastClaim() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D22C Offset: 0xE5D22C VA: 0xE5D22C
	// RVA: 0x1623684 Offset: 0x1623684 VA: 0x1623684
	public void set_LastClaim(long value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D23C Offset: 0xE5D23C VA: 0xE5D23C
	// RVA: 0x162368C Offset: 0x162368C VA: 0x162368C
	public int get_CurObtainedManagerPoints() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D24C Offset: 0xE5D24C VA: 0xE5D24C
	// RVA: 0x1623694 Offset: 0x1623694 VA: 0x1623694
	public void set_CurObtainedManagerPoints(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D25C Offset: 0xE5D25C VA: 0xE5D25C
	// RVA: 0x162369C Offset: 0x162369C VA: 0x162369C
	public long get_LastItemRequest() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D26C Offset: 0xE5D26C VA: 0xE5D26C
	// RVA: 0x16236A4 Offset: 0x16236A4 VA: 0x16236A4
	public void set_LastItemRequest(long value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D27C Offset: 0xE5D27C VA: 0xE5D27C
	// RVA: 0x16236AC Offset: 0x16236AC VA: 0x16236AC
	public bool get_DailyLoginReset() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D28C Offset: 0xE5D28C VA: 0xE5D28C
	// RVA: 0x16236B4 Offset: 0x16236B4 VA: 0x16236B4
	public void set_DailyLoginReset(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D29C Offset: 0xE5D29C VA: 0xE5D29C
	// RVA: 0x16236C0 Offset: 0x16236C0 VA: 0x16236C0
	public long get_NextAvailableDailyLoginReward() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D2AC Offset: 0xE5D2AC VA: 0xE5D2AC
	// RVA: 0x16236C8 Offset: 0x16236C8 VA: 0x16236C8
	public void set_NextAvailableDailyLoginReward(long value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D2BC Offset: 0xE5D2BC VA: 0xE5D2BC
	// RVA: 0x16236D0 Offset: 0x16236D0 VA: 0x16236D0
	public List<long> get_ClaimedDates() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D2CC Offset: 0xE5D2CC VA: 0xE5D2CC
	// RVA: 0x16236D8 Offset: 0x16236D8 VA: 0x16236D8
	public void set_ClaimedDates(List<long> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D2DC Offset: 0xE5D2DC VA: 0xE5D2DC
	// RVA: 0x16236E0 Offset: 0x16236E0 VA: 0x16236E0
	public int get_ClaimedDays() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D2EC Offset: 0xE5D2EC VA: 0xE5D2EC
	// RVA: 0x16236E8 Offset: 0x16236E8 VA: 0x16236E8
	public void set_ClaimedDays(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D2FC Offset: 0xE5D2FC VA: 0xE5D2FC
	// RVA: 0x16236F0 Offset: 0x16236F0 VA: 0x16236F0
	public long get_FreePackDate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D30C Offset: 0xE5D30C VA: 0xE5D30C
	// RVA: 0x16236F8 Offset: 0x16236F8 VA: 0x16236F8
	public void set_FreePackDate(long value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D31C Offset: 0xE5D31C VA: 0xE5D31C
	// RVA: 0x1623700 Offset: 0x1623700 VA: 0x1623700
	public int get_Credits() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D32C Offset: 0xE5D32C VA: 0xE5D32C
	// RVA: 0x1623708 Offset: 0x1623708 VA: 0x1623708
	public void set_Credits(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D33C Offset: 0xE5D33C VA: 0xE5D33C
	// RVA: 0x1623710 Offset: 0x1623710 VA: 0x1623710
	public int get_ManagerLevel() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D34C Offset: 0xE5D34C VA: 0xE5D34C
	// RVA: 0x1623718 Offset: 0x1623718 VA: 0x1623718
	public void set_ManagerLevel(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D35C Offset: 0xE5D35C VA: 0xE5D35C
	// RVA: 0x1623720 Offset: 0x1623720 VA: 0x1623720
	public UserManagerProfileContainer get_UserManagerProfile() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D36C Offset: 0xE5D36C VA: 0xE5D36C
	// RVA: 0x1623728 Offset: 0x1623728 VA: 0x1623728
	public void set_UserManagerProfile(UserManagerProfileContainer value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D37C Offset: 0xE5D37C VA: 0xE5D37C
	// RVA: 0x1623730 Offset: 0x1623730 VA: 0x1623730
	public long get_RegistrationDate() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D38C Offset: 0xE5D38C VA: 0xE5D38C
	// RVA: 0x1623738 Offset: 0x1623738 VA: 0x1623738
	public void set_RegistrationDate(long value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D39C Offset: 0xE5D39C VA: 0xE5D39C
	// RVA: 0x1623740 Offset: 0x1623740 VA: 0x1623740
	public List<PurchasedShopItem> get_PurchasedShopItems() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D3AC Offset: 0xE5D3AC VA: 0xE5D3AC
	// RVA: 0x1623748 Offset: 0x1623748 VA: 0x1623748
	public void set_PurchasedShopItems(List<PurchasedShopItem> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D3BC Offset: 0xE5D3BC VA: 0xE5D3BC
	// RVA: 0x1623750 Offset: 0x1623750 VA: 0x1623750
	public double get_PurchaseTotal() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D3CC Offset: 0xE5D3CC VA: 0xE5D3CC
	// RVA: 0x1623758 Offset: 0x1623758 VA: 0x1623758
	public void set_PurchaseTotal(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D3DC Offset: 0xE5D3DC VA: 0xE5D3DC
	// RVA: 0x1623760 Offset: 0x1623760 VA: 0x1623760
	public string get_Uid() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D3EC Offset: 0xE5D3EC VA: 0xE5D3EC
	// RVA: 0x1623768 Offset: 0x1623768 VA: 0x1623768
	public void set_Uid(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D3FC Offset: 0xE5D3FC VA: 0xE5D3FC
	// RVA: 0x1623770 Offset: 0x1623770 VA: 0x1623770
	public int get_Boosts() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D40C Offset: 0xE5D40C VA: 0xE5D40C
	// RVA: 0x1623778 Offset: 0x1623778 VA: 0x1623778
	public void set_Boosts(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D41C Offset: 0xE5D41C VA: 0xE5D41C
	// RVA: 0x1623780 Offset: 0x1623780 VA: 0x1623780
	public int get_SaveSlots() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D42C Offset: 0xE5D42C VA: 0xE5D42C
	// RVA: 0x1623788 Offset: 0x1623788 VA: 0x1623788
	public void set_SaveSlots(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D43C Offset: 0xE5D43C VA: 0xE5D43C
	// RVA: 0x1623790 Offset: 0x1623790 VA: 0x1623790
	public bool get_VIP() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D44C Offset: 0xE5D44C VA: 0xE5D44C
	// RVA: 0x1623798 Offset: 0x1623798 VA: 0x1623798
	public void set_VIP(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D45C Offset: 0xE5D45C VA: 0xE5D45C
	// RVA: 0x16237A4 Offset: 0x16237A4 VA: 0x16237A4
	public bool get_ReleaseRewardClaimed() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D46C Offset: 0xE5D46C VA: 0xE5D46C
	// RVA: 0x16237AC Offset: 0x16237AC VA: 0x16237AC
	public void set_ReleaseRewardClaimed(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D47C Offset: 0xE5D47C VA: 0xE5D47C
	// RVA: 0x16237B8 Offset: 0x16237B8 VA: 0x16237B8
	public int get_NumSupportMsgs() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D48C Offset: 0xE5D48C VA: 0xE5D48C
	// RVA: 0x16237C0 Offset: 0x16237C0 VA: 0x16237C0
	public void set_NumSupportMsgs(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D49C Offset: 0xE5D49C VA: 0xE5D49C
	// RVA: 0x16237C8 Offset: 0x16237C8 VA: 0x16237C8
	public int get_XPRewardedBoosts() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D4AC Offset: 0xE5D4AC VA: 0xE5D4AC
	// RVA: 0x16237D0 Offset: 0x16237D0 VA: 0x16237D0
	public void set_XPRewardedBoosts(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D4BC Offset: 0xE5D4BC VA: 0xE5D4BC
	// RVA: 0x16237D8 Offset: 0x16237D8 VA: 0x16237D8
	public int get_XPRewardedCredits() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D4CC Offset: 0xE5D4CC VA: 0xE5D4CC
	// RVA: 0x16237E0 Offset: 0x16237E0 VA: 0x16237E0
	public void set_XPRewardedCredits(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D4DC Offset: 0xE5D4DC VA: 0xE5D4DC
	// RVA: 0x16237E8 Offset: 0x16237E8 VA: 0x16237E8
	public int get_XPRewardedManagerPoints() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5D4EC Offset: 0xE5D4EC VA: 0xE5D4EC
	// RVA: 0x16237F0 Offset: 0x16237F0 VA: 0x16237F0
	public void set_XPRewardedManagerPoints(int value) { }

	// RVA: 0x16237F8 Offset: 0x16237F8 VA: 0x16237F8
	public void .ctor() { }
}

// Namespace: 
