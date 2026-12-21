// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 579566-579592

public class BoxPathGenerator : SmoothPathGenerator // TypeDefIndex: 11704
{
	// Fields
	[RangeAttribute] // RVA: 0xE4A304 Offset: 0xE4A304 VA: 0xE4A304
	public float HeightRatio; // 0x48
	private List<int> mTmpTringle; // 0x50
	private List<Vector2> mTmpUv; // 0x58
	private List<Vector3> mVertices; // 0x60

	// Methods

	// RVA: 0x1DA0A64 Offset: 0x1DA0A64 VA: 0x1DA0A64
	private int WriteBox(float thickness, Quaternion rotation, Vector3 center, float u) { }

	// RVA: 0x1DA1028 Offset: 0x1DA1028 VA: 0x1DA1028
	private void AddTringles(List<int> tringles, int from, int to) { }

	// RVA: 0x1DA1228 Offset: 0x1DA1228 VA: 0x1DA1228 Slot: 4
	public override void Generator(Vector3[] path, float thickness, bool closed) { }

	// RVA: 0x1DA1A98 Offset: 0x1DA1A98 VA: 0x1DA1A98
	public void .ctor() { }
}

// Namespace: ChartAndGraph
[RequireComponent] // RVA: 0xE38A6C Offset: 0xE38A6C VA: 0xE38A6C
[RequireComponent] // RVA: 0xE38A6C Offset: 0xE38A6C VA: 0xE38A6C
