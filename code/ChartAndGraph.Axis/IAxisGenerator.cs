// namespace: ChartAndGraph.Axis
// kind: interface
// source: dump.cs lines 582551-582569

public interface IAxisGenerator // TypeDefIndex: 11768
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract Object This();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract GameObject GetGameObject();

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void FixLabels(AnyChart parent);

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void SetAxis(double scrollOffset, AnyChart parent, AxisBase axis, ChartOrientation axisOrientation, bool isSubDivisions);
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE38E28 Offset: 0xE38E28 VA: 0xE38E28
