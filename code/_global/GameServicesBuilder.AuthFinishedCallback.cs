// namespace: (global)
// kind: class
// source: dump.cs lines 562034-562051

internal sealed class GameServicesBuilder.AuthFinishedCallback : MulticastDelegate // TypeDefIndex: 11218
{
	// Methods

	// RVA: 0x1DD64B4 Offset: 0x1DD64B4 VA: 0x1DD64B4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1DD5A70 Offset: 0x1DD5A70 VA: 0x1DD5A70 Slot: 12
	public virtual void Invoke(Types.AuthOperation operation, CommonErrorStatus.AuthStatus status) { }

	// RVA: 0x1DD64C4 Offset: 0x1DD64C4 VA: 0x1DD64C4 Slot: 13
	public virtual IAsyncResult BeginInvoke(Types.AuthOperation operation, CommonErrorStatus.AuthStatus status, AsyncCallback callback, object object) { }

	// RVA: 0x1DD656C Offset: 0x1DD656C VA: 0x1DD656C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: 
