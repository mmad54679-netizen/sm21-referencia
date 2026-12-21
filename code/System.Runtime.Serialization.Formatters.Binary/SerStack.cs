// namespace: System.Runtime.Serialization.Formatters.Binary
// kind: class
// source: dump.cs lines 90272-90305

internal sealed class SerStack // TypeDefIndex: 1159
{
	// Fields
	internal object[] objects; // 0x10
	internal string stackId; // 0x18
	internal int top; // 0x20

	// Methods

	// RVA: 0x1D73628 Offset: 0x1D73628 VA: 0x1D73628
	internal void .ctor(string stackId) { }

	// RVA: 0x1D75528 Offset: 0x1D75528 VA: 0x1D75528
	internal void Push(object obj) { }

	// RVA: 0x1D755E0 Offset: 0x1D755E0 VA: 0x1D755E0
	internal object Pop() { }

	// RVA: 0x1D7C4EC Offset: 0x1D7C4EC VA: 0x1D7C4EC
	internal void IncreaseCapacity() { }

	// RVA: 0x1D75C98 Offset: 0x1D75C98 VA: 0x1D75C98
	internal object Peek() { }

	// RVA: 0x1D7C57C Offset: 0x1D7C57C VA: 0x1D7C57C
	internal object PeekPeek() { }

	// RVA: 0x1D7B8EC Offset: 0x1D7B8EC VA: 0x1D7B8EC
	internal bool IsEmpty() { }
}

// Namespace: System.Runtime.Serialization.Formatters.Binary
[DefaultMemberAttribute] // RVA: 0xD91B80 Offset: 0xD91B80 VA: 0xD91B80
[Serializable]
