// namespace: (global)
// kind: class
// source: dump.cs lines 546640-546692

public class Rand // TypeDefIndex: 10805
{
	// Fields
	public int seed; // 0x10
	private const int a = 16807;
	private const int m = 2147483647;
	private const int q = 127773;
	private const int r = 2836;
	private int frig; // 0x14

	// Methods

	// RVA: 0x1436A14 Offset: 0x1436A14 VA: 0x1436A14
	public void .ctor(int seed) { }

	// RVA: 0x1436EAC Offset: 0x1436EAC VA: 0x1436EAC
	public int Next() { }

	// RVA: 0x1436F04 Offset: 0x1436F04 VA: 0x1436F04
	public int getSeed() { }

	// RVA: 0x1436F0C Offset: 0x1436F0C VA: 0x1436F0C
	public void setSeed(int seed) { }

	// RVA: 0x1436ADC Offset: 0x1436ADC VA: 0x1436ADC
	public int Int(int max) { }

	// RVA: 0x1436F14 Offset: 0x1436F14 VA: 0x1436F14
	public float Float() { }

	// RVA: 0x1436F9C Offset: 0x1436F9C VA: 0x1436F9C
	public int Toss(float chance = 0.5) { }

	// RVA: 0x1436FC8 Offset: 0x1436FC8 VA: 0x1436FC8
	public int list(List<int> list) { }

	// RVA: 0x14370A8 Offset: 0x14370A8 VA: 0x14370A8
	public float list(List<float> list) { }

	// RVA: 0x1437188 Offset: 0x1437188 VA: 0x1437188
	public string list(List<string> list) { }

	// RVA: 0x1436C50 Offset: 0x1436C50 VA: 0x1436C50
	public float minMax(float min, float max) { }

	// RVA: 0x1437270 Offset: 0x1437270 VA: 0x1437270
	public float minMax(cRange range) { }

	// RVA: 0x1436D68 Offset: 0x1436D68 VA: 0x1436D68
	public float bellCurve(int n) { }
}

// Namespace: 
