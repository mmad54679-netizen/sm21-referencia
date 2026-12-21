// namespace: System.Net.Sockets
// kind: class
// source: dump.cs lines 224583-224635

public class SocketAsyncEventArgs : EventArgs, IDisposable // TypeDefIndex: 2966
{
	// Fields
	private bool disposed; // 0x10
	internal int in_progress; // 0x14
	internal EndPoint remote_ep; // 0x18
	internal Socket current_socket; // 0x20
	[CompilerGeneratedAttribute] // RVA: 0xDA43D4 Offset: 0xDA43D4 VA: 0xDA43D4
	private Socket <AcceptSocket>k__BackingField; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xDA43E4 Offset: 0xDA43E4 VA: 0xDA43E4
	private int <BytesTransferred>k__BackingField; // 0x30
	[CompilerGeneratedAttribute] // RVA: 0xDA43F4 Offset: 0xDA43F4 VA: 0xDA43F4
	private SocketError <SocketError>k__BackingField; // 0x34
	[CompilerGeneratedAttribute] // RVA: 0xDA4404 Offset: 0xDA4404 VA: 0xDA4404
	private EventHandler<SocketAsyncEventArgs> Completed; // 0x38

	// Properties
	public Socket AcceptSocket { get; set; }
	internal int BytesTransferred { set; }
	public SocketError SocketError { set; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xDA4EC4 Offset: 0xDA4EC4 VA: 0xDA4EC4
	// RVA: 0x1A8E854 Offset: 0x1A8E854 VA: 0x1A8E854
	public Socket get_AcceptSocket() { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4ED4 Offset: 0xDA4ED4 VA: 0xDA4ED4
	// RVA: 0x1A8E85C Offset: 0x1A8E85C VA: 0x1A8E85C
	public void set_AcceptSocket(Socket value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4EE4 Offset: 0xDA4EE4 VA: 0xDA4EE4
	// RVA: 0x1A8E864 Offset: 0x1A8E864 VA: 0x1A8E864
	internal void set_BytesTransferred(int value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDA4EF4 Offset: 0xDA4EF4 VA: 0xDA4EF4
	// RVA: 0x1A8E86C Offset: 0x1A8E86C VA: 0x1A8E86C
	public void set_SocketError(SocketError value) { }

	// RVA: 0x1A8E874 Offset: 0x1A8E874 VA: 0x1A8E874
	private void Dispose(bool disposing) { }

	// RVA: 0x1A8E888 Offset: 0x1A8E888 VA: 0x1A8E888 Slot: 4
	public void Dispose() { }

	// RVA: 0x1A8E8FC Offset: 0x1A8E8FC VA: 0x1A8E8FC
	internal void Complete() { }

	// RVA: 0x1A8E90C Offset: 0x1A8E90C VA: 0x1A8E90C Slot: 5
	protected virtual void OnCompleted(SocketAsyncEventArgs e) { }
}

// Namespace: System.Net.Sockets
