// namespace: UnityEngine.SceneManagement
// kind: struct
// source: dump.cs lines 277436-277475

public struct Scene // TypeDefIndex: 4082
{
	// Fields
	[SerializeField] // RVA: 0xDB3B30 Offset: 0xDB3B30 VA: 0xDB3B30
	private int m_Handle; // 0x0

	// Properties
	public int handle { get; }
	public string name { get; }
	public int buildIndex { get; }

	// Methods

	[StaticAccessorAttribute] // RVA: 0xDBA6F8 Offset: 0xDBA6F8 VA: 0xDBA6F8
	// RVA: 0x23014E8 Offset: 0x23014E8 VA: 0x23014E8
	private static string GetNameInternal(int sceneHandle) { }

	[StaticAccessorAttribute] // RVA: 0xDBA734 Offset: 0xDBA734 VA: 0xDBA734
	// RVA: 0x2301528 Offset: 0x2301528 VA: 0x2301528
	private static int GetBuildIndexInternal(int sceneHandle) { }

	// RVA: 0xF556DC Offset: 0xF556DC VA: 0xF556DC
	public int get_handle() { }

	// RVA: 0xF556E4 Offset: 0xF556E4 VA: 0xF556E4
	public string get_name() { }

	// RVA: 0xF55724 Offset: 0xF55724 VA: 0xF55724
	public int get_buildIndex() { }

	// RVA: 0xF55764 Offset: 0xF55764 VA: 0xF55764 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF5576C Offset: 0xF5576C VA: 0xF5576C Slot: 0
	public override bool Equals(object other) { }
}

// Namespace: UnityEngine.SceneManagement
[StaticAccessorAttribute] // RVA: 0xDB0520 Offset: 0xDB0520 VA: 0xDB0520
[NativeHeaderAttribute] // RVA: 0xDB0520 Offset: 0xDB0520 VA: 0xDB0520
