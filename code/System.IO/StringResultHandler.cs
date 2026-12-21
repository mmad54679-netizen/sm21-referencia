// namespace: System.IO
// kind: class
// source: dump.cs lines 66629-66647

internal class StringResultHandler : SearchResultHandler<string> // TypeDefIndex: 627
{
	// Fields
	private bool _includeFiles; // 0x10
	private bool _includeDirs; // 0x11

	// Methods

	// RVA: 0x1F901C8 Offset: 0x1F901C8 VA: 0x1F901C8
	internal void .ctor(bool includeFiles, bool includeDirs) { }

	// RVA: 0x1F9EDD4 Offset: 0x1F9EDD4 VA: 0x1F9EDD4 Slot: 4
	internal override bool IsResultIncluded(SearchResult result) { }

	// RVA: 0x1F9EE34 Offset: 0x1F9EE34 VA: 0x1F9EE34 Slot: 5
	internal override string CreateObject(SearchResult result) { }
}

// Namespace: System.IO
