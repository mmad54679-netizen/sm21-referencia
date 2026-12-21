// namespace: (global)
// kind: class
// source: dump.cs lines 479396-479427

public class FixturePlayer // TypeDefIndex: 9364
{
	// Fields
	public int playerId; // 0x10
	public short timeStarted; // 0x14
	public short timeFinished; // 0x16
	public byte performance; // 0x18

	// Properties
	public short TimePlayed { get; }
	public int Skill { get; }

	// Methods

	// RVA: 0x17F0770 Offset: 0x17F0770 VA: 0x17F0770
	public short get_TimePlayed() { }

	// RVA: 0x17F0780 Offset: 0x17F0780 VA: 0x17F0780
	public void CopyFrom(FixturePlayer _Player) { }

	// RVA: 0x17F07B4 Offset: 0x17F07B4 VA: 0x17F07B4
	public int get_Skill() { }

	// RVA: 0x17F0828 Offset: 0x17F0828 VA: 0x17F0828
	public void Update(int _PlayerId, short _timeStarted, short _timeFinished, byte _performance) { }

	// RVA: 0x17F083C Offset: 0x17F083C VA: 0x17F083C
	public void .ctor() { }
}

// Namespace: 
[Serializable]
