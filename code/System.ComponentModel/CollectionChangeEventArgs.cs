// namespace: System.ComponentModel
// kind: class
// source: dump.cs lines 213692-213714

public class CollectionChangeEventArgs : EventArgs // TypeDefIndex: 2641
{
	// Fields
	private CollectionChangeAction action; // 0x10
	private object element; // 0x18

	// Properties
	public virtual CollectionChangeAction Action { get; }
	public virtual object Element { get; }

	// Methods

	// RVA: 0x226BCBC Offset: 0x226BCBC VA: 0x226BCBC
	public void .ctor(CollectionChangeAction action, object element) { }

	// RVA: 0x226BD40 Offset: 0x226BD40 VA: 0x226BD40 Slot: 4
	public virtual CollectionChangeAction get_Action() { }

	// RVA: 0x226BD48 Offset: 0x226BD48 VA: 0x226BD48 Slot: 5
	public virtual object get_Element() { }
}

// Namespace: System.ComponentModel
