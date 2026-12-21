// namespace: (global)
// kind: class
// source: dump.cs lines 504280-504365

public class TransferProfile // TypeDefIndex: 9782
{
	// Fields
	private const byte BANDINGS_RETIREMENT_YEARS_CUTOFF = 1;
	[CompilerGeneratedAttribute] // RVA: 0xE45C38 Offset: 0xE45C38 VA: 0xE45C38
	private readonly SquadProfile <squadProfile>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE45C48 Offset: 0xE45C48 VA: 0xE45C48
	private readonly TransferProfileData <originalProfile>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xE45C58 Offset: 0xE45C58 VA: 0xE45C58
	private readonly TransferProfileData <activeProfile>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE45C68 Offset: 0xE45C68 VA: 0xE45C68
	private readonly LoanProfile <loanProfile>k__BackingField; // 0x28

	// Properties
	public SquadProfile squadProfile { get; }
	public TransferProfileData originalProfile { get; }
	public TransferProfileData activeProfile { get; }
	public LoanProfile loanProfile { get; }
	public short averageAge { get; }
	public short originalAverageAge { get; }
	public short numPlayers { get; }
	public short originalNumPlayers { get; }
	public bool tryGetRequiredPosition { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE5A464 Offset: 0xE5A464 VA: 0xE5A464
	// RVA: 0x17B6014 Offset: 0x17B6014 VA: 0x17B6014
	public SquadProfile get_squadProfile() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A474 Offset: 0xE5A474 VA: 0xE5A474
	// RVA: 0x17B601C Offset: 0x17B601C VA: 0x17B601C
	public TransferProfileData get_originalProfile() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A484 Offset: 0xE5A484 VA: 0xE5A484
	// RVA: 0x17B6024 Offset: 0x17B6024 VA: 0x17B6024
	public TransferProfileData get_activeProfile() { }

	[CompilerGeneratedAttribute] // RVA: 0xE5A494 Offset: 0xE5A494 VA: 0xE5A494
	// RVA: 0x17B602C Offset: 0x17B602C VA: 0x17B602C
	public LoanProfile get_loanProfile() { }

	// RVA: 0x17B6034 Offset: 0x17B6034 VA: 0x17B6034
	public short get_averageAge() { }

	// RVA: 0x17B6050 Offset: 0x17B6050 VA: 0x17B6050
	public short get_originalAverageAge() { }

	// RVA: 0x17B606C Offset: 0x17B606C VA: 0x17B606C
	public short get_numPlayers() { }

	// RVA: 0x17B6088 Offset: 0x17B6088 VA: 0x17B6088
	public short get_originalNumPlayers() { }

	// RVA: 0x17B60A4 Offset: 0x17B60A4 VA: 0x17B60A4
	public void Reset() { }

	// RVA: 0x17B60E0 Offset: 0x17B60E0 VA: 0x17B60E0
	public void Update(short clubid, bool setOriginalRatings = False) { }

	// RVA: 0x17B675C Offset: 0x17B675C VA: 0x17B675C
	public void AdjustForReputation(int rep) { }

	// RVA: 0x17B5F5C Offset: 0x17B5F5C VA: 0x17B5F5C
	public void PlayerJoinedClub(int playerID, short clubToId, bool refreshClub) { }

	// RVA: 0x17B64D4 Offset: 0x17B64D4 VA: 0x17B64D4
	public void addToProfile(int playerid, bool setOriginalRatings) { }

	// RVA: 0x17B6A5C Offset: 0x17B6A5C VA: 0x17B6A5C
	public void RefreshClubTopPlayers(short clubId) { }

	// RVA: 0x17B6B48 Offset: 0x17B6B48 VA: 0x17B6B48
	public void removePlayer(int playerid) { }

	// RVA: 0x17B5FB4 Offset: 0x17B5FB4 VA: 0x17B5FB4
	public void PlayerLeftClub(int playerID, short clubID, bool refreshClub) { }

	// RVA: 0x17B6A30 Offset: 0x17B6A30 VA: 0x17B6A30
	public bool get_tryGetRequiredPosition() { }

	// RVA: 0x17B6C20 Offset: 0x17B6C20 VA: 0x17B6C20
	public void .ctor() { }
}

// Namespace: 
