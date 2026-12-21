// namespace: System.IO
// kind: class
// source: dump.cs lines 67540-67648

public class StreamWriter : TextWriter // TypeDefIndex: 645
{
	// Fields
	public static readonly StreamWriter Null; // 0x0
	private Stream stream; // 0x28
	private Encoding encoding; // 0x30
	private Encoder encoder; // 0x38
	private byte[] byteBuffer; // 0x40
	private char[] charBuffer; // 0x48
	private int charPos; // 0x50
	private int charLen; // 0x54
	private bool autoFlush; // 0x58
	private bool haveWrittenPreamble; // 0x59
	private bool closable; // 0x5A
	private Task _asyncWriteTask; // 0x60
	private static Encoding _UTF8NoBOM; // 0x8

	// Properties
	internal static Encoding UTF8NoBOM { get; }
	public virtual bool AutoFlush { set; }
	public virtual Stream BaseStream { get; }
	internal bool LeaveOpen { get; }
	public override Encoding Encoding { get; }

	// Methods

	// RVA: 0x1F9D600 Offset: 0x1F9D600 VA: 0x1F9D600
	private void CheckAsyncTaskInProgress() { }

	[FriendAccessAllowedAttribute] // RVA: 0xD999DC Offset: 0xD999DC VA: 0xD999DC
	// RVA: 0x1F9D6AC Offset: 0x1F9D6AC VA: 0x1F9D6AC
	internal static Encoding get_UTF8NoBOM() { }

	// RVA: 0x1F9D7A0 Offset: 0x1F9D7A0 VA: 0x1F9D7A0
	internal void .ctor() { }

	// RVA: 0x1F9D8A0 Offset: 0x1F9D8A0 VA: 0x1F9D8A0
	public void .ctor(Stream stream) { }

	// RVA: 0x1F9DACC Offset: 0x1F9DACC VA: 0x1F9DACC
	public void .ctor(Stream stream, Encoding encoding) { }

	// RVA: 0x1F9D924 Offset: 0x1F9D924 VA: 0x1F9D924
	public void .ctor(Stream stream, Encoding encoding, int bufferSize, bool leaveOpen) { }

	// RVA: 0x1F9DC0C Offset: 0x1F9DC0C VA: 0x1F9DC0C
	public void .ctor(string path) { }

	// RVA: 0x1F9DCA0 Offset: 0x1F9DCA0 VA: 0x1F9DCA0
	public void .ctor(string path, bool append) { }

	// RVA: 0x1F9DD2C Offset: 0x1F9DD2C VA: 0x1F9DD2C
	public void .ctor(string path, bool append, Encoding encoding) { }

	// RVA: 0x1F9DC94 Offset: 0x1F9DC94 VA: 0x1F9DC94
	public void .ctor(string path, bool append, Encoding encoding, int bufferSize) { }

	// RVA: 0x1F9DD3C Offset: 0x1F9DD3C VA: 0x1F9DD3C
	internal void .ctor(string path, bool append, Encoding encoding, int bufferSize, bool checkHost) { }

	// RVA: 0x1F9DAD8 Offset: 0x1F9DAD8 VA: 0x1F9DAD8
	private void Init(Stream streamArg, Encoding encodingArg, int bufferSize, bool shouldLeaveOpen) { }

	// RVA: 0x1F9DF24 Offset: 0x1F9DF24 VA: 0x1F9DF24
	private static Stream CreateFile(string path, bool append, bool checkHost) { }

	// RVA: 0x1F9E010 Offset: 0x1F9E010 VA: 0x1F9E010 Slot: 8
	public override void Close() { }

	// RVA: 0x1F9E08C Offset: 0x1F9E08C VA: 0x1F9E08C Slot: 9
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1F9E2CC Offset: 0x1F9E2CC VA: 0x1F9E2CC Slot: 10
	public override void Flush() { }

	// RVA: 0x1F9E170 Offset: 0x1F9E170 VA: 0x1F9E170
	private void Flush(bool flushStream, bool flushEncoder) { }

	// RVA: 0x1F9E37C Offset: 0x1F9E37C VA: 0x1F9E37C Slot: 23
	public virtual void set_AutoFlush(bool value) { }

	// RVA: 0x1F9E3D0 Offset: 0x1F9E3D0 VA: 0x1F9E3D0 Slot: 24
	public virtual Stream get_BaseStream() { }

	// RVA: 0x1F9E160 Offset: 0x1F9E160 VA: 0x1F9E160
	internal bool get_LeaveOpen() { }

	// RVA: 0x1F9E3D8 Offset: 0x1F9E3D8 VA: 0x1F9E3D8 Slot: 11
	public override Encoding get_Encoding() { }

	// RVA: 0x1F9E3E0 Offset: 0x1F9E3E0 VA: 0x1F9E3E0 Slot: 13
	public override void Write(char value) { }

	// RVA: 0x1F9E47C Offset: 0x1F9E47C VA: 0x1F9E47C Slot: 14
	public override void Write(char[] buffer) { }

	// RVA: 0x1F9E554 Offset: 0x1F9E554 VA: 0x1F9E554 Slot: 15
	public override void Write(char[] buffer, int index, int count) { }

	// RVA: 0x1F9E78C Offset: 0x1F9E78C VA: 0x1F9E78C Slot: 16
	public override void Write(string value) { }

	// RVA: 0x1F9E860 Offset: 0x1F9E860 VA: 0x1F9E860
	private static void .cctor() { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FEC8 Offset: 0xD8FEC8 VA: 0xD8FEC8
[Serializable]
