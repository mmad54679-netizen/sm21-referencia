// namespace: UnityEngineInternal.Input
// kind: class
// source: dump.cs lines 295354-295371

internal sealed class NativeUpdateCallback : MulticastDelegate // TypeDefIndex: 4664
{
	// Methods

	// RVA: 0x2BD116C Offset: 0x2BD116C VA: 0x2BD116C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x2BD0D9C Offset: 0x2BD0D9C VA: 0x2BD0D9C Slot: 12
	public virtual void Invoke(NativeInputUpdateType updateType, NativeInputEventBuffer* buffer) { }

	// RVA: 0x2BD117C Offset: 0x2BD117C VA: 0x2BD117C Slot: 13
	public virtual IAsyncResult BeginInvoke(NativeInputUpdateType updateType, NativeInputEventBuffer* buffer, AsyncCallback callback, object object) { }

	// RVA: 0x2BD1214 Offset: 0x2BD1214 VA: 0x2BD1214 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: UnityEngineInternal.Input
