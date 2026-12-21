// namespace: System
// kind: struct
// source: dump.cs lines 48764-48799

internal struct DateTimeResult // TypeDefIndex: 238
{
	// Fields
	internal int Year; // 0x0
	internal int Month; // 0x4
	internal int Day; // 0x8
	internal int Hour; // 0xC
	internal int Minute; // 0x10
	internal int Second; // 0x14
	internal double fraction; // 0x18
	internal int era; // 0x20
	internal ParseFlags flags; // 0x24
	internal TimeSpan timeZoneOffset; // 0x28
	internal Calendar calendar; // 0x30
	internal DateTime parsedDate; // 0x38
	internal ParseFailureKind failure; // 0x40
	internal string failureMessageID; // 0x48
	internal object failureMessageFormatArgument; // 0x50
	internal string failureArgumentName; // 0x58

	// Methods

	// RVA: 0xF525F8 Offset: 0xF525F8 VA: 0xF525F8
	internal void Init() { }

	// RVA: 0xF52618 Offset: 0xF52618 VA: 0xF52618
	internal void SetDate(int year, int month, int day) { }

	// RVA: 0xF52624 Offset: 0xF52624 VA: 0xF52624
	internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument) { }

	// RVA: 0xF52630 Offset: 0xF52630 VA: 0xF52630
	internal void SetFailure(ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument, string failureArgumentName) { }
}

// Namespace: System
