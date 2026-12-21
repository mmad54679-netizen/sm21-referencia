// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87001-87019

internal sealed class DeserializationEventHandler : MulticastDelegate // TypeDefIndex: 1064
{
	// Methods

	// RVA: 0x1EEB824 Offset: 0x1EEB824 VA: 0x1EEB824
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1EEB834 Offset: 0x1EEB834 VA: 0x1EEB834 Slot: 12
	public virtual void Invoke(object sender) { }

	// RVA: 0x1EEBBC8 Offset: 0x1EEBBC8 VA: 0x1EEBBC8 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, AsyncCallback callback, object object) { }

	// RVA: 0x1EEBBEC Offset: 0x1EEBBEC VA: 0x1EEBBEC Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Runtime.Serialization
[Serializable]
