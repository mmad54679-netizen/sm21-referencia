// namespace: System.IO
// kind: class
// source: dump.cs lines 67854-67944

public abstract class TextWriter : MarshalByRefObject, IDisposable // TypeDefIndex: 652
{
	// Fields
	public static readonly TextWriter Null; // 0x0
	private static Action<object> _WriteCharDelegate; // 0x8
	private static Action<object> _WriteStringDelegate; // 0x10
	private static Action<object> _WriteCharArrayRangeDelegate; // 0x18
	private static Action<object> _WriteLineCharDelegate; // 0x20
	private static Action<object> _WriteLineStringDelegate; // 0x28
	private static Action<object> _WriteLineCharArrayRangeDelegate; // 0x30
	private static Action<object> _FlushDelegate; // 0x38
	protected char[] CoreNewLine; // 0x18
	private IFormatProvider InternalFormatProvider; // 0x20

	// Properties
	private static string InitialNewLine { get; }
	public virtual IFormatProvider FormatProvider { get; }
	public abstract Encoding Encoding { get; }
	public virtual string NewLine { get; }

	// Methods

	// RVA: 0x1F9FEDC Offset: 0x1F9FEDC VA: 0x1F9FEDC
	private static string get_InitialNewLine() { }

	// RVA: 0x1F9FEE4 Offset: 0x1F9FEE4 VA: 0x1F9FEE4
	protected void .ctor() { }

	// RVA: 0x1F9D808 Offset: 0x1F9D808 VA: 0x1F9D808
	protected void .ctor(IFormatProvider formatProvider) { }

	// RVA: 0x1F9FF70 Offset: 0x1F9FF70 VA: 0x1F9FF70 Slot: 7
	public virtual IFormatProvider get_FormatProvider() { }

	// RVA: 0x1F9FF9C Offset: 0x1F9FF9C VA: 0x1F9FF9C Slot: 8
	public virtual void Close() { }

	// RVA: 0x1F9E2C8 Offset: 0x1F9E2C8 VA: 0x1F9E2C8 Slot: 9
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1FA0018 Offset: 0x1FA0018 VA: 0x1FA0018 Slot: 6
	public void Dispose() { }

	// RVA: 0x1FA0094 Offset: 0x1FA0094 VA: 0x1FA0094 Slot: 10
	public virtual void Flush() { }

	// RVA: -1 Offset: -1 Slot: 11
	public abstract Encoding get_Encoding();

	// RVA: 0x1FA0098 Offset: 0x1FA0098 VA: 0x1FA0098 Slot: 12
	public virtual string get_NewLine() { }

	// RVA: 0x1FA00A8 Offset: 0x1FA00A8 VA: 0x1FA00A8
	public static TextWriter Synchronized(TextWriter writer) { }

	// RVA: 0x1FA01EC Offset: 0x1FA01EC VA: 0x1FA01EC Slot: 13
	public virtual void Write(char value) { }

	// RVA: 0x1FA01F0 Offset: 0x1FA01F0 VA: 0x1FA01F0 Slot: 14
	public virtual void Write(char[] buffer) { }

	// RVA: 0x1FA0210 Offset: 0x1FA0210 VA: 0x1FA0210 Slot: 15
	public virtual void Write(char[] buffer, int index, int count) { }

	// RVA: 0x1FA0420 Offset: 0x1FA0420 VA: 0x1FA0420 Slot: 16
	public virtual void Write(string value) { }

	// RVA: 0x1FA0464 Offset: 0x1FA0464 VA: 0x1FA0464 Slot: 17
	public virtual void WriteLine() { }

	// RVA: 0x1FA0478 Offset: 0x1FA0478 VA: 0x1FA0478 Slot: 18
	public virtual void WriteLine(char value) { }

	// RVA: 0x1FA04B4 Offset: 0x1FA04B4 VA: 0x1FA04B4 Slot: 19
	public virtual void WriteLine(char[] buffer, int index, int count) { }

	// RVA: 0x1FA04F0 Offset: 0x1FA04F0 VA: 0x1FA04F0 Slot: 20
	public virtual void WriteLine(string value) { }

	// RVA: 0x1FA0698 Offset: 0x1FA0698 VA: 0x1FA0698 Slot: 21
	public virtual void WriteLine(string format, object arg0) { }

	// RVA: 0x1FA06F8 Offset: 0x1FA06F8 VA: 0x1FA06F8 Slot: 22
	public virtual void WriteLine(string format, object arg0, object arg1) { }

	// RVA: 0x1FA0760 Offset: 0x1FA0760 VA: 0x1FA0760
	private static void .cctor() { }
}

// Namespace: 
[Serializable]
