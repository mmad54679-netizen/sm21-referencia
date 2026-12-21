// namespace: System.Net
// kind: class
// source: dump.cs lines 220979-220997

public sealed class BindIPEndPoint : MulticastDelegate // TypeDefIndex: 2896
{
	// Methods

	// RVA: 0x1A0BAFC Offset: 0x1A0BAFC VA: 0x1A0BAFC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1A0BB0C Offset: 0x1A0BB0C VA: 0x1A0BB0C Slot: 12
	public virtual IPEndPoint Invoke(ServicePoint servicePoint, IPEndPoint remoteEndPoint, int retryCount) { }

	// RVA: 0x1A0BF24 Offset: 0x1A0BF24 VA: 0x1A0BF24 Slot: 13
	public virtual IAsyncResult BeginInvoke(ServicePoint servicePoint, IPEndPoint remoteEndPoint, int retryCount, AsyncCallback callback, object object) { }

	// RVA: 0x1A0BFC4 Offset: 0x1A0BFC4 VA: 0x1A0BFC4 Slot: 14
	public virtual IPEndPoint EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Net
[FlagsAttribute] // RVA: 0xDA3BA8 Offset: 0xDA3BA8 VA: 0xDA3BA8
