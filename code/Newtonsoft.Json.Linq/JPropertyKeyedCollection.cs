// namespace: Newtonsoft.Json.Linq
// kind: class
// source: dump.cs lines 386264-386321

internal class JPropertyKeyedCollection : Collection<JToken> // TypeDefIndex: 6944
{
	// Fields
	private static readonly IEqualityComparer<string> Comparer; // 0x0
	[NullableAttribute] // RVA: 0xE18F88 Offset: 0xE18F88 VA: 0xE18F88
	private Dictionary<string, JToken> _dictionary; // 0x20

	// Properties
	public ICollection<string> Keys { get; }

	// Methods

	// RVA: 0x1CB8C48 Offset: 0x1CB8C48 VA: 0x1CB8C48
	public void .ctor() { }

	// RVA: 0x1CBC1C0 Offset: 0x1CBC1C0 VA: 0x1CBC1C0
	private void AddKey(string key, JToken item) { }

	// RVA: 0x1CBC2E0 Offset: 0x1CBC2E0 VA: 0x1CBC2E0 Slot: 34
	protected override void ClearItems() { }

	// RVA: 0x1CB9BB8 Offset: 0x1CB9BB8 VA: 0x1CB9BB8
	public bool Contains(string key) { }

	// RVA: 0x1CBC238 Offset: 0x1CBC238 VA: 0x1CBC238
	private void EnsureDictionary() { }

	// RVA: 0x1CBC354 Offset: 0x1CBC354 VA: 0x1CBC354
	private string GetKeyForItem(JToken item) { }

	// RVA: 0x1CBC3DC Offset: 0x1CBC3DC VA: 0x1CBC3DC Slot: 35
	protected override void InsertItem(int index, JToken item) { }

	// RVA: 0x1CBC45C Offset: 0x1CBC45C VA: 0x1CBC45C Slot: 36
	protected override void RemoveItem(int index) { }

	// RVA: 0x1CBC548 Offset: 0x1CBC548 VA: 0x1CBC548
	private void RemoveKey(string key) { }

	// RVA: 0x1CBC5BC Offset: 0x1CBC5BC VA: 0x1CBC5BC Slot: 37
	protected override void SetItem(int index, JToken item) { }

	// RVA: 0x1CB9090 Offset: 0x1CB9090 VA: 0x1CB9090
	public bool TryGetValue(string key, out JToken value) { }

	// RVA: 0x1CB9C84 Offset: 0x1CB9C84 VA: 0x1CB9C84
	public ICollection<string> get_Keys() { }

	// RVA: 0x1CB8D54 Offset: 0x1CB8D54 VA: 0x1CB8D54
	public int IndexOfReference(JToken t) { }

	// RVA: 0x1CBC7A8 Offset: 0x1CBC7A8 VA: 0x1CBC7A8
	private static void .cctor() { }
}

// Namespace: Newtonsoft.Json.Linq
[NullableContextAttribute] // RVA: 0xE14AF4 Offset: 0xE14AF4 VA: 0xE14AF4
[NullableAttribute] // RVA: 0xE14AF4 Offset: 0xE14AF4 VA: 0xE14AF4
