// namespace: System.Net.Http
// kind: class
// source: dump.cs lines 334070-334117

public class HttpMethod : IEquatable<HttpMethod> // TypeDefIndex: 5541
{
	// Fields
	private static readonly HttpMethod delete_method; // 0x0
	private static readonly HttpMethod get_method; // 0x8
	private static readonly HttpMethod head_method; // 0x10
	private static readonly HttpMethod options_method; // 0x18
	private static readonly HttpMethod post_method; // 0x20
	private static readonly HttpMethod put_method; // 0x28
	private static readonly HttpMethod trace_method; // 0x30
	private readonly string method; // 0x10

	// Properties
	public string Method { get; }
	public static HttpMethod Post { get; }

	// Methods

	// RVA: 0x1C1E628 Offset: 0x1C1E628 VA: 0x1C1E628
	public void .ctor(string method) { }

	// RVA: 0x1C1E6D8 Offset: 0x1C1E6D8 VA: 0x1C1E6D8
	public string get_Method() { }

	// RVA: 0x1C1E6E0 Offset: 0x1C1E6E0 VA: 0x1C1E6E0
	public static HttpMethod get_Post() { }

	// RVA: 0x1C1E748 Offset: 0x1C1E748 VA: 0x1C1E748
	public static bool op_Equality(HttpMethod left, HttpMethod right) { }

	// RVA: 0x1C1E760 Offset: 0x1C1E760 VA: 0x1C1E760 Slot: 4
	public bool Equals(HttpMethod other) { }

	// RVA: 0x1C1E784 Offset: 0x1C1E784 VA: 0x1C1E784 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x1C1E824 Offset: 0x1C1E824 VA: 0x1C1E824 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x1C1E844 Offset: 0x1C1E844 VA: 0x1C1E844 Slot: 3
	public override string ToString() { }

	// RVA: 0x1C1E84C Offset: 0x1C1E84C VA: 0x1C1E84C
	private static void .cctor() { }
}

// Namespace: System.Net.Http
[Serializable]
