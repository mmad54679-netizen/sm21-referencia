// namespace: UnityEngine
// kind: class
// source: dump.cs lines 287162-287331

public sealed class Event // TypeDefIndex: 4482
{
	// Fields
	internal IntPtr m_Ptr; // 0x10
	private static Event s_Current; // 0x0
	private static Event s_MasterEvent; // 0x8

	// Properties
	[NativePropertyAttribute] // RVA: 0xDCC724 Offset: 0xDCC724 VA: 0xDCC724
	public EventType rawType { get; }
	[NativePropertyAttribute] // RVA: 0xDCC764 Offset: 0xDCC764 VA: 0xDCC764
	public Vector2 mousePosition { get; }
	[NativePropertyAttribute] // RVA: 0xDCC7A4 Offset: 0xDCC7A4 VA: 0xDCC7A4
	public Vector2 delta { get; }
	[NativePropertyAttribute] // RVA: 0xDCC7E4 Offset: 0xDCC7E4 VA: 0xDCC7E4
	public PointerType pointerType { get; }
	[NativePropertyAttribute] // RVA: 0xDCC824 Offset: 0xDCC824 VA: 0xDCC824
	public EventModifiers modifiers { get; set; }
	[NativePropertyAttribute] // RVA: 0xDCC864 Offset: 0xDCC864 VA: 0xDCC864
	public int clickCount { get; }
	[NativePropertyAttribute] // RVA: 0xDCC8A4 Offset: 0xDCC8A4 VA: 0xDCC8A4
	public char character { get; set; }
	[NativePropertyAttribute] // RVA: 0xDCC8E4 Offset: 0xDCC8E4 VA: 0xDCC8E4
	public KeyCode keyCode { get; set; }
	[NativePropertyAttribute] // RVA: 0xDCC924 Offset: 0xDCC924 VA: 0xDCC924
	public int displayIndex { set; }
	public EventType type { get; set; }
	public string commandName { get; }
	public bool shift { get; }
	public bool control { get; }
	public bool alt { get; }
	public bool command { get; }
	public static Event current { get; }
	public bool isKey { get; }
	public bool isMouse { get; }
	internal bool isDirectManipulationDevice { get; }

	// Methods

	// RVA: 0x266CB30 Offset: 0x266CB30 VA: 0x266CB30
	public EventType get_rawType() { }

	// RVA: 0x266CB70 Offset: 0x266CB70 VA: 0x266CB70
	public Vector2 get_mousePosition() { }

	// RVA: 0x266CC18 Offset: 0x266CC18 VA: 0x266CC18
	public Vector2 get_delta() { }

	// RVA: 0x266CCC0 Offset: 0x266CCC0 VA: 0x266CCC0
	public PointerType get_pointerType() { }

	// RVA: 0x266CD00 Offset: 0x266CD00 VA: 0x266CD00
	public EventModifiers get_modifiers() { }

	// RVA: 0x266CD40 Offset: 0x266CD40 VA: 0x266CD40
	public void set_modifiers(EventModifiers value) { }

	// RVA: 0x266CD90 Offset: 0x266CD90 VA: 0x266CD90
	public int get_clickCount() { }

	// RVA: 0x266CDD0 Offset: 0x266CDD0 VA: 0x266CDD0
	public char get_character() { }

	// RVA: 0x266CE10 Offset: 0x266CE10 VA: 0x266CE10
	public void set_character(char value) { }

	// RVA: 0x266CE60 Offset: 0x266CE60 VA: 0x266CE60
	public KeyCode get_keyCode() { }

	// RVA: 0x266CEA0 Offset: 0x266CEA0 VA: 0x266CEA0
	public void set_keyCode(KeyCode value) { }

	// RVA: 0x266CEF0 Offset: 0x266CEF0 VA: 0x266CEF0
	public void set_displayIndex(int value) { }

	[FreeFunctionAttribute] // RVA: 0xDCB49C Offset: 0xDCB49C VA: 0xDCB49C
	// RVA: 0x266CF40 Offset: 0x266CF40 VA: 0x266CF40
	public EventType get_type() { }

	[FreeFunctionAttribute] // RVA: 0xDCB4E0 Offset: 0xDCB4E0 VA: 0xDCB4E0
	// RVA: 0x266CF80 Offset: 0x266CF80 VA: 0x266CF80
	public void set_type(EventType value) { }

