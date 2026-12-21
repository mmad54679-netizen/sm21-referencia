// namespace: (global)
// kind: class
// source: dump.cs lines 67973-68039

internal sealed class TextWriter.SyncTextWriter : TextWriter, IDisposable // TypeDefIndex: 654
{
	// Fields
	private TextWriter _out; // 0x28

	// Properties
	public override Encoding Encoding { get; }
	public override IFormatProvider FormatProvider { get; }
	public override string NewLine { get; }

	// Methods

	// RVA: 0x1FA0158 Offset: 0x1FA0158 VA: 0x1FA0158
	internal void .ctor(TextWriter t) { }

	// RVA: 0x1FA0F2C Offset: 0x1FA0F2C VA: 0x1FA0F2C Slot: 11
	public override Encoding get_Encoding() { }

	// RVA: 0x1FA0F4C Offset: 0x1FA0F4C VA: 0x1FA0F4C Slot: 7
	public override IFormatProvider get_FormatProvider() { }

	// RVA: 0x1FA0F6C Offset: 0x1FA0F6C VA: 0x1FA0F6C Slot: 12
	public override string get_NewLine() { }

	// RVA: 0x1FA0F8C Offset: 0x1FA0F8C VA: 0x1FA0F8C Slot: 8
	public override void Close() { }

	// RVA: 0x1FA0FAC Offset: 0x1FA0FAC VA: 0x1FA0FAC Slot: 9
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1FA107C Offset: 0x1FA107C VA: 0x1FA107C Slot: 10
	public override void Flush() { }

	// RVA: 0x1FA109C Offset: 0x1FA109C VA: 0x1FA109C Slot: 13
	public override void Write(char value) { }

	// RVA: 0x1FA10C0 Offset: 0x1FA10C0 VA: 0x1FA10C0 Slot: 14
	public override void Write(char[] buffer) { }

	// RVA: 0x1FA10E4 Offset: 0x1FA10E4 VA: 0x1FA10E4 Slot: 15
	public override void Write(char[] buffer, int index, int count) { }

	// RVA: 0x1FA1108 Offset: 0x1FA1108 VA: 0x1FA1108 Slot: 16
	public override void Write(string value) { }

	// RVA: 0x1FA112C Offset: 0x1FA112C VA: 0x1FA112C Slot: 17
	public override void WriteLine() { }

	// RVA: 0x1FA1150 Offset: 0x1FA1150 VA: 0x1FA1150 Slot: 18
	public override void WriteLine(char value) { }

	// RVA: 0x1FA1174 Offset: 0x1FA1174 VA: 0x1FA1174 Slot: 19
	public override void WriteLine(char[] buffer, int index, int count) { }

	// RVA: 0x1FA1198 Offset: 0x1FA1198 VA: 0x1FA1198 Slot: 20
	public override void WriteLine(string value) { }

	// RVA: 0x1FA11BC Offset: 0x1FA11BC VA: 0x1FA11BC Slot: 21
	public override void WriteLine(string format, object arg0) { }

	// RVA: 0x1FA11E0 Offset: 0x1FA11E0 VA: 0x1FA11E0 Slot: 22
	public override void WriteLine(string format, object arg0, object arg1) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xD8FF28 Offset: 0xD8FF28 VA: 0xD8FF28
[Serializable]
