// namespace: UnityEngine.EventSystems
// kind: struct
// source: dump.cs lines 305380-305417

public struct RaycastResult // TypeDefIndex: 4888
{
	// Fields
	private GameObject m_GameObject; // 0x0
	public BaseRaycaster module; // 0x8
	public float distance; // 0x10
	public float index; // 0x14
	public int depth; // 0x18
	public int sortingLayer; // 0x1C
	public int sortingOrder; // 0x20
	public Vector3 worldPosition; // 0x24
	public Vector3 worldNormal; // 0x30
	public Vector2 screenPosition; // 0x3C
	public int displayIndex; // 0x44

	// Properties
	public GameObject gameObject { get; set; }
	public bool isValid { get; }

	// Methods

	// RVA: 0xF3C794 Offset: 0xF3C794 VA: 0xF3C794
	public GameObject get_gameObject() { }

	// RVA: 0xF3C79C Offset: 0xF3C79C VA: 0xF3C79C
	public void set_gameObject(GameObject value) { }

	// RVA: 0xF3C7A4 Offset: 0xF3C7A4 VA: 0xF3C7A4
	public bool get_isValid() { }

	// RVA: 0xF3C7AC Offset: 0xF3C7AC VA: 0xF3C7AC
	public void Clear() { }

	// RVA: 0xF3C7B4 Offset: 0xF3C7B4 VA: 0xF3C7B4 Slot: 3
	public override string ToString() { }
}

// Namespace: UnityEngine.EventSystems
