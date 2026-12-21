// namespace: (global)
// kind: class
// source: dump.cs lines 440735-440918

public class Console : UIBehaviour, IUpdateSelectedHandler, IEventSystemHandler // TypeDefIndex: 8399
{
	// Fields
	[SerializeField] // RVA: 0xE3D950 Offset: 0xE3D950 VA: 0xE3D950
	protected Image _cursor; // 0x18
	[SerializeField] // RVA: 0xE3D960 Offset: 0xE3D960 VA: 0xE3D960
	protected Text _consoleText; // 0x20
	[SerializeField] // RVA: 0xE3D970 Offset: 0xE3D970 VA: 0xE3D970
	protected bool _singleton; // 0x28
	[SerializeField] // RVA: 0xE3D980 Offset: 0xE3D980 VA: 0xE3D980
	private float _blinkRate; // 0x2C
	[SerializeField] // RVA: 0xE3D990 Offset: 0xE3D990 VA: 0xE3D990
	private bool _useEscapeChar; // 0x30
	[SerializeField] // RVA: 0xE3D9A0 Offset: 0xE3D9A0 VA: 0xE3D9A0
	private char _escapeChar; // 0x32
	[SerializeField] // RVA: 0xE3D9B0 Offset: 0xE3D9B0 VA: 0xE3D9B0
	private bool _allowInput; // 0x34
	[SerializeField] // RVA: 0xE3D9C0 Offset: 0xE3D9C0 VA: 0xE3D9C0
	private bool _isPasswordLine; // 0x35
	[SerializeField] // RVA: 0xE3D9D0 Offset: 0xE3D9D0 VA: 0xE3D9D0
	private bool _usePasswordChar; // 0x36
	[SerializeField] // RVA: 0xE3D9E0 Offset: 0xE3D9E0 VA: 0xE3D9E0
	private char _passwordChar; // 0x38
	protected string _text; // 0x40
	protected float _blinkStartTime; // 0x48
	protected int _index; // 0x4C
	protected bool _shouldUpdate; // 0x50
	private static Console _instance; // 0x0
	protected Event _event; // 0x58
	protected TextGenerator _textGenerator; // 0x60
	protected Queue<ReadCallback> _readCallbackQueue; // 0x68
	protected Queue<ReadlineCallback> _readlineCallbackQueue; // 0x70
	protected List<ConsoleCommand> _commands; // 0x78

	// Properties
	public static Console instance { get; set; }
	public bool allowInput { get; set; }
	public bool isPasswordLine { get; set; }
	public bool usePasswordChar { get; set; }
	public char passwordChar { get; set; }
	public char escapeChar { get; set; }
	public bool useEscapeChar { get; set; }
	public float blinkRate { get; set; }

	// Methods

	// RVA: 0x11FA358 Offset: 0x11FA358 VA: 0x11FA358
	public static Console get_instance() { }

	// RVA: 0x11FA3A8 Offset: 0x11FA3A8 VA: 0x11FA3A8
	public static void set_instance(Console value) { }

	// RVA: 0x11FA3FC Offset: 0x11FA3FC VA: 0x11FA3FC
	public bool get_allowInput() { }

	// RVA: 0x11FA404 Offset: 0x11FA404 VA: 0x11FA404
	public void set_allowInput(bool value) { }

	// RVA: 0x11FA410 Offset: 0x11FA410 VA: 0x11FA410
	public bool get_isPasswordLine() { }

	// RVA: 0x11FA418 Offset: 0x11FA418 VA: 0x11FA418
	public void set_isPasswordLine(bool value) { }

	// RVA: 0x11FA424 Offset: 0x11FA424 VA: 0x11FA424
	public bool get_usePasswordChar() { }

	// RVA: 0x11FA42C Offset: 0x11FA42C VA: 0x11FA42C
	public void set_usePasswordChar(bool value) { }

	// RVA: 0x11FA438 Offset: 0x11FA438 VA: 0x11FA438
	public char get_passwordChar() { }

	// RVA: 0x11FA440 Offset: 0x11FA440 VA: 0x11FA440
	public void set_passwordChar(char value) { }

	// RVA: 0x11FA448 Offset: 0x11FA448 VA: 0x11FA448
	public char get_escapeChar() { }

	// RVA: 0x11FA450 Offset: 0x11FA450 VA: 0x11FA450
	public void set_escapeChar(char value) { }

	// RVA: 0x11FA458 Offset: 0x11FA458 VA: 0x11FA458
	public bool get_useEscapeChar() { }

	// RVA: 0x11FA460 Offset: 0x11FA460 VA: 0x11FA460
	public void set_useEscapeChar(bool value) { }

	// RVA: 0x11FA46C Offset: 0x11FA46C VA: 0x11FA46C
	public float get_blinkRate() { }

