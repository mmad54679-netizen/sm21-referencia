// namespace: Firebase.RemoteConfig
// kind: struct
// source: dump.cs lines 366362-366415

public struct ConfigValue // TypeDefIndex: 6470
{
	// Fields
	internal static Regex booleanTruePattern; // 0x0
	internal static Regex booleanFalsePattern; // 0x8
	[CompilerGeneratedAttribute] // RVA: 0xE10468 Offset: 0xE10468 VA: 0xE10468
	[DebuggerBrowsableAttribute] // RVA: 0xE10468 Offset: 0xE10468 VA: 0xE10468
	private byte[] <Data>k__BackingField; // 0x0
	[CompilerGeneratedAttribute] // RVA: 0xE104A4 Offset: 0xE104A4 VA: 0xE104A4
	[DebuggerBrowsableAttribute] // RVA: 0xE104A4 Offset: 0xE104A4 VA: 0xE104A4
	private ValueSource <Source>k__BackingField; // 0x8

	// Properties
	public bool BooleanValue { get; }
	public double DoubleValue { get; }
	public long LongValue { get; }
	public string StringValue { get; }
	internal byte[] Data { get; set; }
	internal ValueSource Source { set; }

	// Methods

	// RVA: 0xF6956C Offset: 0xF6956C VA: 0xF6956C
	internal void .ctor(byte[] data, ValueSource source) { }

	// RVA: 0xF69578 Offset: 0xF69578 VA: 0xF69578
	public bool get_BooleanValue() { }

	// RVA: 0xF69580 Offset: 0xF69580 VA: 0xF69580
	public double get_DoubleValue() { }

	// RVA: 0xF69588 Offset: 0xF69588 VA: 0xF69588
	public long get_LongValue() { }

	// RVA: 0xF69590 Offset: 0xF69590 VA: 0xF69590
	public string get_StringValue() { }

	[CompilerGeneratedAttribute] // RVA: 0xE10ABC Offset: 0xE10ABC VA: 0xE10ABC
	// RVA: 0xF69598 Offset: 0xF69598 VA: 0xF69598
	internal byte[] get_Data() { }

	[CompilerGeneratedAttribute] // RVA: 0xE10ACC Offset: 0xE10ACC VA: 0xE10ACC
	// RVA: 0xF695A0 Offset: 0xF695A0 VA: 0xF695A0
	internal void set_Data(byte[] value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE10ADC Offset: 0xE10ADC VA: 0xE10ADC
	// RVA: 0xF695A8 Offset: 0xF695A8 VA: 0xF695A8
	internal void set_Source(ValueSource value) { }

	// RVA: 0x2B8F938 Offset: 0x2B8F938 VA: 0x2B8F938
	private static void .cctor() { }
}

// Namespace: 
