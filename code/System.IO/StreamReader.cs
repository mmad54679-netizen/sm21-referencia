// namespace: System.IO
// kind: class
// source: dump.cs lines 67374-67497

public class StreamReader : TextReader // TypeDefIndex: 643
{
	// Fields
	public static readonly StreamReader Null; // 0x0
	private Stream stream; // 0x18
	private Encoding encoding; // 0x20
	private Decoder decoder; // 0x28
	private byte[] byteBuffer; // 0x30
	private char[] charBuffer; // 0x38
	private byte[] _preamble; // 0x40
	private int charPos; // 0x48
	private int charLen; // 0x4C
	private int byteLen; // 0x50
	private int bytePos; // 0x54
	private int _maxCharsPerBuffer; // 0x58
	private bool _detectEncoding; // 0x5C
	private bool _checkPreamble; // 0x5D
	private bool _isBlocked; // 0x5E
	private bool _closable; // 0x5F
	private Task _asyncReadTask; // 0x60

	// Properties
	internal static int DefaultBufferSize { get; }
	public virtual Encoding CurrentEncoding { get; }
	public virtual Stream BaseStream { get; }
	internal bool LeaveOpen { get; }

	// Methods

	// RVA: 0x1F9BBFC Offset: 0x1F9BBFC VA: 0x1F9BBFC
	internal static int get_DefaultBufferSize() { }

	// RVA: 0x1F9BC04 Offset: 0x1F9BC04 VA: 0x1F9BC04
	private void CheckAsyncTaskInProgress() { }

	// RVA: 0x1F9BCB0 Offset: 0x1F9BCB0 VA: 0x1F9BCB0
	internal void .ctor() { }

	// RVA: 0x1F9BD20 Offset: 0x1F9BD20 VA: 0x1F9BD20
	public void .ctor(Stream stream) { }

	// RVA: 0x1F9BD28 Offset: 0x1F9BD28 VA: 0x1F9BD28
	public void .ctor(Stream stream, bool detectEncodingFromByteOrderMarks) { }

	// RVA: 0x1F9BF78 Offset: 0x1F9BF78 VA: 0x1F9BF78
	public void .ctor(Stream stream, Encoding encoding) { }

	// RVA: 0x1F9BDC0 Offset: 0x1F9BDC0 VA: 0x1F9BDC0
	public void .ctor(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen) { }

	// RVA: 0x1F9C12C Offset: 0x1F9C12C VA: 0x1F9C12C
	public void .ctor(string path) { }

	// RVA: 0x1F9C134 Offset: 0x1F9C134 VA: 0x1F9C134
	public void .ctor(string path, bool detectEncodingFromByteOrderMarks) { }

	// RVA: 0x1F9C1D8 Offset: 0x1F9C1D8 VA: 0x1F9C1D8
	public void .ctor(string path, Encoding encoding) { }

	// RVA: 0x1F9C1CC Offset: 0x1F9C1CC VA: 0x1F9C1CC
	public void .ctor(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize) { }

	// RVA: 0x1F9C260 Offset: 0x1F9C260 VA: 0x1F9C260
	internal void .ctor(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool checkHost) { }

	// RVA: 0x1F9C000 Offset: 0x1F9C000 VA: 0x1F9C000
	private void Init(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int bufferSize, bool leaveOpen) { }

	// RVA: 0x1F9C48C Offset: 0x1F9C48C VA: 0x1F9C48C
	internal void Init(Stream stream) { }

	// RVA: 0x1F9C49C Offset: 0x1F9C49C VA: 0x1F9C49C Slot: 7
	public override void Close() { }

	// RVA: 0x1F9C4AC Offset: 0x1F9C4AC VA: 0x1F9C4AC Slot: 8
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1F9C558 Offset: 0x1F9C558 VA: 0x1F9C558 Slot: 14
	public virtual Encoding get_CurrentEncoding() { }

	// RVA: 0x1F9C560 Offset: 0x1F9C560 VA: 0x1F9C560 Slot: 15
	public virtual Stream get_BaseStream() { }

	// RVA: 0x1F9C544 Offset: 0x1F9C544 VA: 0x1F9C544
	internal bool get_LeaveOpen() { }

	// RVA: 0x1F9C568 Offset: 0x1F9C568 VA: 0x1F9C568 Slot: 9
	public override int Peek() { }

	// RVA: 0x1F9C67C Offset: 0x1F9C67C VA: 0x1F9C67C
	internal bool DataAvailable() { }

	// RVA: 0x1F9C68C Offset: 0x1F9C68C VA: 0x1F9C68C Slot: 10
	public override int Read() { }

	// RVA: 0x1F9C71C Offset: 0x1F9C71C VA: 0x1F9C71C Slot: 11
	public override int Read([In] [Out] char[] buffer, int index, int count) { }

	// RVA: 0x1F9CB6C Offset: 0x1F9CB6C VA: 0x1F9CB6C Slot: 12
	public override string ReadToEnd() { }

	// RVA: 0x1F9CC44 Offset: 0x1F9CC44 VA: 0x1F9CC44
	private void CompressBuffer(int n) { }

	// RVA: 0x1F9CC8C Offset: 0x1F9CC8C VA: 0x1F9CC8C
	private void DetectEncoding() { }

	// RVA: 0x1F9CF60 Offset: 0x1F9CF60 VA: 0x1F9CF60
	private bool IsPreamble() { }

	// RVA: 0x1F9D078 Offset: 0x1F9D078 VA: 0x1F9D078 Slot: 16
	internal virtual int ReadBuffer() { }

	// RVA: 0x1F9C954 Offset: 0x1F9C954 VA: 0x1F9C954
	private int ReadBuffer(char[] userBuffer, int userOffset, int desiredChars, out bool readToUserBuffer) { }

	// RVA: 0x1F9D1E8 Offset: 0x1F9D1E8 VA: 0x1F9D1E8 Slot: 13
	public override string ReadLine() { }

	// RVA: 0x1F9D40C Offset: 0x1F9D40C VA: 0x1F9D40C
	private static void .cctor() { }
}

// Namespace: 
