// namespace: ChartAndGraph
// kind: class
// source: dump.cs lines 572940-572969

public abstract class AbstractChartData // TypeDefIndex: 11578
{
	// Fields
	protected List<AbstractChartData.Slider> mSliders; // 0x10

	// Methods

	// RVA: 0x12FC740 Offset: 0x12FC740 VA: 0x12FC740
	protected void RemoveSliderForGroup(string group) { }

	// RVA: 0x12FC80C Offset: 0x12FC80C VA: 0x12FC80C
	protected void RemoveSliderForCategory(string category) { }

	// RVA: 0x12FC8D8 Offset: 0x12FC8D8 VA: 0x12FC8D8
	protected void RemoveSlider(string category, string group) { }

	// RVA: 0x12FC9A8 Offset: 0x12FC9A8 VA: 0x12FC9A8
	private bool DoSlider(AbstractChartData.Slider s) { }

	// RVA: 0x12FCA7C Offset: 0x12FCA7C VA: 0x12FCA7C
	protected void UpdateSliders() { }

	// RVA: -1 Offset: -1 Slot: 4
	protected abstract void SetValueInternal(string column, string row, double value);

	// RVA: 0x12FCB18 Offset: 0x12FCB18 VA: 0x12FCB18
	protected void .ctor() { }
}

// Namespace: 
