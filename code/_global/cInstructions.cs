// namespace: (global)
// kind: class
// source: dump.cs lines 456027-456085

public class cInstructions // TypeDefIndex: 8802
{
	// Fields
	public byte formationid; // 0x10
	public SeFixtureInfo.TacticsOption attackingstyle; // 0x18
	public bool counterattack; // 0x20
	public bool menbehindball; // 0x21
	public SeFixtureInfo.TacticsOption width; // 0x28
	public SeFixtureInfo.TacticsOption mentality; // 0x30
	public SeFixtureInfo.TacticsOption passingstyleid; // 0x38
	public bool playoffside; // 0x40
	public SeFixtureInfo.TacticsOption pressingid; // 0x48
	public SeFixtureInfo.TacticsOption tacklingstyle; // 0x50
	public SeFixtureInfo.TacticsOption tempoid; // 0x58
	public bool tightmarking; // 0x60
	public bool useplaymaker; // 0x61
	public bool usetargetman; // 0x62
	public int[] plyrinst; // 0x68
	public SeFixtureInfo.TacticsRole[] playerRoles; // 0x70
	public SeFixtureInfo.TacticsOption attforwards; // 0x78
	public SeFixtureInfo.TacticsOption attmidfielders; // 0x80
	public SeFixtureInfo.TacticsOption attwingers; // 0x88
	public SeFixtureInfo.TacticsOption backline; // 0x90
	public SeFixtureInfo.TacticsOption creativity; // 0x98
	public SeFixtureInfo.TacticsOption captain; // 0xA0
	public SeFixtureInfo.TacticsOption penaltytaker; // 0xA8
	public SeFixtureInfo.TacticsOption deadballtakerleft; // 0xB0
	public SeFixtureInfo.TacticsOption deadballtakerright; // 0xB8
	public SeFixtureInfo.TacticsOption cornertakerleft; // 0xC0
	public SeFixtureInfo.TacticsOption cornertakerright; // 0xC8
	public int captainid; // 0xD0
	public int penaltytakerid; // 0xD4
	public int deadballtakerleftid; // 0xD8
	public int deadballtakerrightid; // 0xDC
	public int cornertakerleftid; // 0xE0
	public int cornertakerrightid; // 0xE4

	// Methods

	// RVA: 0x14B89F0 Offset: 0x14B89F0 VA: 0x14B89F0
	public void .ctor() { }

	// RVA: 0x14B8CFC Offset: 0x14B8CFC VA: 0x14B8CFC
	public bool equal(cInstructions inst) { }

	// RVA: 0x14B90B0 Offset: 0x14B90B0 VA: 0x14B90B0
	private bool PlayerRolesEqual(cInstructions inst) { }

	// RVA: 0x14B914C Offset: 0x14B914C VA: 0x14B914C
	public void copy(cInstructions inst) { }

	// RVA: 0x14B948C Offset: 0x14B948C VA: 0x14B948C
	public void ClearPlayerRoles() { }

	// RVA: 0x14B9580 Offset: 0x14B9580 VA: 0x14B9580
	public void RevertTacticsMods() { }
}

// Namespace: 
