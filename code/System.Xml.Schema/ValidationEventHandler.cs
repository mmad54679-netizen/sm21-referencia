// namespace: System.Xml.Schema
// kind: class
// source: dump.cs lines 199940-199957

public sealed class ValidationEventHandler : MulticastDelegate // TypeDefIndex: 2277
{
	// Methods

	// RVA: 0x191491C Offset: 0x191491C VA: 0x191491C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x190CC7C Offset: 0x190CC7C VA: 0x190CC7C Slot: 12
	public virtual void Invoke(object sender, ValidationEventArgs e) { }

	// RVA: 0x191492C Offset: 0x191492C VA: 0x191492C Slot: 13
	public virtual IAsyncResult BeginInvoke(object sender, ValidationEventArgs e, AsyncCallback callback, object object) { }

	// RVA: 0x191495C Offset: 0x191495C VA: 0x191495C Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Xml.Schema
