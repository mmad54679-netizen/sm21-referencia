// namespace: (global)
// kind: class
// source: dump.cs lines 178302-178319

private sealed class SecureStringHasher.HashCodeOfStringDelegate : MulticastDelegate // TypeDefIndex: 1839
{
	// Methods

	// RVA: 0x1B13654 Offset: 0x1B13654 VA: 0x1B13654
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1B131A0 Offset: 0x1B131A0 VA: 0x1B131A0 Slot: 12
	public virtual int Invoke(string s, int sLen, long additionalEntropy) { }

	// RVA: 0x1B13664 Offset: 0x1B13664 VA: 0x1B13664 Slot: 13
	public virtual IAsyncResult BeginInvoke(string s, int sLen, long additionalEntropy, AsyncCallback callback, object object) { }

	// RVA: 0x1B1371C Offset: 0x1B1371C VA: 0x1B1371C Slot: 14
	public virtual int EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Xml
