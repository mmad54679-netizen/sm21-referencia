// namespace: System.Threading
// kind: class
// source: dump.cs lines 77722-77812

public static class Interlocked // TypeDefIndex: 839
{
	// Methods

	[ReliabilityContractAttribute] // RVA: 0xD9A2C4 Offset: 0xD9A2C4 VA: 0xD9A2C4
	// RVA: 0x213CB9C Offset: 0x213CB9C VA: 0x213CB9C
	public static int CompareExchange(ref int location1, int value, int comparand) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A2DC Offset: 0xD9A2DC VA: 0xD9A2DC
	// RVA: 0x213F3B4 Offset: 0x213F3B4 VA: 0x213F3B4
	internal static int CompareExchange(ref int location1, int value, int comparand, ref bool succeeded) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A2F4 Offset: 0xD9A2F4 VA: 0xD9A2F4
	// RVA: 0x213F3B8 Offset: 0x213F3B8 VA: 0x213F3B8
	public static object CompareExchange(ref object location1, object value, object comparand) { }

	// RVA: 0x213F3BC Offset: 0x213F3BC VA: 0x213F3BC
	public static float CompareExchange(ref float location1, float value, float comparand) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A30C Offset: 0xD9A30C VA: 0xD9A30C
	// RVA: 0x213F3C0 Offset: 0x213F3C0 VA: 0x213F3C0
	public static int Decrement(ref int location) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A324 Offset: 0xD9A324 VA: 0xD9A324
	// RVA: 0x213F3C4 Offset: 0x213F3C4 VA: 0x213F3C4
	public static int Increment(ref int location) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A33C Offset: 0xD9A33C VA: 0xD9A33C
	// RVA: 0x213F3C8 Offset: 0x213F3C8 VA: 0x213F3C8
	public static long Increment(ref long location) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A354 Offset: 0xD9A354 VA: 0xD9A354
	// RVA: 0x213AE3C Offset: 0x213AE3C VA: 0x213AE3C
	public static int Exchange(ref int location1, int value) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A36C Offset: 0xD9A36C VA: 0xD9A36C
	// RVA: 0x213F3CC Offset: 0x213F3CC VA: 0x213F3CC
	public static object Exchange(ref object location1, object value) { }

	// RVA: 0x213F3D0 Offset: 0x213F3D0 VA: 0x213F3D0
	public static float Exchange(ref float location1, float value) { }

	// RVA: 0x213F3D4 Offset: 0x213F3D4 VA: 0x213F3D4
	public static long CompareExchange(ref long location1, long value, long comparand) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A384 Offset: 0xD9A384 VA: 0xD9A384
	// RVA: 0x213F3D8 Offset: 0x213F3D8 VA: 0x213F3D8
	public static IntPtr CompareExchange(ref IntPtr location1, IntPtr value, IntPtr comparand) { }

	// RVA: 0x213F3DC Offset: 0x213F3DC VA: 0x213F3DC
	public static double CompareExchange(ref double location1, double value, double comparand) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A39C Offset: 0xD9A39C VA: 0xD9A39C
	[ComVisibleAttribute] // RVA: 0xD9A39C Offset: 0xD9A39C VA: 0xD9A39C
	// RVA: -1 Offset: -1
	public static T CompareExchange<T>(ref T location1, T value, T comparand) { }
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-Interlocked.CompareExchange<object>
	*/

	// RVA: 0x213F3E0 Offset: 0x213F3E0 VA: 0x213F3E0
	public static long Exchange(ref long location1, long value) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A3E0 Offset: 0xD9A3E0 VA: 0xD9A3E0
	// RVA: 0x213F3E4 Offset: 0x213F3E4 VA: 0x213F3E4
	public static IntPtr Exchange(ref IntPtr location1, IntPtr value) { }

	// RVA: 0x213F3E8 Offset: 0x213F3E8 VA: 0x213F3E8
	public static double Exchange(ref double location1, double value) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A3F8 Offset: 0xD9A3F8 VA: 0xD9A3F8
	[ComVisibleAttribute] // RVA: 0xD9A3F8 Offset: 0xD9A3F8 VA: 0xD9A3F8
	// RVA: -1 Offset: -1
	public static T Exchange<T>(ref T location1, T value) { }
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-Interlocked.Exchange<object>
	*/

	// RVA: 0x213F3EC Offset: 0x213F3EC VA: 0x213F3EC
	public static long Read(ref long location) { }

	[ReliabilityContractAttribute] // RVA: 0xD9A43C Offset: 0xD9A43C VA: 0xD9A43C
	// RVA: 0x213F3F0 Offset: 0x213F3F0 VA: 0x213F3F0
	public static int Add(ref int location1, int value) { }
}

// Namespace: System.Threading
