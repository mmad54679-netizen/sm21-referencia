// namespace: System.Threading
// kind: class
// source: dump.cs lines 78125-78161

public static class Volatile // TypeDefIndex: 851
{
	// Methods

	[ReliabilityContractAttribute] // RVA: 0xD9A484 Offset: 0xD9A484 VA: 0xD9A484
	// RVA: 0x19BC60C Offset: 0x19BC60C VA: 0x19BC60C
	public static bool Read(ref bool location) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A49C Offset: 0xD9A49C VA: 0xD9A49C
	// RVA: -1 Offset: -1
	public static T Read<T>(ref T location) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x172339C Offset: 0x172339C VA: 0x172339C
	|-Volatile.Read<object>
	*/

	[ReliabilityContractAttribute] // RVA: 0xD9A4B4 Offset: 0xD9A4B4 VA: 0xD9A4B4
	// RVA: 0x19BC630 Offset: 0x19BC630 VA: 0x19BC630
	public static void Write(ref bool location, bool value) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A4CC Offset: 0xD9A4CC VA: 0xD9A4CC
	// RVA: 0x19BC658 Offset: 0x19BC658 VA: 0x19BC658
	public static void Write(ref int location, int value) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A4E4 Offset: 0xD9A4E4 VA: 0xD9A4E4
	// RVA: -1 Offset: -1
	public static void Write<T>(ref T location, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1C5DB48 Offset: 0x1C5DB48 VA: 0x1C5DB48
	|-Volatile.Write<object>
	*/
}

// Namespace: System.Threading.Tasks
[FriendAccessAllowedAttribute] // RVA: 0xD90920 Offset: 0xD90920 VA: 0xD90920
