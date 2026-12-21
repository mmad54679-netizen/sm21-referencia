// namespace: System
// kind: class
// source: dump.cs lines 50305-50331

public sealed class ObsoleteAttribute : Attribute // TypeDefIndex: 281
{
	// Fields
	private string _message; // 0x10
	private bool _error; // 0x18

	// Properties
	public string Message { get; }

	// Methods

	// RVA: 0x1FE3FC4 Offset: 0x1FE3FC4 VA: 0x1FE3FC4
	public void .ctor() { }

	// RVA: 0x1FE3FF0 Offset: 0x1FE3FF0 VA: 0x1FE3FF0
	public void .ctor(string message) { }

	// RVA: 0x1FE4020 Offset: 0x1FE4020 VA: 0x1FE4020
	public void .ctor(string message, bool error) { }

	// RVA: 0x1FE4060 Offset: 0x1FE4060 VA: 0x1FE4060
	public string get_Message() { }
}

// Namespace: System
[ComVisibleAttribute] // RVA: 0xD8E030 Offset: 0xD8E030 VA: 0xD8E030
[Serializable]
