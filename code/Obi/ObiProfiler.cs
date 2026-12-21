// namespace: Obi
// kind: class
// source: dump.cs lines 412990-413050

public class ObiProfiler : MonoBehaviour // TypeDefIndex: 7648
{
	// Fields
	[HeaderAttribute] // RVA: 0xE27CD4 Offset: 0xE27CD4 VA: 0xE27CD4
	public GUISkin skin; // 0x18
	public Color threadColor; // 0x20
	public Color taskColor; // 0x30
	public Color parallelTaskColor; // 0x40
	public Color renderTaskColor; // 0x50
	public Color defaultTaskColor; // 0x60
	[HeaderAttribute] // RVA: 0xE27D0C Offset: 0xE27D0C VA: 0xE27D0C
	public bool showPercentages; // 0x70
	public int profileThrottle; // 0x74
	private Oni.ProfileInfo[] info; // 0x78
	private double frameStart; // 0x80
	private double frameEnd; // 0x88
	private int frameCounter; // 0x90
	private int yPos; // 0x94
	private bool profiling; // 0x98
	private float zoom; // 0x9C
	private Vector2 scrollPosition; // 0xA0
	private static ObiProfiler _instance; // 0x0

	// Methods

	// RVA: 0x1C7C004 Offset: 0x1C7C004 VA: 0x1C7C004
	private void Awake() { }

	// RVA: 0x1C7C108 Offset: 0x1C7C108 VA: 0x1C7C108
	public void OnDestroy() { }

	// RVA: 0x1C7C10C Offset: 0x1C7C10C VA: 0x1C7C10C
	private void OnEnable() { }

	// RVA: 0x1C7C110 Offset: 0x1C7C110 VA: 0x1C7C110
	private void OnDisable() { }

	// RVA: 0x1C7C114 Offset: 0x1C7C114 VA: 0x1C7C114
	public static void EnableProfiler() { }

	// RVA: 0x1C7C118 Offset: 0x1C7C118 VA: 0x1C7C118
	public static void DisableProfiler() { }

	// RVA: 0x1C7C11C Offset: 0x1C7C11C VA: 0x1C7C11C
	public static void BeginSample(string name, byte type) { }

	// RVA: 0x1C7C120 Offset: 0x1C7C120 VA: 0x1C7C120
	public static void EndSample() { }

	// RVA: 0x1C7C124 Offset: 0x1C7C124 VA: 0x1C7C124
	private void UpdateProfilerInfo() { }

	// RVA: 0x1C7C128 Offset: 0x1C7C128 VA: 0x1C7C128
	public void OnGUI() { }

	// RVA: 0x1C7C12C Offset: 0x1C7C12C VA: 0x1C7C12C
	public void .ctor() { }
}

// Namespace: Obi
[ExecuteInEditMode] // RVA: 0xE26438 Offset: 0xE26438 VA: 0xE26438
