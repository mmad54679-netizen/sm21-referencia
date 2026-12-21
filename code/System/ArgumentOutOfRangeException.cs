// namespace: System
// kind: class
// source: dump.cs lines 43825-43864

public class ArgumentOutOfRangeException : ArgumentException, ISerializable // TypeDefIndex: 168
{
	// Fields
	private static string _rangeMessage; // 0x0
	private object m_actualValue; // 0x90

	// Properties
	private static string RangeMessage { get; }
	public override string Message { get; }

	// Methods

	// RVA: 0x1FF1C60 Offset: 0x1FF1C60 VA: 0x1FF1C60
	private static string get_RangeMessage() { }

	// RVA: 0x1FF1CF4 Offset: 0x1FF1CF4 VA: 0x1FF1CF4
	public void .ctor() { }

	// RVA: 0x1FF1D48 Offset: 0x1FF1D48 VA: 0x1FF1D48
	public void .ctor(string paramName) { }

	// RVA: 0x1FF1DA4 Offset: 0x1FF1DA4 VA: 0x1FF1DA4
	public void .ctor(string paramName, string message) { }

	// RVA: 0x1FF1DF8 Offset: 0x1FF1DF8 VA: 0x1FF1DF8
	public void .ctor(string paramName, object actualValue, string message) { }

	// RVA: 0x1FF1E5C Offset: 0x1FF1E5C VA: 0x1FF1E5C Slot: 5
	public override string get_Message() { }

	// RVA: 0x1FF1F80 Offset: 0x1FF1F80 VA: 0x1FF1F80 Slot: 11
	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FF2084 Offset: 0x1FF2084 VA: 0x1FF2084
	protected void .ctor(SerializationInfo info, StreamingContext context) { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8D818 Offset: 0xD8D818 VA: 0xD8D818
[Serializable]
