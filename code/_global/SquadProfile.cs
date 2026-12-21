// namespace: (global)
// kind: class
// source: dump.cs lines 504097-504221

public class SquadProfile // TypeDefIndex: 9780
{
	// Fields
	public const byte NUMBER_OF_TOP_PLAYERS = 18;
	[CompilerGeneratedAttribute] // RVA: 0xE45B98 Offset: 0xE45B98 VA: 0xE45B98
	private readonly SquadProfilePosition <Keepers>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE45BA8 Offset: 0xE45BA8 VA: 0xE45BA8
	private readonly SquadProfilePosition <Defenders>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE45BB8 Offset: 0xE45BB8 VA: 0xE45BB8
	private readonly SquadProfilePosition <Midfielders>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE45BC8 Offset: 0xE45BC8 VA: 0xE45BC8
	private readonly SquadProfilePosition <Forwards>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE45BD8 Offset: 0xE45BD8 VA: 0xE45BD8
	private short <topPlayersRatingAverage>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xE45BE8 Offset: 0xE45BE8 VA: 0xE45BE8
	private static readonly Dictionary<int, short> <profilePositionCount>k__BackingField; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE45BF8 Offset: 0xE45BF8 VA: 0xE45BF8
	private int <needsPositionType>k__BackingField; // 0x34

	// Properties
	public SquadProfilePosition Keepers { get; }
	public SquadProfilePosition Defenders { get; }
	public SquadProfilePosition Midfielders { get; }
	public SquadProfilePosition Forwards { get; }
	public short topPlayersRatingAverage { get; set; }
	private static Dictionary<int, short> profilePositionCount { get; }
	public int needsPositionType { get; set; }
	public bool keepersrequired { get; }
	public short topKeeperRatingAverage { get; }
	public bool defendersRequired { get; }
	public short topDefenderRatingAverage { get; }
	public bool midfieldersRequired { get; }
	public short topMidfielderRatingAverage { get; }
	public bool forwardsRequired { get; }
	public short topForwardRatingAverage { get; }
	public bool AnyPlayersRequired { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5A374 Offset: 0xE5A374 VA: 0xE5A374
	// RVA: 0x18A30A0 Offset: 0x18A30A0 VA: 0x18A30A0
	public SquadProfilePosition get_Keepers() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A384 Offset: 0xE5A384 VA: 0xE5A384
	// RVA: 0x18A30A8 Offset: 0x18A30A8 VA: 0x18A30A8
	public SquadProfilePosition get_Defenders() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A394 Offset: 0xE5A394 VA: 0xE5A394
	// RVA: 0x18A30B0 Offset: 0x18A30B0 VA: 0x18A30B0
	public SquadProfilePosition get_Midfielders() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A3A4 Offset: 0xE5A3A4 VA: 0xE5A3A4
	// RVA: 0x18A30B8 Offset: 0x18A30B8 VA: 0x18A30B8
	public SquadProfilePosition get_Forwards() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A3B4 Offset: 0xE5A3B4 VA: 0xE5A3B4
	// RVA: 0x18A30C0 Offset: 0x18A30C0 VA: 0x18A30C0
	public short get_topPlayersRatingAverage() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A3C4 Offset: 0xE5A3C4 VA: 0xE5A3C4
	// RVA: 0x18A30C8 Offset: 0x18A30C8 VA: 0x18A30C8
	public void set_topPlayersRatingAverage(short value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A3D4 Offset: 0xE5A3D4 VA: 0xE5A3D4
	// RVA: 0x18A30D0 Offset: 0x18A30D0 VA: 0x18A30D0
	private static Dictionary<int, short> get_profilePositionCount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A3E4 Offset: 0xE5A3E4 VA: 0xE5A3E4
	// RVA: 0x18A3138 Offset: 0x18A3138 VA: 0x18A3138
	public int get_needsPositionType() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A3F4 Offset: 0xE5A3F4 VA: 0xE5A3F4
	// RVA: 0x18A3140 Offset: 0x18A3140 VA: 0x18A3140
	public void set_needsPositionType(int value) { }

	// RVA: 0x18A3148 Offset: 0x18A3148 VA: 0x18A3148
	public bool get_keepersrequired() { }

	// RVA: 0x18A3164 Offset: 0x18A3164 VA: 0x18A3164
	public short get_topKeeperRatingAverage() { }

	// RVA: 0x18A3180 Offset: 0x18A3180 VA: 0x18A3180
	public bool get_defendersRequired() { }

	// RVA: 0x18A319C Offset: 0x18A319C VA: 0x18A319C
	public short get_topDefenderRatingAverage() { }

	// RVA: 0x18A31B8 Offset: 0x18A31B8 VA: 0x18A31B8
	public bool get_midfieldersRequired() { }

	// RVA: 0x18A31D4 Offset: 0x18A31D4 VA: 0x18A31D4
	public short get_topMidfielderRatingAverage() { }

	// RVA: 0x18A31F0 Offset: 0x18A31F0 VA: 0x18A31F0
	public bool get_forwardsRequired() { }

	// RVA: 0x18A320C Offset: 0x18A320C VA: 0x18A320C
	public short get_topForwardRatingAverage() { }

	// RVA: 0x18A3228 Offset: 0x18A3228 VA: 0x18A3228
	public bool get_AnyPlayersRequired() { }

	// RVA: 0x18A3288 Offset: 0x18A3288 VA: 0x18A3288
	public void Reset() { }

	// RVA: 0x18A32E8 Offset: 0x18A32E8 VA: 0x18A32E8
	public void RefreshClubTopPlayers(short clubid) { }

	// RVA: 0x18A39A8 Offset: 0x18A39A8 VA: 0x18A39A8
	public void Update() { }

	// RVA: 0x18A3A54 Offset: 0x18A3A54 VA: 0x18A3A54
	public bool tryGetRequiredPosition(RatingBandingGroup ratingBandings) { }

	// RVA: 0x18A3C44 Offset: 0x18A3C44 VA: 0x18A3C44
	internal bool ShouldMakeBid(PlayerData playerData) { }

	// RVA: 0x18A3CFC Offset: 0x18A3CFC VA: 0x18A3CFC
	public void .ctor() { }

	// RVA: 0x18A3DBC Offset: 0x18A3DBC VA: 0x18A3DBC
	private static void .cctor() { }
}

// Namespace: 
