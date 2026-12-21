// namespace: System.Net.Sockets
// kind: class
// source: dump.cs lines 223581-223617

public class SocketException : Win32Exception // TypeDefIndex: 2945
{
	// Fields
	private EndPoint m_EndPoint; // 0x90

	// Properties
	public override string Message { get; }
	public SocketError SocketErrorCode { get; }

	// Methods

	// RVA: 0x1A8EED0 Offset: 0x1A8EED0 VA: 0x1A8EED0
	private static int WSAGetLastError_internal() { }

	// RVA: 0x1A8EED4 Offset: 0x1A8EED4 VA: 0x1A8EED4
	public void .ctor() { }

	// RVA: 0x1A8EF4C Offset: 0x1A8EF4C VA: 0x1A8EF4C
	internal void .ctor(int error, string message) { }

	// RVA: 0x1A8EB5C Offset: 0x1A8EB5C VA: 0x1A8EB5C
	public void .ctor(int errorCode) { }

	// RVA: 0x1A8EFCC Offset: 0x1A8EFCC VA: 0x1A8EFCC
	internal void .ctor(SocketError socketError) { }

	// RVA: 0x1A8F044 Offset: 0x1A8F044 VA: 0x1A8F044
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1A8F0D4 Offset: 0x1A8F0D4 VA: 0x1A8F0D4 Slot: 5
	public override string get_Message() { }

	// RVA: 0x1A8EA9C Offset: 0x1A8EA9C VA: 0x1A8EA9C
	public SocketError get_SocketErrorCode() { }
}

// Namespace: System.Net.Sockets
