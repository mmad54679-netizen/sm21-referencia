// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 383040-383058

public sealed class SerializationCallback : MulticastDelegate // TypeDefIndex: 6893
{
	// Methods

	// RVA: 0x2007104 Offset: 0x2007104 VA: 0x2007104
	public void .ctor(object object, IntPtr method) { }

	[NullableContextAttribute] // RVA: 0xE1B828 Offset: 0xE1B828 VA: 0xE1B828
	// RVA: 0x2007114 Offset: 0x2007114 VA: 0x2007114 Slot: 12
	public virtual void Invoke(object o, StreamingContext context) { }

	// RVA: 0x2007534 Offset: 0x2007534 VA: 0x2007534 Slot: 13
	public virtual IAsyncResult BeginInvoke(object o, StreamingContext context, AsyncCallback callback, object object) { }

	// RVA: 0x20075D0 Offset: 0x20075D0 VA: 0x20075D0 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: Newtonsoft.Json.Serialization
