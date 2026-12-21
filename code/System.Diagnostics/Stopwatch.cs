// namespace: System.Diagnostics
// kind: class
// source: dump.cs lines 213402-213447

public class Stopwatch // TypeDefIndex: 2627
{
	// Fields
	public static readonly long Frequency; // 0x0
	public static readonly bool IsHighResolution; // 0x8
	private long elapsed; // 0x10
	private long started; // 0x18
	private bool is_running; // 0x20

	// Properties
	public TimeSpan Elapsed { get; }
	public long ElapsedMilliseconds { get; }
	public long ElapsedTicks { get; }

	// Methods

	// RVA: 0x239F67C Offset: 0x239F67C VA: 0x239F67C
	public static long GetTimestamp() { }

	// RVA: 0x239F680 Offset: 0x239F680 VA: 0x239F680
	public void .ctor() { }

	// RVA: 0x239F688 Offset: 0x239F688 VA: 0x239F688
	public TimeSpan get_Elapsed() { }

	// RVA: 0x239F824 Offset: 0x239F824 VA: 0x239F824
	public long get_ElapsedMilliseconds() { }

	// RVA: 0x239F7A4 Offset: 0x239F7A4 VA: 0x239F7A4
	public long get_ElapsedTicks() { }

	// RVA: 0x239F930 Offset: 0x239F930 VA: 0x239F930
	public void Reset() { }

	// RVA: 0x239F93C Offset: 0x239F93C VA: 0x239F93C
	public void Start() { }

	// RVA: 0x239F9B4 Offset: 0x239F9B4 VA: 0x239F9B4
	public void Stop() { }

	// RVA: 0x239FA3C Offset: 0x239FA3C VA: 0x239FA3C
	private static void .cctor() { }
}

// Namespace: System.Diagnostics.CodeAnalysis
[AttributeUsageAttribute] // RVA: 0xDA2FFC Offset: 0xDA2FFC VA: 0xDA2FFC
