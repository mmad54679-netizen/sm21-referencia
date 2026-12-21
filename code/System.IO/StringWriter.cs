// namespace: System.IO
// kind: class
// source: dump.cs lines 67686-67734

public class StringWriter : TextWriter // TypeDefIndex: 647
{
	// Fields
	private static UnicodeEncoding m_encoding; // 0x0
	private StringBuilder _sb; // 0x28
	private bool _isOpen; // 0x30

	// Properties
	public override Encoding Encoding { get; }

	// Methods

	// RVA: 0x1F9EE4C Offset: 0x1F9EE4C VA: 0x1F9EE4C
	public void .ctor() { }

	// RVA: 0x1F9EFC4 Offset: 0x1F9EFC4 VA: 0x1F9EFC4
	public void .ctor(IFormatProvider formatProvider) { }

	// RVA: 0x1F9F038 Offset: 0x1F9F038 VA: 0x1F9F038
	public void .ctor(StringBuilder sb) { }

	// RVA: 0x1F9EEDC Offset: 0x1F9EEDC VA: 0x1F9EEDC
	public void .ctor(StringBuilder sb, IFormatProvider formatProvider) { }

	// RVA: 0x1F9F0B8 Offset: 0x1F9F0B8 VA: 0x1F9F0B8 Slot: 8
	public override void Close() { }

	// RVA: 0x1F9F0C8 Offset: 0x1F9F0C8 VA: 0x1F9F0C8 Slot: 9
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1F9F0D0 Offset: 0x1F9F0D0 VA: 0x1F9F0D0 Slot: 11
	public override Encoding get_Encoding() { }

	// RVA: 0x1F9F170 Offset: 0x1F9F170 VA: 0x1F9F170 Slot: 13
	public override void Write(char value) { }

	// RVA: 0x1F9F19C Offset: 0x1F9F19C VA: 0x1F9F19C Slot: 15
	public override void Write(char[] buffer, int index, int count) { }

	// RVA: 0x1F9F35C Offset: 0x1F9F35C VA: 0x1F9F35C Slot: 16
	public override void Write(string value) { }

	// RVA: 0x1F9F394 Offset: 0x1F9F394 VA: 0x1F9F394 Slot: 3
	public override string ToString() { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FEF0 Offset: 0xD8FEF0 VA: 0xD8FEF0
[Serializable]
