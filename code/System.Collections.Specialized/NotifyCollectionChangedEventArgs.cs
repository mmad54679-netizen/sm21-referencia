// namespace: System.Collections.Specialized
// kind: class
// source: dump.cs lines 225789-225825

public class NotifyCollectionChangedEventArgs : EventArgs // TypeDefIndex: 3010
{
	// Fields
	private NotifyCollectionChangedAction _action; // 0x10
	private IList _newItems; // 0x18
	private IList _oldItems; // 0x20
	private int _newStartingIndex; // 0x28
	private int _oldStartingIndex; // 0x2C

	// Methods

	// RVA: 0x226680C Offset: 0x226680C VA: 0x226680C
	public void .ctor(NotifyCollectionChangedAction action) { }

	// RVA: 0x2266A24 Offset: 0x2266A24 VA: 0x2266A24
	public void .ctor(NotifyCollectionChangedAction action, object changedItem, int index) { }

	// RVA: 0x2266C04 Offset: 0x2266C04 VA: 0x2266C04
	public void .ctor(NotifyCollectionChangedAction action, object newItem, object oldItem, int index) { }

	// RVA: 0x2266E48 Offset: 0x2266E48 VA: 0x2266E48
	public void .ctor(NotifyCollectionChangedAction action, IList newItems, IList oldItems, int startingIndex) { }

	// RVA: 0x2266BEC Offset: 0x2266BEC VA: 0x2266BEC
	private void InitializeAddOrRemove(NotifyCollectionChangedAction action, IList changedItems, int startingIndex) { }

	// RVA: 0x2266984 Offset: 0x2266984 VA: 0x2266984
	private void InitializeAdd(NotifyCollectionChangedAction action, IList newItems, int newStartingIndex) { }

	// RVA: 0x2267028 Offset: 0x2267028 VA: 0x2267028
	private void InitializeRemove(NotifyCollectionChangedAction action, IList oldItems, int oldStartingIndex) { }

	// RVA: 0x2266E00 Offset: 0x2266E00 VA: 0x2266E00
	private void InitializeMoveOrReplace(NotifyCollectionChangedAction action, IList newItems, IList oldItems, int startingIndex, int oldStartingIndex) { }
}

// Namespace: System.Collections.Specialized
