// namespace: System.Xml
// kind: class
// source: dump.cs lines 184037-184054

internal sealed class CachingEventHandler : MulticastDelegate // TypeDefIndex: 1914
{
	// Methods

	// RVA: 0x1EF6764 Offset: 0x1EF6764 VA: 0x1EF6764
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1EF6774 Offset: 0x1EF6774 VA: 0x1EF6774 Slot: 12
	public virtual void Invoke(XsdCachingReader cachingReader) { }

	// RVA: 0x1EF6B08 Offset: 0x1EF6B08 VA: 0x1EF6B08 Slot: 13
	public virtual IAsyncResult BeginInvoke(XsdCachingReader cachingReader, AsyncCallback callback, object object) { }

	// RVA: 0x1EF6B2C Offset: 0x1EF6B2C VA: 0x1EF6B2C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Xml
