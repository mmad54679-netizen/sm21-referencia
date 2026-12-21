// namespace: System.Globalization
// kind: class
// source: dump.cs lines 71209-71241

public class DaylightTime // TypeDefIndex: 706
{
	// Fields
	internal DateTime m_start; // 0x10
	internal DateTime m_end; // 0x18
	internal TimeSpan m_delta; // 0x20

	// Properties
	public DateTime Start { get; }
	public DateTime End { get; }
	public TimeSpan Delta { get; }

	// Methods

	// RVA: 0x1D1B0A0 Offset: 0x1D1B0A0 VA: 0x1D1B0A0
	private void .ctor() { }

	// RVA: 0x1D1B0A8 Offset: 0x1D1B0A8 VA: 0x1D1B0A8
	public void .ctor(DateTime start, DateTime end, TimeSpan delta) { }

	// RVA: 0x1D1B0E8 Offset: 0x1D1B0E8 VA: 0x1D1B0E8
	public DateTime get_Start() { }

	// RVA: 0x1D1B0F0 Offset: 0x1D1B0F0 VA: 0x1D1B0F0
	public DateTime get_End() { }

	// RVA: 0x1D1B0F8 Offset: 0x1D1B0F8 VA: 0x1D1B0F8
	public TimeSpan get_Delta() { }
}

// Namespace: System.Globalization
[ComVisibleAttribute] // RVA: 0xD90224 Offset: 0xD90224 VA: 0xD90224
[Serializable]
