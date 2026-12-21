// namespace: (global)
// kind: class
// source: dump.cs lines 441741-441920

public class Window : UIBehaviour, IPointerDownHandler, IEventSystemHandler // TypeDefIndex: 8425
{
	// Fields
	[SerializeField] // RVA: 0xE3DBE0 Offset: 0xE3DBE0 VA: 0xE3DBE0
	private bool _dragable; // 0x18
	[SerializeField] // RVA: 0xE3DBF0 Offset: 0xE3DBF0 VA: 0xE3DBF0
	private bool _resizable; // 0x19
	[SerializeField] // RVA: 0xE3DC00 Offset: 0xE3DC00 VA: 0xE3DC00
	private float _borderSize; // 0x1C
	[SerializeField] // RVA: 0xE3DC10 Offset: 0xE3DC10 VA: 0xE3DC10
	private float _cornerRisizeArea; // 0x20
	[SerializeField] // RVA: 0xE3DC20 Offset: 0xE3DC20 VA: 0xE3DC20
	private Vector2 _minSize; // 0x24
	[SerializeField] // RVA: 0xE3DC30 Offset: 0xE3DC30 VA: 0xE3DC30
	private Vector2 _maxSize; // 0x2C
	[SerializeField] // RVA: 0xE3DC40 Offset: 0xE3DC40 VA: 0xE3DC40
	private Button _closeButton; // 0x38
	[SerializeField] // RVA: 0xE3DC50 Offset: 0xE3DC50 VA: 0xE3DC50
	private WindowHeader _header; // 0x40
	[SerializeField] // RVA: 0xE3DC60 Offset: 0xE3DC60 VA: 0xE3DC60
	private UnityEvent _onWindowOpened; // 0x48
	[SerializeField] // RVA: 0xE3DC70 Offset: 0xE3DC70 VA: 0xE3DC70
	private UnityEvent _onWindowClosed; // 0x50
	[SerializeField] // RVA: 0xE3DC80 Offset: 0xE3DC80 VA: 0xE3DC80
	private UnityEvent _onWindowFocused; // 0x58
	[SerializeField] // RVA: 0xE3DC90 Offset: 0xE3DC90 VA: 0xE3DC90
	private UnityEvent _onWindowUnfocused; // 0x60
	[SerializeField] // RVA: 0xE3DCA0 Offset: 0xE3DCA0 VA: 0xE3DCA0
	private UnityEvent _onWindowDragged; // 0x68
	[SerializeField] // RVA: 0xE3DCB0 Offset: 0xE3DCB0 VA: 0xE3DCB0
	private UnityEvent _onWindowResized; // 0x70
	protected static Window _currentFocusedWindow; // 0x0

	// Properties
	public static Window currentFocusedWindow { get; set; }
	public bool isWindowFocused { get; }
	public Vector2 minSize { get; set; }
	public Vector2 maxSize { get; set; }
	public UnityEvent onWindowClosed { get; set; }
	public UnityEvent onWindowOpened { get; set; }
	public bool dragable { get; set; }
	public bool resizable { get; set; }
	public UnityEvent onWindowFocused { get; set; }
	public UnityEvent onWindowUnfocused { get; set; }
	public UnityEvent onWindowDragged { get; set; }
	public UnityEvent onWindowResized { get; set; }
	public float borderSize { get; set; }
	public float cornerRisizeArea { get; set; }

	// Methods

	// RVA: 0x158DC58 Offset: 0x158DC58 VA: 0x158DC58
	public static Window get_currentFocusedWindow() { }

	// RVA: 0x158DCA8 Offset: 0x158DCA8 VA: 0x158DCA8
	protected static void set_currentFocusedWindow(Window value) { }

	// RVA: 0x158DD68 Offset: 0x158DD68 VA: 0x158DD68
	public bool get_isWindowFocused() { }

	// RVA: 0x158DDE8 Offset: 0x158DDE8 VA: 0x158DDE8
	public Vector2 get_minSize() { }

	// RVA: 0x158DDF0 Offset: 0x158DDF0 VA: 0x158DDF0
	public void set_minSize(Vector2 value) { }

	// RVA: 0x158DDF8 Offset: 0x158DDF8 VA: 0x158DDF8
	public Vector2 get_maxSize() { }

	// RVA: 0x158DE00 Offset: 0x158DE00 VA: 0x158DE00
	public void set_maxSize(Vector2 value) { }

	// RVA: 0x158DE08 Offset: 0x158DE08 VA: 0x158DE08
	public UnityEvent get_onWindowClosed() { }

	// RVA: 0x158DE10 Offset: 0x158DE10 VA: 0x158DE10
	public void set_onWindowClosed(UnityEvent value) { }

	// RVA: 0x158DE18 Offset: 0x158DE18 VA: 0x158DE18
	public UnityEvent get_onWindowOpened() { }

