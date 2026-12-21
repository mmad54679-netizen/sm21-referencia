// namespace: (global)
// kind: class
// source: dump.cs lines 462203-462246

public abstract class ClubObjectivesData // TypeDefIndex: 8933
{
	// Fields
	public int ID; // 0x10
	public string Name; // 0x18
	public ClubObjectiveType ObjType; // 0x20
	public ClubObjectiveLength Length; // 0x24
	public ClubObjectiveSubType SubType; // 0x28
	public int StartSeasonID; // 0x2C
	public int EndSeasonID; // 0x30
	public bool Completed; // 0x34
	public bool Failed; // 0x35

	// Methods

	// RVA: 0x14902CC Offset: 0x14902CC VA: 0x14902CC Slot: 4
	public virtual void UpdateObjectiveProgress(bool endSeason = False) { }

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void CheckObjectiveComplete();

	// RVA: -1 Offset: -1 Slot: 6
	public abstract void SetUniqueProperties();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract string GetCurrentAmountDisplayText();

	// RVA: -1 Offset: -1 Slot: 8
	public abstract string GetTitle();

	// RVA: 0x14902D0 Offset: 0x14902D0 VA: 0x14902D0
	public void .ctor() { }

	// RVA: 0x14902F8 Offset: 0x14902F8 VA: 0x14902F8
	public void CompleteObjective() { }

	// RVA: 0x14907E0 Offset: 0x14907E0 VA: 0x14907E0
	public void FailObjective() { }

	// RVA: 0x1490C68 Offset: 0x1490C68 VA: 0x1490C68
	public void SetObjectiveTimeSpan() { }
}

// Namespace: 
