// namespace: Mono.Security.Interface
// kind: class
// source: dump.cs lines 171400-171428

public class Alert // TypeDefIndex: 1645
{
	// Fields
	private AlertLevel level; // 0x10
	private AlertDescription description; // 0x11

	// Properties
	public AlertLevel Level { get; }
	public AlertDescription Description { get; }

	// Methods

	// RVA: 0x256F348 Offset: 0x256F348 VA: 0x256F348
	public AlertLevel get_Level() { }

	// RVA: 0x256F350 Offset: 0x256F350 VA: 0x256F350
	public AlertDescription get_Description() { }

	// RVA: 0x256F358 Offset: 0x256F358 VA: 0x256F358
	public void .ctor(AlertDescription description) { }

	// RVA: 0x256F3D0 Offset: 0x256F3D0 VA: 0x256F3D0
	private void inferAlertLevel() { }

	// RVA: 0x256F410 Offset: 0x256F410 VA: 0x256F410 Slot: 3
	public override string ToString() { }
}

// Namespace: Mono.Security.Interface