	// RVA: 0x158DE20 Offset: 0x158DE20 VA: 0x158DE20
	public void set_onWindowOpened(UnityEvent value) { }

	// RVA: 0x158DE28 Offset: 0x158DE28 VA: 0x158DE28
	public bool get_dragable() { }

	// RVA: 0x158DE30 Offset: 0x158DE30 VA: 0x158DE30
	public void set_dragable(bool value) { }

	// RVA: 0x158DE3C Offset: 0x158DE3C VA: 0x158DE3C
	public bool get_resizable() { }

	// RVA: 0x158DE44 Offset: 0x158DE44 VA: 0x158DE44
	public void set_resizable(bool value) { }

	// RVA: 0x158DE50 Offset: 0x158DE50 VA: 0x158DE50
	public UnityEvent get_onWindowFocused() { }

	// RVA: 0x158DE58 Offset: 0x158DE58 VA: 0x158DE58
	public void set_onWindowFocused(UnityEvent value) { }

	// RVA: 0x158DE60 Offset: 0x158DE60 VA: 0x158DE60
	public UnityEvent get_onWindowUnfocused() { }

	// RVA: 0x158DE68 Offset: 0x158DE68 VA: 0x158DE68
	public void set_onWindowUnfocused(UnityEvent value) { }

	// RVA: 0x158DE70 Offset: 0x158DE70 VA: 0x158DE70
	public UnityEvent get_onWindowDragged() { }

	// RVA: 0x158DE78 Offset: 0x158DE78 VA: 0x158DE78
	public void set_onWindowDragged(UnityEvent value) { }

	// RVA: 0x158DE80 Offset: 0x158DE80 VA: 0x158DE80
	public UnityEvent get_onWindowResized() { }

	// RVA: 0x158DE88 Offset: 0x158DE88 VA: 0x158DE88
	public void set_onWindowResized(UnityEvent value) { }

	// RVA: 0x158DE90 Offset: 0x158DE90 VA: 0x158DE90
	public float get_borderSize() { }

	// RVA: 0x158DE98 Offset: 0x158DE98 VA: 0x158DE98
	public void set_borderSize(float value) { }

	// RVA: 0x158DEA0 Offset: 0x158DEA0 VA: 0x158DEA0
	public float get_cornerRisizeArea() { }

	// RVA: 0x158DEA8 Offset: 0x158DEA8 VA: 0x158DEA8
	public void set_cornerRisizeArea(float value) { }

	// RVA: 0x158DEB0 Offset: 0x158DEB0 VA: 0x158DEB0 Slot: 4
	protected override void Awake() { }

	// RVA: 0x158DF44 Offset: 0x158DF44 VA: 0x158DF44 Slot: 18
	protected virtual void Update() { }

	// RVA: 0x158E194 Offset: 0x158E194 VA: 0x158E194 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x158E1B0 Offset: 0x158E1B0 VA: 0x158E1B0 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x158E1CC Offset: 0x158E1CC VA: 0x158E1CC Slot: 19
	public virtual void OpenWindow() { }

	// RVA: 0x158E1E0 Offset: 0x158E1E0 VA: 0x158E1E0 Slot: 20
	public virtual void OpenWindow(bool focusOnOpen) { }

	// RVA: 0x158E2A0 Offset: 0x158E2A0 VA: 0x158E2A0 Slot: 21
	public virtual void CloseWindow() { }

	// RVA: 0x158E384 Offset: 0x158E384 VA: 0x158E384 Slot: 22
	public virtual void MoveWindow(Vector2 pos) { }

	// RVA: 0x158E3DC Offset: 0x158E3DC VA: 0x158E3DC Slot: 23
	public virtual void MoveWindow(Vector3 pos) { }

	// RVA: 0x158E474 Offset: 0x158E474 VA: 0x158E474 Slot: 24
	public virtual void ResizeWindow(Vector2 size, Direction sizedirection) { }

	// RVA: 0x158EB88 Offset: 0x158EB88 VA: 0x158EB88 Slot: 25
	public virtual void SetFocus() { }

	// RVA: 0x158EC70 Offset: 0x158EC70 VA: 0x158EC70 Slot: 26
	public virtual void UnFocus() { }

	// RVA: 0x158ED48 Offset: 0x158ED48 VA: 0x158ED48 Slot: 27
	public virtual void OnPointerDown(PointerEventData eventData) { }

	// RVA: 0x158EDEC Offset: 0x158EDEC VA: 0x158EDEC
	public void .ctor() { }

	[CompilerGeneratedAttribute] // RVA: 0xE4C4D8 Offset: 0xE4C4D8 VA: 0xE4C4D8
	// RVA: 0x158EE6C Offset: 0x158EE6C VA: 0x158EE6C
	private void <Awake>b__56_0() { }
}

// Namespace: 
