// namespace: System.Collections.Specialized
// kind: class
// source: dump.cs lines 225826-225845

public sealed class NotifyCollectionChangedEventHandler : MulticastDelegate // TypeDefIndex: 3011
{
	// Methods

	// RVA: 0x22670C8 Offset: 0x22670C8 VA: 0x22670C8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x22670D8 Offset: 0x22670D8 VA: 0x22670D8 Slot: 12
	public virtual void Invoke(object sender, NotifyCollectionChangedEventArgs e) { }

	// RVA: 0x22674C0 Offset: 0x22674C0 VA: 0x22674C0 Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, NotifyCollectionChangedEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x22674F0 Offset: 0x22674F0 VA: 0x22674F0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Collections.Specialized
[DefaultMemberAttribute] // RVA: 0xDA3D58 Offset: 0xDA3D58 VA: 0xDA3D58
[Serializable]
