// namespace: System
// kind: class
// source: dump.cs lines 57403-57561

internal class TermInfoDriver : IConsoleDriver // TypeDefIndex: 393
{
	// Fields
	private static int* native_terminal_size; // 0x0
	private static int terminal_size; // 0x8
	private static readonly string[] locations; // 0x10
	private TermInfoReader reader; // 0x10
	private int cursorLeft; // 0x18
	private int cursorTop; // 0x1C
	private string title; // 0x20
	private string titleFormat; // 0x28
	private bool cursorVisible; // 0x30
	private string csrVisible; // 0x38
	private string csrInvisible; // 0x40
	private string clear; // 0x48
	private string bell; // 0x50
	private string term; // 0x58
	private StreamReader stdin; // 0x60
	private CStreamWriter stdout; // 0x68
	private int windowWidth; // 0x70
	private int windowHeight; // 0x74
	private int bufferHeight; // 0x78
	private int bufferWidth; // 0x7C
	private char[] buffer; // 0x80
	private int readpos; // 0x88
	private int writepos; // 0x8C
	private string keypadXmit; // 0x90
	private string keypadLocal; // 0x98
	private bool inited; // 0xA0
	private object initLock; // 0xA8
	private bool initKeys; // 0xB0
	private string origPair; // 0xB8
	private string origColors; // 0xC0
	private string cursorAddress; // 0xC8
	private ConsoleColor fgcolor; // 0xD0
	private string setfgcolor; // 0xD8
	private string setbgcolor; // 0xE0
	private int maxColors; // 0xE8
	private bool noGetPosition; // 0xEC
	private Hashtable keymap; // 0xF0
	private ByteMatcher rootmap; // 0xF8
	private int rl_startx; // 0x100
	private int rl_starty; // 0x104
	private byte[] control_characters; // 0x108
	private static readonly int[] _consoleColorToAnsiCode; // 0x18
	private char[] echobuf; // 0x110
	private int echon; // 0x118

	// Properties
	public bool Initialized { get; }
	public int WindowHeight { get; }
	public int WindowWidth { get; }

	// Methods

	// RVA: 0x20865F0 Offset: 0x20865F0 VA: 0x20865F0
	private static string TryTermInfoDir(string dir, string term) { }

	// RVA: 0x2086734 Offset: 0x2086734 VA: 0x2086734
	private static string SearchTerminfo(string term) { }

	// RVA: 0x20868B0 Offset: 0x20868B0 VA: 0x20868B0
	private void WriteConsole(string str) { }

	// RVA: 0x20868D4 Offset: 0x20868D4 VA: 0x20868D4
	public void .ctor(string term) { }

	// RVA: 0x2086C38 Offset: 0x2086C38 VA: 0x2086C38 Slot: 5
	public bool get_Initialized() { }

	// RVA: 0x2086C40 Offset: 0x2086C40 VA: 0x2086C40 Slot: 6
	public void Init() { }

	// RVA: 0x20875C0 Offset: 0x20875C0 VA: 0x20875C0
	private void IncrementX() { }

	// RVA: 0x20876A0 Offset: 0x20876A0 VA: 0x20876A0
	public void WriteSpecialKey(ConsoleKeyInfo key) { }

	// RVA: 0x2087978 Offset: 0x2087978 VA: 0x2087978
	public void WriteSpecialKey(char c) { }

	// RVA: 0x2087B30 Offset: 0x2087B30 VA: 0x2087B30
	public bool IsSpecialKey(ConsoleKeyInfo key) { }

	// RVA: 0x2087BB8 Offset: 0x2087BB8 VA: 0x2087BB8
	public bool IsSpecialKey(char c) { }

	// RVA: 0x2087310 Offset: 0x2087310 VA: 0x2087310
	private void GetCursorPosition() { }

	// RVA: 0x2087CFC Offset: 0x2087CFC VA: 0x2087CFC
	private void CheckWindowDimensions() { }

	// RVA: 0x2087668 Offset: 0x2087668 VA: 0x2087668 Slot: 7
	public int get_WindowHeight() { }

	// RVA: 0x2087630 Offset: 0x2087630 VA: 0x2087630 Slot: 8
	public int get_WindowWidth() { }

	// RVA: 0x2087BEC Offset: 0x2087BEC VA: 0x2087BEC
	private void AddToBuffer(int b) { }

	// RVA: 0x2087E64 Offset: 0x2087E64 VA: 0x2087E64
	private void AdjustBuffer() { }

	// RVA: 0x20879AC Offset: 0x20879AC VA: 0x20879AC
	private ConsoleKeyInfo CreateKeyInfoFromInt(int n, bool alt) { }

	// RVA: 0x2087E78 Offset: 0x2087E78 VA: 0x2087E78
	private object GetKeyFromBuffer(bool cooked) { }

	// RVA: 0x2088164 Offset: 0x2088164 VA: 0x2088164
	private ConsoleKeyInfo ReadKeyInternal(out bool fresh) { }

	// RVA: 0x208849C Offset: 0x208849C VA: 0x208849C
	private bool InputPending() { }

	// RVA: 0x20884CC Offset: 0x20884CC VA: 0x20884CC
	private void QueueEcho(char c) { }

	// RVA: 0x20885C4 Offset: 0x20885C4 VA: 0x20885C4
	private void Echo(ConsoleKeyInfo key) { }

	// RVA: 0x2088628 Offset: 0x2088628 VA: 0x2088628
	private void EchoFlush() { }

	// RVA: 0x2088668 Offset: 0x2088668 VA: 0x2088668
	public int Read([In] [Out] char[] dest, int index, int count) { }

	// RVA: 0x208898C Offset: 0x208898C VA: 0x208898C Slot: 4
	public ConsoleKeyInfo ReadKey(bool intercept) { }

	// RVA: 0x20889F4 Offset: 0x20889F4 VA: 0x20889F4 Slot: 9
	public string ReadLine() { }

	// RVA: 0x2088BE4 Offset: 0x2088BE4 VA: 0x2088BE4
	public string ReadToEnd() { }

	// RVA: 0x20889FC Offset: 0x20889FC VA: 0x20889FC
	private string ReadUntilConditionInternal(bool haltOnNewLine) { }

	// RVA: 0x20877C8 Offset: 0x20877C8 VA: 0x20877C8 Slot: 10
	public void SetCursorPosition(int left, int top) { }

	// RVA: 0x2088BEC Offset: 0x2088BEC VA: 0x2088BEC
	private void CreateKeyMap() { }

	// RVA: 0x2088338 Offset: 0x2088338 VA: 0x2088338
	private void InitKeys() { }

	// RVA: 0x208AA74 Offset: 0x208AA74 VA: 0x208AA74
	private void AddStringMapping(TermInfoStrings s) { }

	// RVA: 0x208AACC Offset: 0x208AACC VA: 0x208AACC
	private static void .cctor() { }
}

// Namespace: System
