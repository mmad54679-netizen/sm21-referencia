// namespace: (global)
// kind: class
// source: dump.cs lines 490600-490673

public class TrainingDrillManager // TypeDefIndex: 9571
{
	// Fields
	public Dictionary<int, TrainingPlayer> TrainingPlayer; // 0x10
	public Dictionary<int, DateTime> RestingPlayers; // 0x18
	public LastTrainingReport LastTrainingReport; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xE42928 Offset: 0xE42928 VA: 0xE42928
	private Dictionary<int, int> <SelectedDrills>k__BackingField; // 0x28
	public List<TrainingDrillInfo> TrainingPeriods; // 0x30
	public bool CanAutoPickDrills; // 0x38

	// Properties
	public Dictionary<int, int> SelectedDrills { get; set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE53E64 Offset: 0xE53E64 VA: 0xE53E64
	// RVA: 0x13AD4D0 Offset: 0x13AD4D0 VA: 0x13AD4D0
	public Dictionary<int, int> get_SelectedDrills() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53E74 Offset: 0xE53E74 VA: 0xE53E74
	// RVA: 0x13AD4D8 Offset: 0x13AD4D8 VA: 0x13AD4D8
	public void set_SelectedDrills(Dictionary<int, int> value) { }

	// RVA: 0x13AD4E0 Offset: 0x13AD4E0 VA: 0x13AD4E0
	public void .ctor() { }

	// RVA: 0x13A7FF8 Offset: 0x13A7FF8 VA: 0x13A7FF8
	public void Initialise() { }

	// RVA: 0x13A7868 Offset: 0x13A7868 VA: 0x13A7868
	public void AddTrainingPlayer(int playerId) { }

	// RVA: 0x13A91D4 Offset: 0x13A91D4 VA: 0x13A91D4
	public int DrillsByTime(int period, int day) { }

	// RVA: 0x13A9958 Offset: 0x13A9958 VA: 0x13A9958
	public int DrillIntensity(int period, int day) { }

	// RVA: 0x13AD6C0 Offset: 0x13AD6C0 VA: 0x13AD6C0
	public int DrillAutoPick(int period, int day) { }

	// RVA: 0x13AD770 Offset: 0x13AD770 VA: 0x13AD770
	public void setDrillsByTime(int period, int day, int value) { }

	// RVA: 0x13AD82C Offset: 0x13AD82C VA: 0x13AD82C
	public void setDrillIntensity(int period, int day, int value) { }

	// RVA: 0x13AD8E8 Offset: 0x13AD8E8 VA: 0x13AD8E8
	public void setDrillAutoPick(int period, int day, int value) { }

	// RVA: 0x13AD9A4 Offset: 0x13AD9A4 VA: 0x13AD9A4
	public void setDrillToAutoPick(int period, int day, int value) { }

	// RVA: 0x13ADAC4 Offset: 0x13ADAC4 VA: 0x13ADAC4
	public void ResetIntensityAndTime() { }

	// RVA: 0x13ADB58 Offset: 0x13ADB58 VA: 0x13ADB58
	public void AutoPickDrills_Default(List<int> days, List<int> unlockedDrills, bool drawTraining) { }

	// RVA: 0x13AE2B4 Offset: 0x13AE2B4 VA: 0x13AE2B4
	public int GetOverallDrillIntensity() { }

	// RVA: 0x13AE36C Offset: 0x13AE36C VA: 0x13AE36C
	public int getNumDrillsSet() { }

	// RVA: 0x13AE424 Offset: 0x13AE424 VA: 0x13AE424
	public void AutoPickBasicDrills() { }

	// RVA: 0x13AE428 Offset: 0x13AE428 VA: 0x13AE428
	public void AutoPickRandomDrills() { }
}

// Namespace: 
