// namespace: (global)
// kind: interface
// source: dump.cs lines 413729-413769

public interface IES2Selectable // TypeDefIndex: 7663
{
	// Properties
	public abstract bool selected { get; set; }
	public abstract bool selectionChanged { get; set; }
	public abstract bool buttonSelected { get; set; }
	public abstract bool buttonSelectionChanged { get; set; }
	public abstract Object undoRecordObject { get; }

	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract bool get_selected();

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void set_selected(bool value);

	// RVA: -1 Offset: -1 Slot: 2
	public abstract bool get_selectionChanged();

	// RVA: -1 Offset: -1 Slot: 3
	public abstract void set_selectionChanged(bool value);

	// RVA: -1 Offset: -1 Slot: 4
	public abstract bool get_buttonSelected();

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void set_buttonSelected(bool value);

	// RVA: -1 Offset: -1 Slot: 6
	public abstract bool get_buttonSelectionChanged();

	// RVA: -1 Offset: -1 Slot: 7
	public abstract void set_buttonSelectionChanged(bool value);

	// RVA: -1 Offset: -1 Slot: 8
	public abstract Object get_undoRecordObject();
}

// Namespace: 
[Serializable]
