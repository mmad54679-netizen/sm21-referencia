// namespace: UnityEngine.SocialPlatforms.Impl
// kind: class
// source: dump.cs lines 295270-295349

public class Leaderboard : ILeaderboard // TypeDefIndex: 4662
{
	// Fields
	private bool m_Loading; // 0x10
	private IScore m_LocalUserScore; // 0x18
	private uint m_MaxRange; // 0x20
	private IScore[] m_Scores; // 0x28
	private string m_Title; // 0x30
	private string[] m_UserIDs; // 0x38
	[CompilerGeneratedAttribute] // RVA: 0xDDFB20 Offset: 0xDDFB20 VA: 0xDDFB20
	[DebuggerBrowsableAttribute] // RVA: 0xDDFB20 Offset: 0xDDFB20 VA: 0xDDFB20
	private string <id>k__BackingField; // 0x40
	[CompilerGeneratedAttribute] // RVA: 0xDDFB5C Offset: 0xDDFB5C VA: 0xDDFB5C
	[DebuggerBrowsableAttribute] // RVA: 0xDDFB5C Offset: 0xDDFB5C VA: 0xDDFB5C
	private UserScope <userScope>k__BackingField; // 0x48
	[DebuggerBrowsableAttribute] // RVA: 0xDDFB98 Offset: 0xDDFB98 VA: 0xDDFB98
	[CompilerGeneratedAttribute] // RVA: 0xDDFB98 Offset: 0xDDFB98 VA: 0xDDFB98
	private Range <range>k__BackingField; // 0x4C
	[DebuggerBrowsableAttribute] // RVA: 0xDDFBD4 Offset: 0xDDFBD4 VA: 0xDDFBD4
	[CompilerGeneratedAttribute] // RVA: 0xDDFBD4 Offset: 0xDDFBD4 VA: 0xDDFBD4
	private TimeScope <timeScope>k__BackingField; // 0x54

	// Properties
	public bool loading { get; }
	public string id { get; set; }
	public UserScope userScope { get; set; }
	public Range range { get; set; }
	public TimeScope timeScope { get; set; }

	// Methods

	// RVA: 0x2BBDE14 Offset: 0x2BBDE14 VA: 0x2BBDE14
	public void .ctor() { }

	// RVA: 0x2BBDFB4 Offset: 0x2BBDFB4 VA: 0x2BBDFB4 Slot: 3
	public override string ToString() { }

	// RVA: 0x2BBE4CC Offset: 0x2BBE4CC VA: 0x2BBE4CC Slot: 4
	public bool get_loading() { }

	// RVA: 0x2BBE588 Offset: 0x2BBE588 VA: 0x2BBE588
	public void SetScores(IScore[] scores) { }

	// RVA: 0x2BBE590 Offset: 0x2BBE590 VA: 0x2BBE590
	public void SetTitle(string title) { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFC70 Offset: 0xDDFC70 VA: 0xDDFC70
	// RVA: 0x2BBE598 Offset: 0x2BBE598 VA: 0x2BBE598 Slot: 5
	public string get_id() { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFC80 Offset: 0xDDFC80 VA: 0xDDFC80
	// RVA: 0x2BBE5A0 Offset: 0x2BBE5A0 VA: 0x2BBE5A0 Slot: 9
	public void set_id(string value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFC90 Offset: 0xDDFC90 VA: 0xDDFC90
	// RVA: 0x2BBE5A8 Offset: 0x2BBE5A8 VA: 0x2BBE5A8 Slot: 6
	public UserScope get_userScope() { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFCA0 Offset: 0xDDFCA0 VA: 0xDDFCA0
	// RVA: 0x2BBE5B0 Offset: 0x2BBE5B0 VA: 0x2BBE5B0 Slot: 10
	public void set_userScope(UserScope value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFCB0 Offset: 0xDDFCB0 VA: 0xDDFCB0
	// RVA: 0x2BBE5B8 Offset: 0x2BBE5B8 VA: 0x2BBE5B8 Slot: 7
	public Range get_range() { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFCC0 Offset: 0xDDFCC0 VA: 0xDDFCC0
	// RVA: 0x2BBE5C0 Offset: 0x2BBE5C0 VA: 0x2BBE5C0 Slot: 11
	public void set_range(Range value) { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFCD0 Offset: 0xDDFCD0 VA: 0xDDFCD0
	// RVA: 0x2BBE5C8 Offset: 0x2BBE5C8 VA: 0x2BBE5C8 Slot: 8
	public TimeScope get_timeScope() { }

	[CompilerGeneratedAttribute] // RVA: 0xDDFCE0 Offset: 0xDDFCE0 VA: 0xDDFCE0
	// RVA: 0x2BBE5D0 Offset: 0x2BBE5D0 VA: 0x2BBE5D0 Slot: 12
	public void set_timeScope(TimeScope value) { }
}

// Namespace: 
