// namespace: (global)
// kind: class
// source: dump.cs lines 482760-482800

public class InjuredPlayers // TypeDefIndex: 9396
{
	// Fields
	public Dictionary<int, InjuredPlayer> Injuries; // 0x10
	public Dictionary<int, List<InjuredPlayer>> InjuriesThisSeason; // 0x18
	public Dictionary<int, List<InjuredPlayer>> InjuriesCompleted; // 0x20

	// Methods

	// RVA: 0x1BF4194 Offset: 0x1BF4194 VA: 0x1BF4194
	public void AddPlayerInjury(int playerId, DateTime startDate, DateTime endDate, int type) { }

	// RVA: 0x1BF43E4 Offset: 0x1BF43E4 VA: 0x1BF43E4
	public bool ReduceInjuryLength(int playerId, int NumDays) { }

	// RVA: 0x1BF4594 Offset: 0x1BF4594 VA: 0x1BF4594
	public void Process() { }

	// RVA: 0x1BF48A8 Offset: 0x1BF48A8 VA: 0x1BF48A8
	public void ClearSeasonHistory() { }

	// RVA: 0x1BF449C Offset: 0x1BF449C VA: 0x1BF449C
	public bool isRecovered(int playerId) { }

	// RVA: 0x1BF4910 Offset: 0x1BF4910 VA: 0x1BF4910
	public void Recovered(int playerId) { }

	// RVA: 0x1BF49C8 Offset: 0x1BF49C8 VA: 0x1BF49C8
	public void AddInjuryToCompletedList(int playerId, InjuredPlayer injury) { }

	// RVA: 0x1BF42F0 Offset: 0x1BF42F0 VA: 0x1BF42F0
	public void AddInjuryToSeasonList(int playerId, InjuredPlayer injury) { }

	// RVA: 0x1BF4ABC Offset: 0x1BF4ABC VA: 0x1BF4ABC
	public void Persist() { }

	// RVA: 0x1BF50EC Offset: 0x1BF50EC VA: 0x1BF50EC
	public void .ctor() { }
}

// Namespace: 
