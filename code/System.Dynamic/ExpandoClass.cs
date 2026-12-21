// namespace: System.Dynamic
// kind: class
// source: dump.cs lines 258132-258173

internal class ExpandoClass // TypeDefIndex: 3702
{
	// Fields
	private readonly string[] _keys; // 0x10
	private readonly int _hashCode; // 0x18
	private Dictionary<int, List<WeakReference>> _transitions; // 0x20
	internal static readonly ExpandoClass Empty; // 0x0

	// Properties
	internal string[] Keys { get; }

	// Methods

	// RVA: 0x22B39E8 Offset: 0x22B39E8 VA: 0x22B39E8
	internal void .ctor() { }

	// RVA: 0x22B3AD4 Offset: 0x22B3AD4 VA: 0x22B3AD4
	internal void .ctor(string[] keys, int hashCode) { }

	// RVA: 0x22B3B10 Offset: 0x22B3B10 VA: 0x22B3B10
	internal ExpandoClass FindNewClass(string newKey) { }

	// RVA: 0x22B3E48 Offset: 0x22B3E48 VA: 0x22B3E48
	private List<WeakReference> GetTransitionList(int hashCode) { }

	// RVA: 0x22B3F40 Offset: 0x22B3F40 VA: 0x22B3F40
	internal int GetValueIndex(string name, bool caseInsensitive, ExpandoObject obj) { }

	// RVA: 0x22B40F0 Offset: 0x22B40F0 VA: 0x22B40F0
	internal int GetValueIndexCaseSensitive(string name) { }

	// RVA: 0x22B3F50 Offset: 0x22B3F50 VA: 0x22B3F50
	private int GetValueIndexCaseInsensitive(string name, ExpandoObject obj) { }

	// RVA: 0x22B4230 Offset: 0x22B4230 VA: 0x22B4230
	internal string[] get_Keys() { }

	// RVA: 0x22B4238 Offset: 0x22B4238 VA: 0x22B4238
	private static void .cctor() { }
}

// Namespace: System.Dynamic
