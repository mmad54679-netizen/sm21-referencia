// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 334702-334767

public class ContentRangeHeaderValue : ICloneable // TypeDefIndex: 5552
{
	// Fields
	private string unit; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFAB10 Offset: 0xDFAB10 VA: 0xDFAB10
	private Nullable<long> <From>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDFAB20 Offset: 0xDFAB20 VA: 0xDFAB20
	private Nullable<long> <Length>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDFAB30 Offset: 0xDFAB30 VA: 0xDFAB30
	private Nullable<long> <To>k__BackingField; // 0x38

	// Properties
	public Nullable<long> From { get; set; }
	public Nullable<long> Length { get; set; }
	public Nullable<long> To { get; set; }
	public string Unit { get; }

	// Methods

	// RVA: 0x1C0E7D8 Offset: 0x1C0E7D8 VA: 0x1C0E7D8
	private void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB148 Offset: 0xDFB148 VA: 0xDFB148
	// RVA: 0x1C0E830 Offset: 0x1C0E830 VA: 0x1C0E830
	public Nullable<long> get_From() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB158 Offset: 0xDFB158 VA: 0xDFB158
	// RVA: 0x1C0E83C Offset: 0x1C0E83C VA: 0x1C0E83C
	private void set_From(Nullable<long> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB168 Offset: 0xDFB168 VA: 0xDFB168
	// RVA: 0x1C0E844 Offset: 0x1C0E844 VA: 0x1C0E844
	public Nullable<long> get_Length() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB178 Offset: 0xDFB178 VA: 0xDFB178
	// RVA: 0x1C0E850 Offset: 0x1C0E850 VA: 0x1C0E850
	private void set_Length(Nullable<long> value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB188 Offset: 0xDFB188 VA: 0xDFB188
	// RVA: 0x1C0E858 Offset: 0x1C0E858 VA: 0x1C0E858
	public Nullable<long> get_To() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB198 Offset: 0xDFB198 VA: 0xDFB198
	// RVA: 0x1C0E864 Offset: 0x1C0E864 VA: 0x1C0E864
	private void set_To(Nullable<long> value) { }

	// RVA: 0x1C0E86C Offset: 0x1C0E86C VA: 0x1C0E86C
	public string get_Unit() { }

	// RVA: 0x1C0E874 Offset: 0x1C0E874 VA: 0x1C0E874 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C0E87C Offset: 0x1C0E87C VA: 0x1C0E87C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C0E9C0 Offset: 0x1C0E9C0 VA: 0x1C0E9C0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C0EABC Offset: 0x1C0EABC VA: 0x1C0EABC
	public static bool TryParse(string input, out ContentRangeHeaderValue parsedValue) { }

	// RVA: 0x1C0EFE0 Offset: 0x1C0EFE0 VA: 0x1C0EFE0 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net.Http.Headers
