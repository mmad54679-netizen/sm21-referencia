// namespace: System.Xml.Serialization
// kind: class
// source: dump.cs lines 191733-191750

public sealed class XmlSerializationFixupCallback : MulticastDelegate // TypeDefIndex: 2082
{
	// Methods

	// RVA: 0x21A8C7C Offset: 0x21A8C7C VA: 0x21A8C7C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x21A8C8C Offset: 0x21A8C8C VA: 0x21A8C8C Slot: 12
	public virtual void Invoke(object fixup) { }

	// RVA: 0x21A9020 Offset: 0x21A9020 VA: 0x21A9020 Slot: 13
	public virtual IAsyncResult BeginInvoke(object fixup, AsyncCallback callback, object object) { }

	// RVA: 0x21A9044 Offset: 0x21A9044 VA: 0x21A9044 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: System.Xml.Serialization
