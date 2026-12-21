// namespace: System.Net.NetworkInformation
// kind: class
// source: dump.cs lines 224919-224949

public abstract class IPGlobalProperties // TypeDefIndex: 2976
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDA4414 Offset: 0xDA4414 VA: 0xDA4414
	private static readonly bool <PlatformNeedsLibCWorkaround>k__BackingField; // 0x0

	// Properties
	private static bool PlatformNeedsLibCWorkaround { get; }
	public abstract string DomainName { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDA4F04 Offset: 0xDA4F04 VA: 0xDA4F04
	// RVA: 0x1DE4BE0 Offset: 0x1DE4BE0 VA: 0x1DE4BE0
	private static bool get_PlatformNeedsLibCWorkaround() { }

	// RVA: 0x1DE4C30 Offset: 0x1DE4C30 VA: 0x1DE4C30
	public static IPGlobalProperties GetIPGlobalProperties() { }

	// RVA: 0x1DE4DEC Offset: 0x1DE4DEC VA: 0x1DE4DEC
	internal static IPGlobalProperties InternalGetIPGlobalProperties() { }

	// RVA: -1 Offset: -1 Slot: 4
	public abstract string get_DomainName();

	// RVA: 0x1DE4BD8 Offset: 0x1DE4BD8 VA: 0x1DE4BD8
	protected void .ctor() { }
}

// Namespace: System.Net.NetworkInformation
[Serializable]
