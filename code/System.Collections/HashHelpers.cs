// namespace: System.Collections
// kind: class
// source: dump.cs lines 99081-99111

internal static class HashHelpers // TypeDefIndex: 1435
{
	// Fields
	public static readonly int[] primes; // 0x0
	private static ConditionalWeakTable<object, SerializationInfo> s_SerializationInfoTable; // 0x8

	// Properties
	internal static ConditionalWeakTable<object, SerializationInfo> SerializationInfoTable { get; }

	// Methods

	// RVA: 0x20CDA68 Offset: 0x20CDA68 VA: 0x20CDA68
	internal static ConditionalWeakTable<object, SerializationInfo> get_SerializationInfoTable() { }

	[ReliabilityContractAttribute] // RVA: 0xD9AF80 Offset: 0xD9AF80 VA: 0xD9AF80
	// RVA: 0x20CDB4C Offset: 0x20CDB4C VA: 0x20CDB4C
	public static bool IsPrime(int candidate) { }

	[ReliabilityContractAttribute] // RVA: 0xD9AF98 Offset: 0xD9AF98 VA: 0xD9AF98
	// RVA: 0x20CDC08 Offset: 0x20CDC08 VA: 0x20CDC08
	public static int GetPrime(int min) { }

	// RVA: 0x20CDDC8 Offset: 0x20CDDC8 VA: 0x20CDDC8
	public static int ExpandPrime(int oldSize) { }

	// RVA: 0x20CDE5C Offset: 0x20CDE5C VA: 0x20CDE5C
	private static void .cctor() { }
}

// Namespace: System.Collections
[ComVisibleAttribute] // RVA: 0xD939F0 Offset: 0xD939F0 VA: 0xD939F0
