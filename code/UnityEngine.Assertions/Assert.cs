// namespace: UnityEngine.Assertions
// kind: class
// source: dump.cs lines 283581-283628

public static class Assert // TypeDefIndex: 4368
{
	// Fields
	[ObsoleteAttribute] // RVA: 0xDB47B4 Offset: 0xDB47B4 VA: 0xDB47B4
	public static bool raiseExceptions; // 0x0

	// Methods

	// RVA: 0x2308088 Offset: 0x2308088 VA: 0x2308088
	private static void Fail(string message, string userMessage) { }

	[ConditionalAttribute] // RVA: 0xDBC7D8 Offset: 0xDBC7D8 VA: 0xDBC7D8
	// RVA: -1 Offset: -1
	public static void AreEqual<T>(T expected, T actual, string message) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1935DA4 Offset: 0x1935DA4 VA: 0x1935DA4
	|-Assert.AreEqual<int>
	|
	|-RVA: 0x1936110 Offset: 0x1936110 VA: 0x1936110
	|-Assert.AreEqual<object>
	*/

	[ConditionalAttribute] // RVA: 0xDBC810 Offset: 0xDBC810 VA: 0xDBC810
	// RVA: -1 Offset: -1
	public static void AreEqual<T>(T expected, T actual, string message, IEqualityComparer<T> comparer) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1935E54 Offset: 0x1935E54 VA: 0x1935E54
	|-Assert.AreEqual<int>
	|
	|-RVA: 0x19361C0 Offset: 0x19361C0 VA: 0x19361C0
	|-Assert.AreEqual<object>
	*/

	[ConditionalAttribute] // RVA: 0xDBC848 Offset: 0xDBC848 VA: 0xDBC848
	// RVA: 0x23082F8 Offset: 0x23082F8 VA: 0x23082F8
	public static void AreEqual(Object expected, Object actual, string message) { }

	[ConditionalAttribute] // RVA: 0xDBC880 Offset: 0xDBC880 VA: 0xDBC880
	// RVA: 0x2308590 Offset: 0x2308590 VA: 0x2308590
	public static void AreEqual(int expected, int actual) { }

	// RVA: 0x230862C Offset: 0x230862C VA: 0x230862C
	private static void .cctor() { }
}

// Namespace: UnityEngine.Assertions
