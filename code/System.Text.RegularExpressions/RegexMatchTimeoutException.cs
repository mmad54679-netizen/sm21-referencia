// namespace: System.Text.RegularExpressions
// kind: class
// source: dump.cs lines 212717-212745

public class RegexMatchTimeoutException : TimeoutException, ISerializable // TypeDefIndex: 2613
{
	// Fields
	private string regexInput; // 0x88
	private string regexPattern; // 0x90
	private TimeSpan matchTimeout; // 0x98

	// Methods

	// RVA: 0x1FCF10C Offset: 0x1FCF10C VA: 0x1FCF10C
	public void .ctor(string regexInput, string regexPattern, TimeSpan matchTimeout) { }

	// RVA: 0x1FCF1D0 Offset: 0x1FCF1D0 VA: 0x1FCF1D0
	public void .ctor() { }

	// RVA: 0x1FCF2D0 Offset: 0x1FCF2D0 VA: 0x1FCF2D0
	protected void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x1FCF3DC Offset: 0x1FCF3DC VA: 0x1FCF3DC Slot: 4
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo si, StreamingContext context) { }

	// RVA: 0x1FCF250 Offset: 0x1FCF250 VA: 0x1FCF250
	private void Init() { }

	// RVA: 0x1FCF1C4 Offset: 0x1FCF1C4 VA: 0x1FCF1C4
	private void Init(string input, string pattern, TimeSpan timeout) { }
}

// Namespace: System.Text.RegularExpressions
