// namespace: UnityEngine.Rendering
// kind: class
// source: dump.cs lines 313279-313299

public class PackingAttribute : Attribute // TypeDefIndex: 5124
{
	// Fields
	public string[] displayNames; // 0x10
	public float[] range; // 0x18
	public FieldPacking packingScheme; // 0x20
	public int offsetInSource; // 0x24
	public int sizeInBits; // 0x28
	public bool isDirection; // 0x2C
	public bool sRGBDisplay; // 0x2D

	// Methods

	// RVA: 0x1DB9F34 Offset: 0x1DB9F34 VA: 0x1DB9F34
	public void .ctor(string[] displayNames, FieldPacking packingScheme = 0, int bitSize = 32, int offsetInSource = 0, float minValue = 0, float maxValue = 1, bool isDirection = False, bool sRGBDisplay = False) { }

	// RVA: 0x1DBA020 Offset: 0x1DBA020 VA: 0x1DBA020
	public void .ctor(string displayName = "", FieldPacking packingScheme = 0, int bitSize = 0, int offsetInSource = 0, float minValue = 0, float maxValue = 1, bool isDirection = False, bool sRGBDisplay = False) { }
}

// Namespace: UnityEngine.Rendering
