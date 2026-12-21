// namespace: System.Net.Http.Headers
// kind: class
// source: dump.cs lines 336558-336632

public class ViaHeaderValue : ICloneable // TypeDefIndex: 5598
{
	// Fields
	[CompilerGeneratedAttribute] // RVA: 0xDFAC60 Offset: 0xDFAC60 VA: 0xDFAC60
	private string <Comment>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xDFAC70 Offset: 0xDFAC70 VA: 0xDFAC70
	private string <ProtocolName>k__BackingField; // 0x18
	[CompilerGeneratedAttribute] // RVA: 0xDFAC80 Offset: 0xDFAC80 VA: 0xDFAC80
	private string <ProtocolVersion>k__BackingField; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDFAC90 Offset: 0xDFAC90 VA: 0xDFAC90
	private string <ReceivedBy>k__BackingField; // 0x28

	// Properties
	public string Comment { get; set; }
	public string ProtocolName { get; set; }
	public string ProtocolVersion { get; set; }
	public string ReceivedBy { get; set; }

	// Methods

	// RVA: 0x1C1976C Offset: 0x1C1976C VA: 0x1C1976C
	private void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB49C Offset: 0xDFB49C VA: 0xDFB49C
	// RVA: 0x1C19774 Offset: 0x1C19774 VA: 0x1C19774
	public string get_Comment() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB4AC Offset: 0xDFB4AC VA: 0xDFB4AC
	// RVA: 0x1C1977C Offset: 0x1C1977C VA: 0x1C1977C
	private void set_Comment(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB4BC Offset: 0xDFB4BC VA: 0xDFB4BC
	// RVA: 0x1C19784 Offset: 0x1C19784 VA: 0x1C19784
	public string get_ProtocolName() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB4CC Offset: 0xDFB4CC VA: 0xDFB4CC
	// RVA: 0x1C1978C Offset: 0x1C1978C VA: 0x1C1978C
	private void set_ProtocolName(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB4DC Offset: 0xDFB4DC VA: 0xDFB4DC
	// RVA: 0x1C19794 Offset: 0x1C19794 VA: 0x1C19794
	public string get_ProtocolVersion() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB4EC Offset: 0xDFB4EC VA: 0xDFB4EC
	// RVA: 0x1C1979C Offset: 0x1C1979C VA: 0x1C1979C
	private void set_ProtocolVersion(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB4FC Offset: 0xDFB4FC VA: 0xDFB4FC
	// RVA: 0x1C197A4 Offset: 0x1C197A4 VA: 0x1C197A4
	public string get_ReceivedBy() { }

	[CompilerGeneratedAttribute] // RVA: 0xDFB50C Offset: 0xDFB50C VA: 0xDFB50C
	// RVA: 0x1C197AC Offset: 0x1C197AC VA: 0x1C197AC
	private void set_ReceivedBy(string value) { }

	// RVA: 0x1C197B4 Offset: 0x1C197B4 VA: 0x1C197B4 Slot: 4
	private object System.ICloneable.Clone() { }

	// RVA: 0x1C197BC Offset: 0x1C197BC VA: 0x1C197BC Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C198B8 Offset: 0x1C198B8 VA: 0x1C198B8 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C19988 Offset: 0x1C19988 VA: 0x1C19988
	internal static bool TryParse(string input, int minimalCount, out List<ViaHeaderValue> result) { }

	// RVA: 0x1C19A28 Offset: 0x1C19A28 VA: 0x1C19A28
	private static bool TryParseElement(Lexer lexer, out ViaHeaderValue parsedValue, out Token t) { }

	// RVA: 0x1C19CA8 Offset: 0x1C19CA8 VA: 0x1C19CA8 Slot: 3
	public override string ToString() { }
}

// Namespace: System.Net.Http.Headers
