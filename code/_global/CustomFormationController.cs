// namespace: (global)
// kind: class
// source: dump.cs lines 502299-502399

public class CustomFormationController // TypeDefIndex: 9737
{
	// Fields
	public static CustomFormationController Instance; // 0x0
	public static FormationPosData[] CustomFormationSpaces; // 0x8
	public const int CustomFormationID1 = 28;
	public const int CustomFormationID2 = 29;
	public const int CustomFormationID3 = 30;
	public const int CustomFormationIDSoftSave = 31;
	public static List<int> CustomFormationIDs; // 0x10
	public const int MaxColumnCount = 5;
	public const int MaxWingCount = 3;
	public const int MinDefenceCount = 2;
	public const int MinMidfieldCount = 2;
	public const int MinForwardCount = 1;
	private int currLeftWingCount; // 0x10
	private int currRightWingCount; // 0x14
	private int currDefenceCount; // 0x18
	private int currMidfieldCount; // 0x1C
	private int currForwardCount; // 0x20
	public List<TacticsGridSpace> TacticSpaces; // 0x28
	public FormationPosData[] CurrentFormation; // 0x30
	public static bool SoftSavedFormation; // 0x18
	public static bool NewSavedFormation; // 0x19

	// Methods

	// RVA: 0x12ABDD4 Offset: 0x12ABDD4 VA: 0x12ABDD4
	public static CustomFormationController GetInstance() { }

	// RVA: 0x12ABF1C Offset: 0x12ABF1C VA: 0x12ABF1C
	public static void LoadSavedFormations() { }

	// RVA: 0x12AC104 Offset: 0x12AC104 VA: 0x12AC104
	public void InitCurrentFormation() { }

	// RVA: 0x12AC3AC Offset: 0x12AC3AC VA: 0x12AC3AC
	public void SoftSaveCustomFormation() { }

	// RVA: 0x12AC89C Offset: 0x12AC89C VA: 0x12AC89C
	public void SetCurrentWingAndPositionCounts() { }

	// RVA: 0x12AC8C0 Offset: 0x12AC8C0 VA: 0x12AC8C0
	private void SetCurrentWingCount() { }

	// RVA: 0x12ACA60 Offset: 0x12ACA60 VA: 0x12ACA60
	private void SetCurrentPositionCount() { }

	// RVA: 0x12ACCA0 Offset: 0x12ACCA0 VA: 0x12ACCA0
	public static int GetColumnCount(int column) { }

	// RVA: 0x12ACD94 Offset: 0x12ACD94 VA: 0x12ACD94
	public static int GetWingCount(TacticsGridSpace.GridSection gridSection) { }

	// RVA: 0x12ACE3C Offset: 0x12ACE3C VA: 0x12ACE3C
	public static int GetCurrentLeftWingCount() { }

	// RVA: 0x12ACEB0 Offset: 0x12ACEB0 VA: 0x12ACEB0
	public static int GetCurrentRightWingCount() { }

	// RVA: 0x12ACF24 Offset: 0x12ACF24 VA: 0x12ACF24
	public static int GetMinimumPositionCount(TacticsGridSpace.PositionSection positionSection) { }

	// RVA: 0x12ACF44 Offset: 0x12ACF44 VA: 0x12ACF44
	public static int GetPositionCount(TacticsGridSpace.PositionSection positionSection) { }

	// RVA: 0x12AD020 Offset: 0x12AD020 VA: 0x12AD020
	public static int GetCurrentDefenceCount() { }

	// RVA: 0x12AD094 Offset: 0x12AD094 VA: 0x12AD094
	public static int GetCurrentMidfieldCount() { }

	// RVA: 0x12AD108 Offset: 0x12AD108 VA: 0x12AD108
	public static int GetCurrentForwardCount() { }

	// RVA: 0x12AD17C Offset: 0x12AD17C VA: 0x12AD17C
	public void UpdateCurrentFormation(int formationIndex, TacticsGridSpace tacticSpace) { }

	// RVA: 0x12AD238 Offset: 0x12AD238 VA: 0x12AD238
	public void CheckFormationExists() { }

	// RVA: 0x12AD5F8 Offset: 0x12AD5F8 VA: 0x12AD5F8
	public static void ShowPositionError(TacticsGridSpace.PositionSection positionSection) { }

	// RVA: 0x12AD73C Offset: 0x12AD73C VA: 0x12AD73C
	private int FindCustomFormationSaveSlot() { }

	// RVA: 0x12AD878 Offset: 0x12AD878 VA: 0x12AD878
	public static void ShowWingError(TacticsGridSpace.GridSection gridSection) { }

	// RVA: 0x12AD934 Offset: 0x12AD934 VA: 0x12AD934
	public static void ShowColumnError() { }

	// RVA: 0x12ABE94 Offset: 0x12ABE94 VA: 0x12ABE94
	public void .ctor() { }

	// RVA: 0x12AD9A8 Offset: 0x12AD9A8 VA: 0x12AD9A8
	private static void .cctor() { }
}

// Namespace: 
