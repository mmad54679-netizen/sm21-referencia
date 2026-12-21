// namespace: Firebase
// kind: class
// source: dump.cs lines 318849-318887

internal class ExceptionAggregator // TypeDefIndex: 5272
{
	// Fields
	[ThreadStaticAttribute] // RVA: 0xDF7D84 Offset: 0xDF7D84 VA: 0xDF7D84
	private static List<Exception> threadLocalExceptions; // 0x80000000

	// Properties
	private static List<Exception> Exceptions { get; }

	// Methods

	// RVA: 0x2B7C534 Offset: 0x2B7C534 VA: 0x2B7C534
	private static List<Exception> get_Exceptions() { }

	// RVA: 0x2B7C5C4 Offset: 0x2B7C5C4 VA: 0x2B7C5C4
	public static Exception GetAndClearPendingExceptions() { }

	// RVA: 0x2B7C694 Offset: 0x2B7C694 VA: 0x2B7C694
	public static void ThrowAndClearPendingExceptions() { }

	// RVA: 0x2B7C6EC Offset: 0x2B7C6EC VA: 0x2B7C6EC
	public static Exception LogException(Exception exception) { }

	// RVA: 0x2B7C44C Offset: 0x2B7C44C VA: 0x2B7C44C
	public static void Wrap(Action action) { }

	// RVA: -1 Offset: -1
	public static T Wrap<T>(Func<T> func, T errorValue) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x1945694 Offset: 0x1945694 VA: 0x1945694
	|-ExceptionAggregator.Wrap<int>
	|
	|-RVA: 0x19457A0 Offset: 0x19457A0 VA: 0x19457A0
	|-ExceptionAggregator.Wrap<object>
	*/
}

// Namespace: Firebase.Platform
