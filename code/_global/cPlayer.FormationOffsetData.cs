// namespace: (global)
// kind: class
// source: dump.cs lines 451867-451897

public class cPlayer.FormationOffsetData // TypeDefIndex: 8638
{
	// Fields
	public formationActions formationAction; // 0x10
	public cPlayer formationActionTargetPlayer; // 0x18
	public v3d runDestination; // 0x20
	public float markingDistanceScore; // 0x28
	public Tactics.PosPriority markingPriority; // 0x2C
	public List<cPlayer.FormationMarking> markingOptions; // 0x30
	public bool secondaryMarker; // 0x38

	// Properties
	public bool IsSet { get; }
	public bool HasTargetPlayer { get; }

	// Methods

	// RVA: 0x108D994 Offset: 0x108D994 VA: 0x108D994
	public void Clear() { }

	// RVA: 0x108DA00 Offset: 0x108DA00 VA: 0x108DA00
	public bool get_IsSet() { }

	// RVA: 0x108DA10 Offset: 0x108DA10 VA: 0x108DA10
	public bool get_HasTargetPlayer() { }

	// RVA: 0x108DA20 Offset: 0x108DA20 VA: 0x108DA20
	public void .ctor() { }
}

// Namespace: 
