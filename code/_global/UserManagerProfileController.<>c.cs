// namespace: (global)
// kind: class
// source: dump.cs lines 544580-544711

private sealed class UserManagerProfileController.<>c // TypeDefIndex: 10755
{
	// Fields
	public static readonly UserManagerProfileController.<>c <>9; // 0x0
	public static Func<ManagerTrait, bool> <>9__9_0; // 0x8
	public static Func<CareerEntry, short> <>9__20_1; // 0x10
	public static Func<CareerEntryList, IGrouping<short, CareerEntry>> <>9__20_0; // 0x18
	public static Func<KeyValuePair<string, CareerEntryList>, IEnumerable<CareerEntry>> <>9__21_0; // 0x20
	public static Func<CareerEntry, IEnumerable<SeasonHistory>> <>9__22_1; // 0x28
	public static Func<KeyValuePair<string, CareerEntryList>, IEnumerable<SeasonHistory>> <>9__22_0; // 0x30
	public static Func<SeasonHistory, int> <>9__23_0; // 0x38
	public static Func<SeasonHistory, int> <>9__23_1; // 0x40
	public static Func<SeasonHistory, int> <>9__23_2; // 0x48
	public static Func<SeasonHistory, int> <>9__23_3; // 0x50
	public static Func<SeasonHistory, int> <>9__23_4; // 0x58
	public static Func<SeasonHistory, int> <>9__23_5; // 0x60
	public static Func<SeasonHistory, int> <>9__23_6; // 0x68
	public static Func<SeasonHistory, int> <>9__23_7; // 0x70
	public static Func<Trophy, int> <>9__23_9; // 0x78
	public static Func<TrophyList, int> <>9__23_8; // 0x80
	public static Converter<ManagerTrait, UsersManagerTraits> <>9__27_1; // 0x88
	public static Func<UsersManagerTraits, ManagerType> <>9__28_0; // 0x90
	public static Func<IGrouping<ManagerType, UsersManagerTraits>, ManagerType> <>9__28_1; // 0x98
	public static Func<IGrouping<ManagerType, UsersManagerTraits>, List<UsersManagerTraits>> <>9__28_2; // 0xA0
	public static Func<UsersManagerTraits, int> <>9__28_6; // 0xA8
	public static Func<KeyValuePair<ManagerType, List<UsersManagerTraits>>, int> <>9__28_3; // 0xB0
	public static Func<KeyValuePair<ManagerType, List<UsersManagerTraits>>, ManagerType> <>9__28_4; // 0xB8
	public static Func<KeyValuePair<ManagerType, List<UsersManagerTraits>>, List<UsersManagerTraits>> <>9__28_5; // 0xC0
	public static UnityAction <>9__54_0; // 0xC8
	public static UnityAction <>9__58_1; // 0xD0
	public static UnityAction <>9__58_0; // 0xD8
	public static UnityAction <>9__62_1; // 0xE0
	public static UnityAction <>9__62_0; // 0xE8

	// Methods

	// RVA: 0x162A6D4 Offset: 0x162A6D4 VA: 0x162A6D4
	private static void .cctor() { }

	// RVA: 0x162A738 Offset: 0x162A738 VA: 0x162A738
	public void .ctor() { }

	// RVA: 0x162A740 Offset: 0x162A740 VA: 0x162A740
	internal bool <PopulateStaticManagerTraits>b__9_0(ManagerTrait i) { }

	// RVA: 0x162A758 Offset: 0x162A758 VA: 0x162A758
	internal IGrouping<short, CareerEntry> <ManagedInMultipleCountries>b__20_0(CareerEntryList i) { }

	// RVA: 0x162A860 Offset: 0x162A860 VA: 0x162A860
	internal short <ManagedInMultipleCountries>b__20_1(CareerEntry x) { }

	// RVA: 0x162A87C Offset: 0x162A87C VA: 0x162A87C
	internal IEnumerable<CareerEntry> <GetAllCareerEntries>b__21_0(KeyValuePair<string, CareerEntryList> i) { }

	// RVA: 0x162A8C8 Offset: 0x162A8C8 VA: 0x162A8C8
	internal IEnumerable<SeasonHistory> <GetAllSeasonHistory>b__22_0(KeyValuePair<string, CareerEntryList> i) { }

	// RVA: 0x162A9C0 Offset: 0x162A9C0 VA: 0x162A9C0
	internal IEnumerable<SeasonHistory> <GetAllSeasonHistory>b__22_1(CareerEntry s) { }

