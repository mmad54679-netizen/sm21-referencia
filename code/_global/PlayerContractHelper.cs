// namespace: (global)
// kind: class
// source: dump.cs lines 489133-489218

public class PlayerContractHelper // TypeDefIndex: 9540
{
	// Fields
	public const byte MaxOneYearContractsPerClub = 3;
	[CompilerGeneratedAttribute] // RVA: 0xE421D8 Offset: 0xE421D8 VA: 0xE421D8
	private byte <teamOneYearContractCount>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE421E8 Offset: 0xE421E8 VA: 0xE421E8
	private double <leagueRatingMultiplier>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE421F8 Offset: 0xE421F8 VA: 0xE421F8
	private byte <leagueStartMonth>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE42208 Offset: 0xE42208 VA: 0xE42208
	private bool <isPlayableLeague>k__BackingField; // 0x21
	[CompilerGeneratedAttribute] // RVA: 0xE42218 Offset: 0xE42218 VA: 0xE42218
	private double <teamRatingMultiplier>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE42228 Offset: 0xE42228 VA: 0xE42228
	private byte <teamAverageRating>k__BackingField; // 0x30

	// Properties
	public byte teamOneYearContractCount { get; set; }
	public double leagueRatingMultiplier { get; set; }
	public byte leagueStartMonth { get; set; }
	public bool isPlayableLeague { get; set; }
	public double teamRatingMultiplier { get; set; }
	public byte teamAverageRating { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE53654 Offset: 0xE53654 VA: 0xE53654
	// RVA: 0x1469E1C Offset: 0x1469E1C VA: 0x1469E1C
	public byte get_teamOneYearContractCount() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53664 Offset: 0xE53664 VA: 0xE53664
	// RVA: 0x1469E24 Offset: 0x1469E24 VA: 0x1469E24
	public void set_teamOneYearContractCount(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE53674 Offset: 0xE53674 VA: 0xE53674
	// RVA: 0x1469E2C Offset: 0x1469E2C VA: 0x1469E2C
	public double get_leagueRatingMultiplier() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53684 Offset: 0xE53684 VA: 0xE53684
	// RVA: 0x1469E34 Offset: 0x1469E34 VA: 0x1469E34
	public void set_leagueRatingMultiplier(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE53694 Offset: 0xE53694 VA: 0xE53694
	// RVA: 0x1469E3C Offset: 0x1469E3C VA: 0x1469E3C
	public byte get_leagueStartMonth() { }

	[CompilerGeneratedAttribute] // RVA: 0xE536A4 Offset: 0xE536A4 VA: 0xE536A4
	// RVA: 0x1469E44 Offset: 0x1469E44 VA: 0x1469E44
	public void set_leagueStartMonth(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE536B4 Offset: 0xE536B4 VA: 0xE536B4
	// RVA: 0x1469E4C Offset: 0x1469E4C VA: 0x1469E4C
	public bool get_isPlayableLeague() { }

	[CompilerGeneratedAttribute] // RVA: 0xE536C4 Offset: 0xE536C4 VA: 0xE536C4
	// RVA: 0x1469E54 Offset: 0x1469E54 VA: 0x1469E54
	public void set_isPlayableLeague(bool value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE536D4 Offset: 0xE536D4 VA: 0xE536D4
	// RVA: 0x1469E60 Offset: 0x1469E60 VA: 0x1469E60
	public double get_teamRatingMultiplier() { }

	[CompilerGeneratedAttribute] // RVA: 0xE536E4 Offset: 0xE536E4 VA: 0xE536E4
	// RVA: 0x1469E68 Offset: 0x1469E68 VA: 0x1469E68
	public void set_teamRatingMultiplier(double value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE536F4 Offset: 0xE536F4 VA: 0xE536F4
	// RVA: 0x1469E70 Offset: 0x1469E70 VA: 0x1469E70
	public byte get_teamAverageRating() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53704 Offset: 0xE53704 VA: 0xE53704
	// RVA: 0x1469E78 Offset: 0x1469E78 VA: 0x1469E78
	public void set_teamAverageRating(byte value) { }

	// RVA: 0x1469E80 Offset: 0x1469E80 VA: 0x1469E80
	public void SetupLeague(short leagueId, double LeagueRatingMultiplier, byte LeagueStartMonth) { }

	// RVA: 0x1469FC8 Offset: 0x1469FC8 VA: 0x1469FC8
	public void SetupClub(double TeamRatingMultiplier, byte TeamAverageRating) { }

	// RVA: 0x146A070 Offset: 0x146A070 VA: 0x146A070
	public void .ctor() { }
}

// Namespace: 
