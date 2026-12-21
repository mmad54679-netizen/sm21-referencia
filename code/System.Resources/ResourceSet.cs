// namespace: System.Resources
// kind: class
// source: dump.cs lines 61701-61755

public class ResourceSet : IDisposable, IEnumerable // TypeDefIndex: 494
{
	// Fields
	protected IResourceReader Reader; // 0x10
	protected Hashtable Table; // 0x18
	private Hashtable _caseInsensitiveTable; // 0x20

	// Methods

	// RVA: 0x19F0610 Offset: 0x19F0610 VA: 0x19F0610
	protected void .ctor() { }

	// RVA: 0x19F0698 Offset: 0x19F0698 VA: 0x19F0698
	internal void .ctor(bool junk) { }

	// RVA: 0x19F0638 Offset: 0x19F0638 VA: 0x19F0638
	private void CommonInit() { }

	// RVA: 0x19F06A0 Offset: 0x19F06A0 VA: 0x19F06A0 Slot: 6
	protected virtual void Dispose(bool disposing) { }

	// RVA: 0x19F076C Offset: 0x19F076C VA: 0x19F076C Slot: 4
	public void Dispose() { }

	[ComVisibleAttribute] // RVA: 0xD9929C Offset: 0xD9929C VA: 0xD9929C
	// RVA: 0x19F077C Offset: 0x19F077C VA: 0x19F077C Slot: 7
	public virtual IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x19F0828 Offset: 0x19F0828 VA: 0x19F0828 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x19F0780 Offset: 0x19F0780 VA: 0x19F0780
	private IDictionaryEnumerator GetEnumeratorHelper() { }

	// RVA: 0x19F082C Offset: 0x19F082C VA: 0x19F082C Slot: 8
	public virtual string GetString(string name) { }

	// RVA: 0x19F0A94 Offset: 0x19F0A94 VA: 0x19F0A94 Slot: 9
	public virtual string GetString(string name, bool ignoreCase) { }

	// RVA: 0x19F0F7C Offset: 0x19F0F7C VA: 0x19F0F7C Slot: 10
	public virtual object GetObject(string name) { }

	// RVA: 0x19F0F80 Offset: 0x19F0F80 VA: 0x19F0F80 Slot: 11
	public virtual object GetObject(string name, bool ignoreCase) { }

	// RVA: 0x19F099C Offset: 0x19F099C VA: 0x19F099C
	private object GetObjectInternal(string name) { }

	// RVA: 0x19F0C98 Offset: 0x19F0C98 VA: 0x19F0C98
	private object GetCaseInsensitiveObjectInternal(string name) { }
}

// Namespace: System.Resources
[Serializable]
