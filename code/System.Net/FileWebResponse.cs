// namespace: System.Net
// kind: class
// source: dump.cs lines 220670-220718

public class FileWebResponse : WebResponse, ISerializable, ICloseEx // TypeDefIndex: 2883
{
	// Fields
	private bool m_closed; // 0x18
	private long m_contentLength; // 0x20
	private FileAccess m_fileAccess; // 0x28
	private WebHeaderCollection m_headers; // 0x30
	private Stream m_stream; // 0x38
	private Uri m_uri; // 0x40

	// Properties
	public override WebHeaderCollection Headers { get; }
	public override Uri ResponseUri { get; }

	// Methods

	// RVA: 0x1A192E0 Offset: 0x1A192E0 VA: 0x1A192E0
	internal void .ctor(FileWebRequest request, Uri uri, FileAccess access, bool asyncHint) { }

	[ObsoleteAttribute] // RVA: 0xDA4BD4 Offset: 0xDA4BD4 VA: 0xDA4BD4
	// RVA: 0x1A19BF4 Offset: 0x1A19BF4 VA: 0x1A19BF4
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A19DA8 Offset: 0x1A19DA8 VA: 0x1A19DA8 Slot: 6
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A19DB4 Offset: 0x1A19DB4 VA: 0x1A19DB4 Slot: 8
	protected override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A19F20 Offset: 0x1A19F20 VA: 0x1A19F20 Slot: 13
	public override WebHeaderCollection get_Headers() { }

	// RVA: 0x1A19FF0 Offset: 0x1A19FF0 VA: 0x1A19FF0 Slot: 12
	public override Uri get_ResponseUri() { }

	// RVA: 0x1A19F44 Offset: 0x1A19F44 VA: 0x1A19F44
	private void CheckDisposed() { }

	// RVA: 0x1A1A014 Offset: 0x1A1A014 VA: 0x1A1A014 Slot: 9
	public override void Close() { }

	// RVA: 0x1A1A0BC Offset: 0x1A1A0BC VA: 0x1A1A0BC Slot: 14
	private void System.Net.ICloseEx.CloseEx(CloseExState closeState) { }

	// RVA: 0x1A1A234 Offset: 0x1A1A234 VA: 0x1A1A234 Slot: 11
	public override Stream GetResponseStream() { }
}

// Namespace: System.Net
