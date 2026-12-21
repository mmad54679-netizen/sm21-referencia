// namespace: (global)
// kind: struct
// source: dump.cs lines 52885-52957

public struct TimeZoneInfo.TransitionTime : IEquatable<TimeZoneInfo.TransitionTime>, ISerializable, IDeserializationCallback // TypeDefIndex: 316
{
	// Fields
	private DateTime m_timeOfDay; // 0x0
	private byte m_month; // 0x8
	private byte m_week; // 0x9
	private byte m_day; // 0xA
	private DayOfWeek m_dayOfWeek; // 0xC
	private bool m_isFixedDateRule; // 0x10

	// Properties
	public DateTime TimeOfDay { get; }
	public int Month { get; }
	public int Week { get; }
	public int Day { get; }
	public DayOfWeek DayOfWeek { get; }
	public bool IsFixedDateRule { get; }

	// Methods

	// RVA: 0xF5F454 Offset: 0xF5F454 VA: 0xF5F454
	public DateTime get_TimeOfDay() { }

	// RVA: 0xF5F45C Offset: 0xF5F45C VA: 0xF5F45C
	public int get_Month() { }

	// RVA: 0xF5F464 Offset: 0xF5F464 VA: 0xF5F464
	public int get_Week() { }

	// RVA: 0xF5F46C Offset: 0xF5F46C VA: 0xF5F46C
	public int get_Day() { }

	// RVA: 0xF5F474 Offset: 0xF5F474 VA: 0xF5F474
	public DayOfWeek get_DayOfWeek() { }

	// RVA: 0xF5F47C Offset: 0xF5F47C VA: 0xF5F47C
	public bool get_IsFixedDateRule() { }

	// RVA: 0xF5F484 Offset: 0xF5F484 VA: 0xF5F484 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x284AEF4 Offset: 0x284AEF4 VA: 0x284AEF4
	public static bool op_Inequality(TimeZoneInfo.TransitionTime t1, TimeZoneInfo.TransitionTime t2) { }

	// RVA: 0xF5F48C Offset: 0xF5F48C VA: 0xF5F48C Slot: 4
	public bool Equals(TimeZoneInfo.TransitionTime other) { }

	// RVA: 0xF5F4C4 Offset: 0xF5F4C4 VA: 0xF5F4C4 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x284AF40 Offset: 0x284AF40 VA: 0x284AF40
	public static TimeZoneInfo.TransitionTime CreateFixedDateRule(DateTime timeOfDay, int month, int day) { }

	// RVA: 0x284B030 Offset: 0x284B030 VA: 0x284B030
	public static TimeZoneInfo.TransitionTime CreateFloatingDateRule(DateTime timeOfDay, int month, int week, DayOfWeek dayOfWeek) { }

	// RVA: 0x284AFB4 Offset: 0x284AFB4 VA: 0x284AFB4
	private static TimeZoneInfo.TransitionTime CreateTransitionTime(DateTime timeOfDay, int month, int week, int day, DayOfWeek dayOfWeek, bool isFixedDateRule) { }

	// RVA: 0x284B0A0 Offset: 0x284B0A0 VA: 0x284B0A0
	private static void ValidateTransitionTime(DateTime timeOfDay, int month, int week, int day, DayOfWeek dayOfWeek) { }

	// RVA: 0xF5F4D8 Offset: 0xF5F4D8 VA: 0xF5F4D8 Slot: 6
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	// RVA: 0xF5F4E0 Offset: 0xF5F4E0 VA: 0xF5F4E0 Slot: 5
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0xF5F4E8 Offset: 0xF5F4E8 VA: 0xF5F4E8
	private void .ctor(SerializationInfo info, StreamingContext context) { }
}

// Namespace: 
