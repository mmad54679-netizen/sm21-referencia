// namespace: ChartAndGraph
// kind: interface
// source: dump.cs lines 578839-578954

public interface IInternalUse // TypeDefIndex: 11686
{
	// Properties
	public abstract CategoryLabels CategoryLabels { get; set; }
	public abstract ItemLabels ItemLabels { get; set; }
	public abstract GroupLabels GroupLabels { get; set; }
	public abstract HorizontalAxis HorizontalAxis { get; set; }
	public abstract VerticalAxis VerticalAxis { get; set; }
	public abstract Camera InternalTextCamera { get; }
	public abstract float InternalTextIdleDistance { get; }
	public abstract TextController InternalTextController { get; }
	public abstract LegenedData InternalLegendInfo { get; }
	public abstract float InternalTotalWidth { get; }
	public abstract float InternalTotalDepth { get; }
	public abstract float InternalTotalHeight { get; }
	public abstract bool InternalSupportsItemLabels { get; }
	public abstract bool InternalSupportsCategoryLables { get; }
	public abstract bool InternalSupportsGroupLabels { get; }
	public abstract bool HideHierarchy { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract CategoryLabels get_CategoryLabels();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void set_CategoryLabels(CategoryLabels value);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract ItemLabels get_ItemLabels();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void set_ItemLabels(ItemLabels value);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract GroupLabels get_GroupLabels();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void set_GroupLabels(GroupLabels value);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract HorizontalAxis get_HorizontalAxis();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void set_HorizontalAxis(HorizontalAxis value);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract VerticalAxis get_VerticalAxis();

	// RVA: -1 Offset: -1 Slot: 9
	public abstract void set_VerticalAxis(VerticalAxis value);

	// RVA: -1 Offset: -1 Slot: 10
	public abstract Camera get_InternalTextCamera();

	// RVA: -1 Offset: -1 Slot: 11
	public abstract float get_InternalTextIdleDistance();

	// RVA: -1 Offset: -1 Slot: 12
	public abstract TextController get_InternalTextController();

	// RVA: -1 Offset: -1 Slot: 13
	public abstract LegenedData get_InternalLegendInfo();

	// RVA: -1 Offset: -1 Slot: 14
	public abstract bool InternalHasValues(AxisBase axis);

	// RVA: -1 Offset: -1 Slot: 15
	public abstract double InternalMaxValue(AxisBase axis);

	// RVA: -1 Offset: -1 Slot: 16
	public abstract double InternalMinValue(AxisBase axis);

	// RVA: -1 Offset: -1 Slot: 17
	public abstract void InternalItemSelected(object userData);

	// RVA: -1 Offset: -1 Slot: 18
	public abstract void InternalItemLeave(object userData);

	// RVA: -1 Offset: -1 Slot: 19
	public abstract void InternalItemHovered(object userData);

	// RVA: -1 Offset: -1 Slot: 20
	public abstract void CallOnValidate();

	// RVA: -1 Offset: -1 Slot: 21
	public abstract float get_InternalTotalWidth();

	// RVA: -1 Offset: -1 Slot: 22
	public abstract float get_InternalTotalDepth();

	// RVA: -1 Offset: -1 Slot: 23
	public abstract float get_InternalTotalHeight();

	// RVA: -1 Offset: -1 Slot: 24
	public abstract bool get_InternalSupportsItemLabels();

	// RVA: -1 Offset: -1 Slot: 25
	public abstract bool get_InternalSupportsCategoryLables();

	// RVA: -1 Offset: -1 Slot: 26
	public abstract bool get_InternalSupportsGroupLabels();

	[CompilerGeneratedAttribute] // RVA: 0xE65420 Offset: 0xE65420 VA: 0xE65420
	// RVA: -1 Offset: -1 Slot: 27
	public abstract void add_Generated(Action value);

	[CompilerGeneratedAttribute] // RVA: 0xE65430 Offset: 0xE65430 VA: 0xE65430
	// RVA: -1 Offset: -1 Slot: 28
	public abstract void remove_Generated(Action value);

	// RVA: -1 Offset: -1 Slot: 29
	public abstract bool get_HideHierarchy();
}

// Namespace: ChartAndGraph
