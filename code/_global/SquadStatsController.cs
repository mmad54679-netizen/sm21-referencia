// namespace: (global)
// kind: class
// source: dump.cs lines 538300-538347

public class SquadStatsController : MonoBehaviour // TypeDefIndex: 10601
{
	// Fields
	private const int NumRows = 5;
	private short clubID; // 0x18
	private Dictionary<int, StatContainer> allPlayerStats; // 0x20
	private Transform container; // 0x28
	private Transform statsContainer; // 0x30
	private Transform goalsContainer; // 0x38
	private Transform assistsContainer; // 0x40
	private Transform avgContainer; // 0x48
	private Transform manOfMatchContainer; // 0x50
	private Transform yellowCardContainer; // 0x58
	private Transform redCardContainer; // 0x60

	// Properties
	public short ClubID { set; }

	// Methods

	// RVA: 0x18AB02C Offset: 0x18AB02C VA: 0x18AB02C
	public void set_ClubID(short value) { }

	// RVA: 0x18AB034 Offset: 0x18AB034 VA: 0x18AB034
	public void Awake() { }

	// RVA: 0x18AB444 Offset: 0x18AB444 VA: 0x18AB444
	public void OnEnable() { }

	// RVA: 0x18AB468 Offset: 0x18AB468 VA: 0x18AB468
	private void PopulatePlayerStatsData() { }

	// RVA: 0x18AB6B4 Offset: 0x18AB6B4 VA: 0x18AB6B4
	private void DrawStats() { }

	// RVA: 0x18ABA04 Offset: 0x18ABA04 VA: 0x18ABA04
	private Transform GetStatContainer(StatsViews statView) { }

	// RVA: 0x18ABA60 Offset: 0x18ABA60 VA: 0x18ABA60
	private Dictionary<int, StatContainer> GetTopFivePlayers(StatsViews statType) { }

	// RVA: 0x18ACA54 Offset: 0x18ACA54 VA: 0x18ACA54
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3C328 Offset: 0xE3C328 VA: 0xE3C328
[Serializable]
