// namespace: (global)
// kind: class
// source: dump.cs lines 471008-471083

public class TrainingManager // TypeDefIndex: 9142
{
	// Fields
	public List<Training.TrainingSession> Sessions; // 0x10
	public Training.TrainingSession ManagerTraitSession; // 0x18
	public DateTime LastSessionDate; // 0x20
	public int SessionCount; // 0x28
	private int SessionCap; // 0x2C
	public TrainingReportSummary LastReportSummary; // 0x30
	public List<TrainingPlayerChanges> PlayerChanges; // 0x38
	public Dictionary<int, DateTime> ImprovedPlayers; // 0x40
	public static int TrainingCreditStartCost; // 0x0
	public int TrainingCreditCost; // 0x48
	public bool UsedRewardAd; // 0x4C
	public int TotalGameTime; // 0x50
	public float CapacityPen; // 0x54
	public int DebugYouthTraining; // 0x58

	// Methods

	// RVA: 0x16392C4 Offset: 0x16392C4 VA: 0x16392C4
	public void .ctor() { }

	// RVA: 0x163944C Offset: 0x163944C VA: 0x163944C
	public static void CalcTotalGameTime() { }

	// RVA: 0x1639508 Offset: 0x1639508 VA: 0x1639508
	public static void CalcCapacityPen() { }

	// RVA: 0x16395C0 Offset: 0x16395C0 VA: 0x16395C0
	public static bool HasUsedRewardAd() { }

	// RVA: 0x1639680 Offset: 0x1639680 VA: 0x1639680
	public static void SetUsedRewardAd(bool used) { }

	// RVA: 0x1639738 Offset: 0x1639738 VA: 0x1639738
	public static void AddImprovedPlayer(int playerID) { }

	// RVA: 0x16356A8 Offset: 0x16356A8 VA: 0x16356A8
	public bool IsTrainingAvailable() { }

	// RVA: 0x1639B04 Offset: 0x1639B04 VA: 0x1639B04
	public bool CanAddSession() { }

	// RVA: 0x1639B14 Offset: 0x1639B14 VA: 0x1639B14
	public int GetSessionCap() { }

	// RVA: 0x1639B3C Offset: 0x1639B3C VA: 0x1639B3C
	public bool SessionAtLimit(Training.TrainingSession sel) { }

	// RVA: 0x1639CAC Offset: 0x1639CAC VA: 0x1639CAC
	public void AddSession(Training.TrainingSession sessionType, int index) { }

	// RVA: 0x1639D38 Offset: 0x1639D38 VA: 0x1639D38
	public void RemoveSession(int index) { }

	// RVA: 0x1639DA4 Offset: 0x1639DA4 VA: 0x1639DA4
	public void EmptySessions() { }

	// RVA: 0x1639E30 Offset: 0x1639E30 VA: 0x1639E30
	public void SetDrillsAvailable() { }

	// RVA: 0x1639F0C Offset: 0x1639F0C VA: 0x1639F0C
	public void ResetSessions() { }

	// RVA: 0x1639F98 Offset: 0x1639F98 VA: 0x1639F98
	public static int[] GetIncreaseAmounts() { }

	// RVA: 0x163A1F8 Offset: 0x163A1F8 VA: 0x163A1F8
	public int GetFitnessIncrease() { }

	// RVA: 0x163A3F4 Offset: 0x163A3F4 VA: 0x163A3F4
	private static void .cctor() { }
}

// Namespace: 
