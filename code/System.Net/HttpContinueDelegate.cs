// namespace: System.Net
// kind: class
// source: dump.cs lines 218766-218783

public sealed class HttpContinueDelegate : MulticastDelegate // TypeDefIndex: 2827
{
	// Methods

	// RVA: 0x1A23C9C Offset: 0x1A23C9C VA: 0x1A23C9C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1A23CAC Offset: 0x1A23CAC VA: 0x1A23CAC Slot: 12
	public virtual void Invoke(int StatusCode, WebHeaderCollection httpHeaders) { }

	// RVA: 0x1A23F28 Offset: 0x1A23F28 VA: 0x1A23F28 Slot: 13
	public virtual IAsyncResult BeginInvoke(int StatusCode, WebHeaderCollection httpHeaders, AsyncCallback callback, object object) { }

	// RVA: 0x1A23FC0 Offset: 0x1A23FC0 VA: 0x1A23FC0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Net
