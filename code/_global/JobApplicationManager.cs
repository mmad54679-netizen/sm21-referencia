// namespace: (global)
// kind: class
// source: dump.cs lines 482801-482855

public class JobApplicationManager // TypeDefIndex: 9397
{
	// Fields
	private const int UserscountryLimit = 4;
	public Dictionary<int, DateTime> prevClubs; // 0x10
	public Dictionary<int, int> currentClubs; // 0x18
	public List<int> appliedClubs; // 0x20
	public DateTime nextVacancies; // 0x28
	public DateTime applicationLimit; // 0x30
	public bool midSeasonTakeover; // 0x38

	// Methods

	// RVA: 0x16885DC Offset: 0x16885DC VA: 0x16885DC
	public void .ctor() { }

	// RVA: 0x16885E4 Offset: 0x16885E4 VA: 0x16885E4
	public void .ctor(DateTime startDate) { }

	// RVA: 0x16886CC Offset: 0x16886CC VA: 0x16886CC
	public void ProcessVacancies() { }

	// RVA: 0x1688788 Offset: 0x1688788 VA: 0x1688788
	private bool ShouldGenerateVacancies() { }

	// RVA: 0x16888B4 Offset: 0x16888B4 VA: 0x16888B4
	private void GenerateVacancies(List<int> countries) { }

	// RVA: 0x1689068 Offset: 0x1689068 VA: 0x1689068
	public void RemoveClubs() { }

	// RVA: 0x168946C Offset: 0x168946C VA: 0x168946C
	public void ApplyForJob(short clubid) { }

	// RVA: 0x1689580 Offset: 0x1689580 VA: 0x1689580
	public bool MakeJobDecision(short clubid) { }

	// RVA: 0x1689628 Offset: 0x1689628 VA: 0x1689628
	public void ConfirmTakeJob(short clubID) { }

	// RVA: 0x16897DC Offset: 0x16897DC VA: 0x16897DC
	public void TakeJob(short clubid) { }

	// RVA: 0x1689918 Offset: 0x1689918 VA: 0x1689918
	public List<short> GetRandomSackedOffer(float percentage) { }

	// RVA: 0x1689F2C Offset: 0x1689F2C VA: 0x1689F2C
	public List<short> GetRandomOffer(float percentage) { }

	// RVA: 0x168A3C0 Offset: 0x168A3C0 VA: 0x168A3C0
	public void AddRandomOffer(int clubID, DateTime date) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39E78 Offset: 0xE39E78 VA: 0xE39E78
