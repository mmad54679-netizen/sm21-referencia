// namespace: (global)
// kind: class
// source: dump.cs lines 52820-52884

public sealed class TimeZoneInfo.AdjustmentRule : IEquatable<TimeZoneInfo.AdjustmentRule>, ISerializable, IDeserializationCallback // TypeDefIndex: 315
{
	// Fields
	private DateTime m_dateStart; // 0x10
	private DateTime m_dateEnd; // 0x18
	private TimeSpan m_daylightDelta; // 0x20
	private TimeZoneInfo.TransitionTime m_daylightTransitionStart; // 0x28
	private TimeZoneInfo.TransitionTime m_daylightTransitionEnd; // 0x40
	private TimeSpan m_baseUtcOffsetDelta; // 0x58

	// Properties
	public DateTime DateStart { get; }
	public DateTime DateEnd { get; }
	public TimeSpan DaylightDelta { get; }
	public TimeZoneInfo.TransitionTime DaylightTransitionStart { get; }
	public TimeZoneInfo.TransitionTime DaylightTransitionEnd { get; }

	// Methods

	// RVA: 0x284A038 Offset: 0x284A038 VA: 0x284A038
	public DateTime get_DateStart() { }

	// RVA: 0x284A040 Offset: 0x284A040 VA: 0x284A040
	public DateTime get_DateEnd() { }

	// RVA: 0x284A048 Offset: 0x284A048 VA: 0x284A048
	public TimeSpan get_DaylightDelta() { }

	// RVA: 0x284A050 Offset: 0x284A050 VA: 0x284A050
	public TimeZoneInfo.TransitionTime get_DaylightTransitionStart() { }

	// RVA: 0x284A064 Offset: 0x284A064 VA: 0x284A064
	public TimeZoneInfo.TransitionTime get_DaylightTransitionEnd() { }

	// RVA: 0x284A078 Offset: 0x284A078 VA: 0x284A078 Slot: 4
	public bool Equals(TimeZoneInfo.AdjustmentRule other) { }

	// RVA: 0x284A2F4 Offset: 0x284A2F4 VA: 0x284A2F4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x284A300 Offset: 0x284A300 VA: 0x284A300
	private void .ctor() { }

	// RVA: 0x284A308 Offset: 0x284A308 VA: 0x284A308
	public static TimeZoneInfo.AdjustmentRule CreateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd) { }

	// RVA: 0x284A780 Offset: 0x284A780 VA: 0x284A780
	internal static TimeZoneInfo.AdjustmentRule CreateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd, TimeSpan baseUtcOffsetDelta) { }

	// RVA: 0x284A428 Offset: 0x284A428 VA: 0x284A428
	private static void ValidateAdjustmentRule(DateTime dateStart, DateTime dateEnd, TimeSpan daylightDelta, TimeZoneInfo.TransitionTime daylightTransitionStart, TimeZoneInfo.TransitionTime daylightTransitionEnd) { }

	// RVA: 0x284A7DC Offset: 0x284A7DC VA: 0x284A7DC Slot: 6
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0x284A920 Offset: 0x284A920 VA: 0x284A920 Slot: 5
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x284AACC Offset: 0x284AACC VA: 0x284AACC
	private void .ctor(SerializationInfo info, StreamingContext context) { }
}

// Namespace: 
[TypeForwardedFromAttribute] // RVA: 0xD8E3F8 Offset: 0xD8E3F8 VA: 0xD8E3F8
[Serializable]
