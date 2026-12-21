// namespace: (global)
// kind: class
// source: dump.cs lines 578599-578638

private class GraphData.Slider : BaseSlider // TypeDefIndex: 11679
{
	// Fields
	public string category; // 0x20
	public int from; // 0x28
	public DoubleVector3 To; // 0x30
	public DoubleVector3 current; // 0x48
	public int index; // 0x60
	private GraphData mParent; // 0x68

	// Properties
	public override string Category { get; }
	public override DoubleVector2 Max { get; }
	public override int MinIndex { get; }
	public override DoubleVector2 Min { get; }

	// Methods

	// RVA: 0x1AFC95C Offset: 0x1AFC95C VA: 0x1AFC95C Slot: 6
	public override string get_Category() { }

	// RVA: 0x1AFA848 Offset: 0x1AFA848 VA: 0x1AFA848
	public void .ctor(GraphData parent) { }

	// RVA: 0x1AFC964 Offset: 0x1AFC964 VA: 0x1AFC964 Slot: 4
	public override DoubleVector2 get_Max() { }

	// RVA: 0x1AFC970 Offset: 0x1AFC970 VA: 0x1AFC970 Slot: 7
	public override int get_MinIndex() { }

	// RVA: 0x1AFC978 Offset: 0x1AFC978 VA: 0x1AFC978 Slot: 5
	public override DoubleVector2 get_Min() { }

	// RVA: 0x1AFC984 Offset: 0x1AFC984 VA: 0x1AFC984 Slot: 8
	public override bool Update() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE3D468 Offset: 0xE3D468 VA: 0xE3D468
[Serializable]