	// RVA: 0x162AA1C Offset: 0x162AA1C VA: 0x162AA1C
	internal int <GetAllSeasonsStats>b__23_0(SeasonHistory i) { }

	// RVA: 0x162AA34 Offset: 0x162AA34 VA: 0x162AA34
	internal int <GetAllSeasonsStats>b__23_1(SeasonHistory i) { }

	// RVA: 0x162AA4C Offset: 0x162AA4C VA: 0x162AA4C
	internal int <GetAllSeasonsStats>b__23_2(SeasonHistory i) { }

	// RVA: 0x162AA64 Offset: 0x162AA64 VA: 0x162AA64
	internal int <GetAllSeasonsStats>b__23_3(SeasonHistory i) { }

	// RVA: 0x162AA7C Offset: 0x162AA7C VA: 0x162AA7C
	internal int <GetAllSeasonsStats>b__23_4(SeasonHistory i) { }

	// RVA: 0x162AA94 Offset: 0x162AA94 VA: 0x162AA94
	internal int <GetAllSeasonsStats>b__23_5(SeasonHistory i) { }

	// RVA: 0x162AAAC Offset: 0x162AAAC VA: 0x162AAAC
	internal int <GetAllSeasonsStats>b__23_6(SeasonHistory i) { }

	// RVA: 0x162AAC4 Offset: 0x162AAC4 VA: 0x162AAC4
	internal int <GetAllSeasonsStats>b__23_7(SeasonHistory i) { }

	// RVA: 0x162AADC Offset: 0x162AADC VA: 0x162AADC
	internal int <GetAllSeasonsStats>b__23_8(TrophyList i) { }

	// RVA: 0x162ABD4 Offset: 0x162ABD4 VA: 0x162ABD4
	internal int <GetAllSeasonsStats>b__23_9(Trophy t) { }

	// RVA: 0x162ABEC Offset: 0x162ABEC VA: 0x162ABEC
	internal UsersManagerTraits <AddBaseManagerTraits>b__27_1(ManagerTrait x) { }

	// RVA: 0x162AC50 Offset: 0x162AC50 VA: 0x162AC50
	internal ManagerType <SetBaseManager>b__28_0(UsersManagerTraits x) { }

	// RVA: 0x162AC68 Offset: 0x162AC68 VA: 0x162AC68
	internal ManagerType <SetBaseManager>b__28_1(IGrouping<ManagerType, UsersManagerTraits> i) { }

	// RVA: 0x162AD14 Offset: 0x162AD14 VA: 0x162AD14
	internal List<UsersManagerTraits> <SetBaseManager>b__28_2(IGrouping<ManagerType, UsersManagerTraits> i) { }

	// RVA: 0x162AD64 Offset: 0x162AD64 VA: 0x162AD64
	internal int <SetBaseManager>b__28_3(KeyValuePair<ManagerType, List<UsersManagerTraits>> i) { }

	// RVA: 0x162AE50 Offset: 0x162AE50 VA: 0x162AE50
	internal int <SetBaseManager>b__28_6(UsersManagerTraits x) { }

	// RVA: 0x162AE68 Offset: 0x162AE68 VA: 0x162AE68
	internal ManagerType <SetBaseManager>b__28_4(KeyValuePair<ManagerType, List<UsersManagerTraits>> y) { }

	// RVA: 0x162AEAC Offset: 0x162AEAC VA: 0x162AEAC
	internal List<UsersManagerTraits> <SetBaseManager>b__28_5(KeyValuePair<ManagerType, List<UsersManagerTraits>> z) { }

	// RVA: 0x162AEF0 Offset: 0x162AEF0 VA: 0x162AEF0
	internal void <ResetSaveCallback>b__54_0() { }

	// RVA: 0x162AF84 Offset: 0x162AF84 VA: 0x162AF84
	internal void <SpecialOfferSetNewCallback>b__58_1() { }

	// RVA: 0x162B018 Offset: 0x162B018 VA: 0x162B018
	internal void <SpecialOfferSetNewCallback>b__58_0() { }

	// RVA: 0x162B0AC Offset: 0x162B0AC VA: 0x162B0AC
	internal void <SetNewFreePackRewardVideoDateCallback>b__62_1() { }

	// RVA: 0x162B134 Offset: 0x162B134 VA: 0x162B134
	internal void <SetNewFreePackRewardVideoDateCallback>b__62_0() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C688 Offset: 0xE3C688 VA: 0xE3C688
