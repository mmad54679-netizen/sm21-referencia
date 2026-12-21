// namespace: System.Net
// kind: class
// source: dump.cs lines 219481-219520

public abstract class WebResponse : MarshalByRefObject, ISerializable, IDisposable // TypeDefIndex: 2847
{
	// Properties
	public virtual Uri ResponseUri { get; }
	public virtual WebHeaderCollection Headers { get; }

	// Methods

	// RVA: 0x1AA1A24 Offset: 0x1AA1A24 VA: 0x1AA1A24
	protected void .ctor() { }

	// RVA: 0x1AA1A2C Offset: 0x1AA1A2C VA: 0x1AA1A2C
	protected void .ctor(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1AA1A34 Offset: 0x1AA1A34 VA: 0x1AA1A34 Slot: 6
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1AA1A40 Offset: 0x1AA1A40 VA: 0x1AA1A40 Slot: 8
	protected virtual void GetObjectData(SerializationInfo serializationInfo, StreamingContext streamingContext) { }

	// RVA: 0x1AA1A44 Offset: 0x1AA1A44 VA: 0x1AA1A44 Slot: 9
	public virtual void Close() { }

	// RVA: 0x1AA1A48 Offset: 0x1AA1A48 VA: 0x1AA1A48 Slot: 7
	public void Dispose() { }

	// RVA: 0x1AA1AC4 Offset: 0x1AA1AC4 VA: 0x1AA1AC4 Slot: 10
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x1AA1B9C Offset: 0x1AA1B9C VA: 0x1AA1B9C Slot: 11
	public virtual Stream GetResponseStream() { }

	// RVA: 0x1AA1BE4 Offset: 0x1AA1BE4 VA: 0x1AA1BE4 Slot: 12
	public virtual Uri get_ResponseUri() { }

	// RVA: 0x1AA1C2C Offset: 0x1AA1C2C VA: 0x1AA1C2C Slot: 13
	public virtual WebHeaderCollection get_Headers() { }
}

// Namespace: System.Net
