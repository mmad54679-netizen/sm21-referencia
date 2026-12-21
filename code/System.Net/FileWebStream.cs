// namespace: System.Net
// kind: class
// source: dump.cs lines 220627-220669

internal sealed class FileWebStream : FileStream, ICloseEx // TypeDefIndex: 2882
{
	// Fields
	private FileWebRequest m_request; // 0x70

	// Methods

	// RVA: 0x1A18F84 Offset: 0x1A18F84 VA: 0x1A18F84
	public void .ctor(FileWebRequest request, string path, FileMode mode, FileAccess access, FileShare sharing) { }

	// RVA: 0x1A19B30 Offset: 0x1A19B30 VA: 0x1A19B30
	public void .ctor(FileWebRequest request, string path, FileMode mode, FileAccess access, FileShare sharing, int length, bool async) { }

	// RVA: 0x1A1A280 Offset: 0x1A1A280 VA: 0x1A1A280 Slot: 17
	protected override void Dispose(bool disposing) { }

	// RVA: 0x1A1A300 Offset: 0x1A1A300 VA: 0x1A1A300 Slot: 33
	private void System.Net.ICloseEx.CloseEx(CloseExState closeState) { }

	// RVA: 0x1A1A340 Offset: 0x1A1A340 VA: 0x1A1A340 Slot: 28
	public override int Read(byte[] buffer, int offset, int size) { }

	// RVA: 0x1A1A4F0 Offset: 0x1A1A4F0 VA: 0x1A1A4F0 Slot: 30
	public override void Write(byte[] buffer, int offset, int size) { }

	// RVA: 0x1A1A5F4 Offset: 0x1A1A5F4 VA: 0x1A1A5F4 Slot: 20
	public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	// RVA: 0x1A1A710 Offset: 0x1A1A710 VA: 0x1A1A710 Slot: 21
	public override int EndRead(IAsyncResult ar) { }

	// RVA: 0x1A1A7F4 Offset: 0x1A1A7F4 VA: 0x1A1A7F4 Slot: 23
	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	// RVA: 0x1A1A910 Offset: 0x1A1A910 VA: 0x1A1A910 Slot: 24
	public override void EndWrite(IAsyncResult ar) { }

	// RVA: 0x1A1A444 Offset: 0x1A1A444 VA: 0x1A1A444
	private void CheckError() { }
}

// Namespace: System.Net
[Serializable]
