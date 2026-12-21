// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 212299-212329

public class Group : Capture // TypeDefIndex: 2605
{
	// Fields
	internal static Group _emptygroup; // 0x0
	internal int[] _caps; // 0x20
	internal int _capcount; // 0x28
	internal CaptureCollection _capcoll; // 0x30
	[OptionalFieldAttribute] // RVA: 0xDA42B4 Offset: 0xDA42B4 VA: 0xDA42B4
	internal string _name; // 0x38

	// Properties
	public bool Success { get; }

	// Methods

	// RVA: 0x1FBF98C Offset: 0x1FBF98C VA: 0x1FBF98C
	internal void .ctor(string text, int[] caps, int capcount, string name) { }

	// RVA: 0x1FBFA3C Offset: 0x1FBFA3C VA: 0x1FBFA3C
	public bool get_Success() { }

	// RVA: 0x1FBFA4C Offset: 0x1FBFA4C VA: 0x1FBFA4C
	private static void .cctor() { }

	// RVA: 0x1FBFB08 Offset: 0x1FBFB08 VA: 0x1FBFB08
	internal void .ctor() { }
}

// Namespace: System.Text.RegularExpressions
[DefaultMemberAttribute] // RVA: 0xDA2E78 Offset: 0xDA2E78 VA: 0xDA2E78
[Serializable]
