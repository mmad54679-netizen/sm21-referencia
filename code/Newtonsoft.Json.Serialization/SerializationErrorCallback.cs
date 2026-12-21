// namespace: Newtonsoft.Json.Serialization
// kind: class
// source: dump.cs lines 383059-383077

public sealed class SerializationErrorCallback : MulticastDelegate // TypeDefIndex: 6894
{
	// Methods

	// RVA: 0x20075DC Offset: 0x20075DC VA: 0x20075DC
	public void .ctor(object object, IntPtr method) { }

	[NullableContextAttribute] // RVA: 0xE1B83C Offset: 0xE1B83C VA: 0xE1B83C
	// RVA: 0x20075EC Offset: 0x20075EC VA: 0x20075EC Slot: 12
	public virtual void Invoke(object o, StreamingContext context, ErrorContext errorContext) { }

	// RVA: 0x2007A38 Offset: 0x2007A38 VA: 0x2007A38 Slot: 13
	public virtual IAsyncResult BeginInvoke(object o, StreamingContext context, ErrorContext errorContext, AsyncCallback callback, object object) { }

	// RVA: 0x2007AD8 Offset: 0x2007AD8 VA: 0x2007AD8 Slot: 14
	public virtual void EndInvoke(IAsyncResult result) { }
}

// Namespace: Newtonsoft.Json.Serialization
