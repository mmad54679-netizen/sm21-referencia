// namespace: System.IO
// kind: class
// source: dump.cs lines 66735-66763

public class IOException : SystemException // TypeDefIndex: 631
{
	// Fields
	private string _maybeFullPath; // 0x88

	// Methods

	// RVA: 0x1F90610 Offset: 0x1F90610 VA: 0x1F90610
	public void .ctor() { }

	// RVA: 0x1F90684 Offset: 0x1F90684 VA: 0x1F90684
	public void .ctor(string message) { }

	// RVA: 0x1F906B8 Offset: 0x1F906B8 VA: 0x1F906B8
	public void .ctor(string message, int hresult) { }

	// RVA: 0x1F906EC Offset: 0x1F906EC VA: 0x1F906EC
	internal void .ctor(string message, int hresult, string maybeFullPath) { }

	// RVA: 0x1F90734 Offset: 0x1F90734 VA: 0x1F90734
	public void .ctor(string message, Exception innerException) { }

	// RVA: 0x1F90768 Offset: 0x1F90768 VA: 0x1F90768
	protected void .ctor(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System.IO
[ComVisibleAttribute] // RVA: 0xD8FE34 Offset: 0xD8FE34 VA: 0xD8FE34
[Serializable]
