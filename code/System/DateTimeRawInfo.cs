// namespace: System
// kind: struct
// source: dump.cs lines 48702-48728

internal struct DateTimeRawInfo // TypeDefIndex: 235
{
	// Fields
	private int* num; // 0x0
	internal int numCount; // 0x8
	internal int month; // 0xC
	internal int year; // 0x10
	internal int dayOfWeek; // 0x14
	internal int era; // 0x18
	internal DateTimeParse.TM timeMark; // 0x1C
	internal double fraction; // 0x20
	internal bool hasSameDateAndTimeSeparators; // 0x28
	internal bool timeZone; // 0x29

	// Methods

	// RVA: 0xF52574 Offset: 0xF52574 VA: 0xF52574
	internal void Init(int* numberBuffer) { }

	// RVA: 0xF52598 Offset: 0xF52598 VA: 0xF52598
	internal void AddNumber(int value) { }

	// RVA: 0xF525B0 Offset: 0xF525B0 VA: 0xF525B0
	internal int GetNumber(int index) { }
}

// Namespace: System
