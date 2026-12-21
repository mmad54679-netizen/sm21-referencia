// namespace: System.Runtime.Serialization
// kind: class
// source: dump.cs lines 87261-87292

public class ObjectIDGenerator // TypeDefIndex: 1077
{
	// Fields
	internal int m_currentCount; // 0x10
	internal int m_currentSize; // 0x14
	internal long[] m_ids; // 0x18
	internal object[] m_objs; // 0x20
	private static readonly int[] sizes; // 0x0

	// Methods

	// RVA: 0x1D7831C Offset: 0x1D7831C VA: 0x1D7831C
	public void .ctor() { }

	// RVA: 0x1D82CD8 Offset: 0x1D82CD8 VA: 0x1D82CD8
	private int FindElement(object obj, out bool found) { }

	// RVA: 0x1D82DB0 Offset: 0x1D82DB0 VA: 0x1D82DB0 Slot: 4
	public virtual long GetId(object obj, out bool firstTime) { }

	// RVA: 0x1D83240 Offset: 0x1D83240 VA: 0x1D83240 Slot: 5
	public virtual long HasId(object obj, out bool firstTime) { }

	// RVA: 0x1D82F78 Offset: 0x1D82F78 VA: 0x1D82F78
	private void Rehash() { }

	// RVA: 0x1D83354 Offset: 0x1D83354 VA: 0x1D83354
	private static void .cctor() { }
}

// Namespace: System.Runtime.Serialization
[ComVisibleAttribute] // RVA: 0xD918EC Offset: 0xD918EC VA: 0xD918EC
