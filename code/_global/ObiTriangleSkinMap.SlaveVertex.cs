// namespace: (global)
// kind: class
// source: dump.cs lines 404122-404148

public class ObiTriangleSkinMap.SlaveVertex // TypeDefIndex: 7444
{
	// Fields
	public int slaveIndex; // 0x10
	public int masterTriangleIndex; // 0x14
	public ObiTriangleSkinMap.BarycentricPoint position; // 0x18
	public ObiTriangleSkinMap.BarycentricPoint normal; // 0x28
	public ObiTriangleSkinMap.BarycentricPoint tangent; // 0x38

	// Properties
	public static ObiTriangleSkinMap.SlaveVertex empty { get; }
	public bool isEmpty { get; }

	// Methods

	// RVA: 0x2322808 Offset: 0x2322808 VA: 0x2322808
	public static ObiTriangleSkinMap.SlaveVertex get_empty() { }

	// RVA: 0x2324748 Offset: 0x2324748 VA: 0x2324748
	public bool get_isEmpty() { }

	// RVA: 0x2322E44 Offset: 0x2322E44 VA: 0x2322E44
	public void .ctor(int slaveIndex, int masterTriangleIndex, ObiTriangleSkinMap.BarycentricPoint position, ObiTriangleSkinMap.BarycentricPoint normal, ObiTriangleSkinMap.BarycentricPoint tangent) { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE265FC Offset: 0xE265FC VA: 0xE265FC
