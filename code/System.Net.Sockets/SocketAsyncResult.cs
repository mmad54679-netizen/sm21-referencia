// namespace: System.Net.Sockets
// kind: class
// source: dump.cs lines 224636-224703

internal sealed class SocketAsyncResult : IOAsyncResult // TypeDefIndex: 2967
{
	// Fields
	public Socket socket; // 0x30
	public SocketOperation operation; // 0x38
	private Exception DelayedException; // 0x40
	public EndPoint EndPoint; // 0x48
	public byte[] Buffer; // 0x50
	public int Offset; // 0x58
	public int Size; // 0x5C
	public SocketFlags SockFlags; // 0x60
	public Socket AcceptSocket; // 0x68
	public IPAddress[] Addresses; // 0x70
	public int Port; // 0x78
	public IList<ArraySegment<byte>> Buffers; // 0x80
	public bool ReuseSocket; // 0x88
	public int CurrentAddress; // 0x8C
	public Socket AcceptedSocket; // 0x90
	public int Total; // 0x98
	internal int error; // 0x9C
	public int EndCalled; // 0xA0

	// Properties
	public IntPtr Handle { get; }
	public SocketError ErrorCode { get; }

	// Methods

	// RVA: 0x1A8E978 Offset: 0x1A8E978 VA: 0x1A8E978
	public IntPtr get_Handle() { }

	// RVA: 0x1A8E9D0 Offset: 0x1A8E9D0 VA: 0x1A8E9D0
	public void .ctor(Socket socket, AsyncCallback callback, object state, SocketOperation operation) { }

	// RVA: 0x1A8EA14 Offset: 0x1A8EA14 VA: 0x1A8EA14
	public SocketError get_ErrorCode() { }

	// RVA: 0x1A8EAA4 Offset: 0x1A8EAA4 VA: 0x1A8EAA4
	public void CheckIfThrowDelayedException() { }

	// RVA: 0x1A8EBD4 Offset: 0x1A8EBD4 VA: 0x1A8EBD4 Slot: 8
	internal override void CompleteDisposed() { }

	// RVA: 0x1A8EBD8 Offset: 0x1A8EBD8 VA: 0x1A8EBD8
	public void Complete() { }

	// RVA: 0x1A8EDAC Offset: 0x1A8EDAC VA: 0x1A8EDAC
	public void Complete(bool synch) { }

	// RVA: 0x1A8EDB8 Offset: 0x1A8EDB8 VA: 0x1A8EDB8
	public void Complete(int total) { }

	// RVA: 0x1A8EDC0 Offset: 0x1A8EDC0 VA: 0x1A8EDC0
	public void Complete(Exception e, bool synch) { }

	// RVA: 0x1A8EDD0 Offset: 0x1A8EDD0 VA: 0x1A8EDD0
	public void Complete(Exception e) { }

	// RVA: 0x1A8EDD8 Offset: 0x1A8EDD8 VA: 0x1A8EDD8
	public void Complete(Socket s) { }

	// RVA: 0x1A8EDE0 Offset: 0x1A8EDE0 VA: 0x1A8EDE0
	public void Complete(Socket s, int total) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xDA3C58 Offset: 0xDA3C58 VA: 0xDA3C58
[Serializable]
