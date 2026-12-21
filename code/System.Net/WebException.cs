// namespace: System.Net
// kind: class
// source: dump.cs lines 218943-218995

public class WebException : InvalidOperationException, ISerializable // TypeDefIndex: 2833
{
	// Fields
	private WebExceptionStatus m_Status; // 0x88
	private WebResponse m_Response; // 0x90
	private WebExceptionInternalStatus m_InternalStatus; // 0x98

	// Properties
	public WebExceptionStatus Status { get; }

	// Methods

	// RVA: 0x1A9BDB4 Offset: 0x1A9BDB4 VA: 0x1A9BDB4
	public void .ctor() { }

	// RVA: 0x1A9BDC4 Offset: 0x1A9BDC4 VA: 0x1A9BDC4
	public void .ctor(string message) { }

	// RVA: 0x1A9BDD8 Offset: 0x1A9BDD8 VA: 0x1A9BDD8
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x1A963B8 Offset: 0x1A963B8 VA: 0x1A963B8
	public void .ctor(string message, WebExceptionStatus status) { }

	// RVA: 0x1A9B5C4 Offset: 0x1A9B5C4 VA: 0x1A9B5C4
	internal void .ctor(string message, WebExceptionStatus status, WebExceptionInternalStatus internalStatus, Exception innerException) { }

	// RVA: 0x1A951E0 Offset: 0x1A951E0 VA: 0x1A951E0
	public void .ctor(string message, Exception innerException, WebExceptionStatus status, WebResponse response) { }

	// RVA: 0x1A9BE00 Offset: 0x1A9BE00 VA: 0x1A9BE00
	internal void .ctor(string message, string data, Exception innerException, WebExceptionStatus status, WebResponse response) { }

	// RVA: 0x1A9BDE8 Offset: 0x1A9BDE8 VA: 0x1A9BDE8
	internal void .ctor(string message, Exception innerException, WebExceptionStatus status, WebResponse response, WebExceptionInternalStatus internalStatus) { }

	// RVA: 0x1A9BED8 Offset: 0x1A9BED8 VA: 0x1A9BED8
	internal void .ctor(string message, string data, Exception innerException, WebExceptionStatus status, WebResponse response, WebExceptionInternalStatus internalStatus) { }

	// RVA: 0x1A9BFB8 Offset: 0x1A9BFB8 VA: 0x1A9BFB8
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A9BFC8 Offset: 0x1A9BFC8 VA: 0x1A9BFC8 Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A9BFD4 Offset: 0x1A9BFD4 VA: 0x1A9BFD4 Slot: 11
	public override void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A9BFDC Offset: 0x1A9BFDC VA: 0x1A9BFDC
	public WebExceptionStatus get_Status() { }
}

// Namespace: System.Net