	// RVA: 0x11FA474 Offset: 0x11FA474 VA: 0x11FA474
	public void set_blinkRate(float value) { }

	// RVA: 0x11FA47C Offset: 0x11FA47C VA: 0x11FA47C Slot: 4
	protected override void Awake() { }

	// RVA: 0x11FA568 Offset: 0x11FA568 VA: 0x11FA568 Slot: 6
	protected override void Start() { }

	// RVA: 0x11FA66C Offset: 0x11FA66C VA: 0x11FA66C Slot: 18
	protected virtual void OnEable() { }

	// RVA: 0x11FA6A8 Offset: 0x11FA6A8 VA: 0x11FA6A8 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x11FA6C8 Offset: 0x11FA6C8 VA: 0x11FA6C8 Slot: 19
	protected virtual void LateUpdate() { }

	// RVA: 0x11FAED0 Offset: 0x11FAED0 VA: 0x11FAED0 Slot: 20
	protected virtual string GetInputLine() { }

	// RVA: 0x11FAF98 Offset: 0x11FAF98 VA: 0x11FAF98 Slot: 21
	protected virtual string GetLastLine() { }

	// RVA: 0x11FB090 Offset: 0x11FB090 VA: 0x11FB090 Slot: 17
	public void OnUpdateSelected(BaseEventData eventData) { }

	// RVA: 0x11FB0C0 Offset: 0x11FB0C0 VA: 0x11FB0C0 Slot: 22
	protected virtual void UpdateTextgen() { }

	// RVA: 0x11FB1C8 Offset: 0x11FB1C8 VA: 0x11FB1C8 Slot: 23
	protected virtual void UpdateCursor() { }

	// RVA: 0x11FB584 Offset: 0x11FB584 VA: 0x11FB584 Slot: 24
	protected virtual void UpdateSize() { }

	// RVA: 0x11FB964 Offset: 0x11FB964 VA: 0x11FB964 Slot: 25
	public virtual void Write(string output) { }

	// RVA: 0x11FBA34 Offset: 0x11FBA34 VA: 0x11FBA34 Slot: 26
	public virtual void Write(string output, Color color) { }

	// RVA: 0x11FBD58 Offset: 0x11FBD58 VA: 0x11FBD58 Slot: 27
	public virtual void WriteLine(string output) { }

	// RVA: 0x11FBE64 Offset: 0x11FBE64 VA: 0x11FBE64 Slot: 28
	public virtual void WriteLine(string output, Color color) { }

	// RVA: 0x11FC188 Offset: 0x11FC188 VA: 0x11FC188 Slot: 29
	public virtual void SetTextColor(Color color) { }

	// RVA: 0x11FC204 Offset: 0x11FC204 VA: 0x11FC204 Slot: 30
	public virtual void SetBackgroundColor(Color color) { }

	// RVA: 0x11FC29C Offset: 0x11FC29C VA: 0x11FC29C Slot: 31
	public virtual void Read(ReadCallback d) { }

	// RVA: 0x11FC304 Offset: 0x11FC304 VA: 0x11FC304 Slot: 32
	public virtual void ReadLine(ReadlineCallback d) { }

	// RVA: 0x11FC36C Offset: 0x11FC36C VA: 0x11FC36C Slot: 33
	public virtual void ProcessCommand(string cmd) { }

	// RVA: 0x11FC58C Offset: 0x11FC58C VA: 0x11FC58C Slot: 34
	public virtual void ClearConsole() { }

	// RVA: 0x11FC6C8 Offset: 0x11FC6C8 VA: 0x11FC6C8 Slot: 35
	protected virtual void ClearConsole(string[] args) { }

	// RVA: 0x11F23C4 Offset: 0x11F23C4 VA: 0x11F23C4
	public bool RegisterCommand(ConsoleCommand cmd) { }

	// RVA: 0x11FC6E0 Offset: 0x11FC6E0 VA: 0x11FC6E0
	public bool UnRegisterCommand(ConsoleCommand cmd) { }

	// RVA: 0x11FC748 Offset: 0x11FC748 VA: 0x11FC748
	public bool UnregisterCommandByName(string cmd) { }

	// RVA: 0x11FC82C Offset: 0x11FC82C VA: 0x11FC82C
	public void DisplayCommands() { }

	// RVA: 0x11FC960 Offset: 0x11FC960 VA: 0x11FC960 Slot: 36
	protected virtual void DisplayCommands(string[] arags) { }

	// RVA: 0x11FC964 Offset: 0x11FC964 VA: 0x11FC964 Slot: 37
	protected virtual void InitalizeCommands() { }

	// RVA: 0x11FCB5C Offset: 0x11FCB5C VA: 0x11FCB5C
	public void .ctor() { }
}

// Namespace: 
[CompilerGeneratedAttribute] // RVA: 0xE39198 Offset: 0xE39198 VA: 0xE39198