	[FreeFunctionAttribute] // RVA: 0xDCB524 Offset: 0xDCB524 VA: 0xDCB524
	// RVA: 0x266CFD0 Offset: 0x266CFD0 VA: 0x266CFD0
	public string get_commandName() { }

	[NativeMethodAttribute] // RVA: 0xDCB568 Offset: 0xDCB568 VA: 0xDCB568
	// RVA: 0x266D010 Offset: 0x266D010 VA: 0x266D010
	private void Internal_Use() { }

	[FreeFunctionAttribute] // RVA: 0xDCB5A0 Offset: 0xDCB5A0 VA: 0xDCB5A0
	// RVA: 0x266D050 Offset: 0x266D050 VA: 0x266D050
	private static IntPtr Internal_Create(int displayIndex) { }

	[FreeFunctionAttribute] // RVA: 0xDCB5E4 Offset: 0xDCB5E4 VA: 0xDCB5E4
	// RVA: 0x266D090 Offset: 0x266D090 VA: 0x266D090
	private static void Internal_Destroy(IntPtr ptr) { }

	[FreeFunctionAttribute] // RVA: 0xDCB628 Offset: 0xDCB628 VA: 0xDCB628
	// RVA: 0x266D0D0 Offset: 0x266D0D0 VA: 0x266D0D0
	public EventType GetTypeForControl(int controlID) { }

	// RVA: 0x266D120 Offset: 0x266D120 VA: 0x266D120
	public static bool PopEvent(Event outEvent) { }

	// RVA: 0x266D160 Offset: 0x266D160 VA: 0x266D160
	private static void Internal_SetNativeEvent(IntPtr ptr) { }

	[RequiredByNativeCodeAttribute] // RVA: 0xDCB66C Offset: 0xDCB66C VA: 0xDCB66C
	// RVA: 0x266D1A0 Offset: 0x266D1A0 VA: 0x266D1A0
	internal static void Internal_MakeMasterEventCurrent(int displayIndex) { }

	// RVA: 0x266D2FC Offset: 0x266D2FC VA: 0x266D2FC
	public void .ctor() { }

	// RVA: 0x266D2A0 Offset: 0x266D2A0 VA: 0x266D2A0
	public void .ctor(int displayIndex) { }

	// RVA: 0x266D34C Offset: 0x266D34C VA: 0x266D34C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x266D428 Offset: 0x266D428 VA: 0x266D428
	public bool get_shift() { }

	// RVA: 0x266D470 Offset: 0x266D470 VA: 0x266D470
	public bool get_control() { }

	// RVA: 0x266D4B8 Offset: 0x266D4B8 VA: 0x266D4B8
	public bool get_alt() { }

	// RVA: 0x266D500 Offset: 0x266D500 VA: 0x266D500
	public bool get_command() { }

	// RVA: 0x266D548 Offset: 0x266D548 VA: 0x266D548
	public static Event get_current() { }

	// RVA: 0x266D598 Offset: 0x266D598 VA: 0x266D598
	public bool get_isKey() { }

	// RVA: 0x266D5E8 Offset: 0x266D5E8 VA: 0x266D5E8
	public bool get_isMouse() { }

	[VisibleToOtherModulesAttribute] // RVA: 0xDCB67C Offset: 0xDCB67C VA: 0xDCB67C
	// RVA: 0x266D650 Offset: 0x266D650 VA: 0x266D650
	internal bool get_isDirectManipulationDevice() { }

	// RVA: 0x266D6D0 Offset: 0x266D6D0 VA: 0x266D6D0
	public static Event KeyboardEvent(string key) { }

	// RVA: 0x266F028 Offset: 0x266F028 VA: 0x266F028 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x266F114 Offset: 0x266F114 VA: 0x266F114 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x266F390 Offset: 0x266F390 VA: 0x266F390 Slot: 3
	public override string ToString() { }

	// RVA: 0x266FB74 Offset: 0x266FB74 VA: 0x266FB74
	public void Use() { }

	// RVA: 0x266CBC8 Offset: 0x266CBC8 VA: 0x266CBC8
	private void get_mousePosition_Injected(out Vector2 ret) { }

	// RVA: 0x266CC70 Offset: 0x266CC70 VA: 0x266CC70
	private void get_delta_Injected(out Vector2 ret) { }
}

// Namespace: UnityEngine
