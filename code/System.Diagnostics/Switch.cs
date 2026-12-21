// namespace: System.Diagnostics
// kind: class
// source: dump.cs lines 213335-213361

public abstract class Switch // TypeDefIndex: 2623
{
	// Fields
	private readonly string description; // 0x10
	private readonly string displayName; // 0x18
	private string switchValueString; // 0x20
	private string defaultValue; // 0x28
	private static List<WeakReference> switches; // 0x0
	private static int s_LastCollectionCount; // 0x8

	// Methods

	// RVA: 0x239F58C Offset: 0x239F58C VA: 0x239F58C
	protected void .ctor(string displayName, string description) { }

	// RVA: 0x239FAA4 Offset: 0x239FAA4 VA: 0x239FAA4
	protected void .ctor(string displayName, string description, string defaultSwitchValue) { }

	// RVA: 0x239FC3C Offset: 0x239FC3C VA: 0x239FC3C
	private static void _pruneCachedSwitches() { }

	// RVA: 0x23A009C Offset: 0x23A009C VA: 0x23A009C
	private static void .cctor() { }
}

// Namespace: System.Diagnostics
[AttributeUsageAttribute] // RVA: 0xDA2F84 Offset: 0xDA2F84 VA: 0xDA2F84
