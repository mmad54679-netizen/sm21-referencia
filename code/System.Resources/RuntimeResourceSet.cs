// namespace: System.Resources
// kind: class
// source: dump.cs lines 61784-61834

internal sealed class RuntimeResourceSet : ResourceSet, IEnumerable // TypeDefIndex: 496
{
	// Fields
	internal const int Version = 2;
	private Dictionary<string, ResourceLocator> _resCache; // 0x28
	private ResourceReader _defaultReader; // 0x30
	private Dictionary<string, ResourceLocator> _caseInsensitiveTable; // 0x38
	private bool _haveReadFromReader; // 0x40

	// Methods

	// RVA: 0x19F0FD0 Offset: 0x19F0FD0 VA: 0x19F0FD0
	internal void .ctor(string fileName) { }

	// RVA: 0x19F10DC Offset: 0x19F10DC VA: 0x19F10DC
	internal void .ctor(Stream stream) { }

	// RVA: 0x19F11B8 Offset: 0x19F11B8 VA: 0x19F11B8 Slot: 6
	protected override void Dispose(bool disposing) { }

	// RVA: 0x19F12A4 Offset: 0x19F12A4 VA: 0x19F12A4 Slot: 7
	public override IDictionaryEnumerator GetEnumerator() { }

	// RVA: 0x19F13BC Offset: 0x19F13BC VA: 0x19F13BC Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x19F12A8 Offset: 0x19F12A8 VA: 0x19F12A8
	private IDictionaryEnumerator GetEnumeratorHelper() { }

	// RVA: 0x19F13C0 Offset: 0x19F13C0 VA: 0x19F13C0 Slot: 8
	public override string GetString(string key) { }

	// RVA: 0x19F1D4C Offset: 0x19F1D4C VA: 0x19F1D4C Slot: 9
	public override string GetString(string key, bool ignoreCase) { }

	// RVA: 0x19F1DD0 Offset: 0x19F1DD0 VA: 0x19F1DD0 Slot: 10
	public override object GetObject(string key) { }

	// RVA: 0x19F1DDC Offset: 0x19F1DDC VA: 0x19F1DDC Slot: 11
	public override object GetObject(string key, bool ignoreCase) { }

	// RVA: 0x19F1440 Offset: 0x19F1440 VA: 0x19F1440
	private object GetObject(string key, bool ignoreCase, bool isString) { }

	// RVA: 0x19F1DE8 Offset: 0x19F1DE8 VA: 0x19F1DE8
	private object ResolveResourceLocator(ResourceLocator resLocation, string key, Dictionary<string, ResourceLocator> copyOfCache, bool keyInWrongCase) { }
}

// Namespace: System.Resources
[ComVisibleAttribute] // RVA: 0xD8EB90 Offset: 0xD8EB90 VA: 0xD8EB90
[AttributeUsageAttribute] // RVA: 0xD8EB90 Offset: 0xD8EB90 VA: 0xD8EB90
