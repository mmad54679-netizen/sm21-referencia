// namespace: (global)
// kind: class
// source: dump.cs lines 364761-364794

public sealed class StackFrames.StackFramesEnumerator : IEnumerator, IEnumerator<FirebaseCrashlyticsFrame>, IDisposable // TypeDefIndex: 6411
{
	// Fields
	private StackFrames collectionRef; // 0x10
	private int currentIndex; // 0x18
	private object currentObject; // 0x20
	private int currentSize; // 0x28

	// Properties
	private object System.Collections.IEnumerator.Current { get; }
	public FirebaseCrashlyticsFrame Current { get; }

	// Methods

	// RVA: 0x2B7AA9C Offset: 0x2B7AA9C VA: 0x2B7AA9C
	public void .ctor(StackFrames collection) { }

	// RVA: 0x2B7AB48 Offset: 0x2B7AB48 VA: 0x2B7AB48 Slot: 7
	public FirebaseCrashlyticsFrame get_Current() { }

	// RVA: 0x2B7AC58 Offset: 0x2B7AC58 VA: 0x2B7AC58 Slot: 5
	private object System.Collections.IEnumerator.get_Current() { }

	// RVA: 0x2B7AC5C Offset: 0x2B7AC5C VA: 0x2B7AC5C Slot: 4
	public bool MoveNext() { }

	// RVA: 0x2B7ACCC Offset: 0x2B7ACCC VA: 0x2B7ACCC Slot: 6
	public void Reset() { }

	// RVA: 0x2B7AD70 Offset: 0x2B7AD70 VA: 0x2B7AD70 Slot: 8
	public void Dispose() { }
}

// Namespace: Firebase.Crashlytics
