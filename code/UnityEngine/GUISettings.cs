// namespace: UnityEngine
// kind: class
// source: dump.cs lines 288058-288107

public sealed class GUISettings // TypeDefIndex: 4496
{
	// Fields
	[SerializeField] // RVA: 0xDCAEE0 Offset: 0xDCAEE0 VA: 0xDCAEE0
	private bool m_DoubleClickSelectsWord; // 0x10
	[SerializeField] // RVA: 0xDCAEF0 Offset: 0xDCAEF0 VA: 0xDCAEF0
	private bool m_TripleClickSelectsLine; // 0x11
	[SerializeField] // RVA: 0xDCAF00 Offset: 0xDCAF00 VA: 0xDCAF00
	private Color m_CursorColor; // 0x14
	[SerializeField] // RVA: 0xDCAF10 Offset: 0xDCAF10 VA: 0xDCAF10
	private float m_CursorFlashSpeed; // 0x24
	[SerializeField] // RVA: 0xDCAF20 Offset: 0xDCAF20 VA: 0xDCAF20
	private Color m_SelectionColor; // 0x28

	// Properties
	public bool doubleClickSelectsWord { get; }
	public bool tripleClickSelectsLine { get; }
	public Color cursorColor { get; }
	public float cursorFlashSpeed { get; }
	public Color selectionColor { get; }

	// Methods

	// RVA: 0x26800E0 Offset: 0x26800E0 VA: 0x26800E0
	private static float Internal_GetCursorFlashSpeed() { }

	// RVA: 0x2673374 Offset: 0x2673374 VA: 0x2673374
	public bool get_doubleClickSelectsWord() { }

	// RVA: 0x267337C Offset: 0x267337C VA: 0x267337C
	public bool get_tripleClickSelectsLine() { }

	// RVA: 0x2680114 Offset: 0x2680114 VA: 0x2680114
	public Color get_cursorColor() { }

	// RVA: 0x2680120 Offset: 0x2680120 VA: 0x2680120
	public float get_cursorFlashSpeed() { }

	// RVA: 0x2680164 Offset: 0x2680164 VA: 0x2680164
	public Color get_selectionColor() { }

	// RVA: 0x2680170 Offset: 0x2680170 VA: 0x2680170
	public void .ctor() { }
}

// Namespace: UnityEngine
[ExecuteInEditMode] // RVA: 0xDCA5BC Offset: 0xDCA5BC VA: 0xDCA5BC
[RequiredByNativeCodeAttribute] // RVA: 0xDCA5BC Offset: 0xDCA5BC VA: 0xDCA5BC
[AssetFileNameExtensionAttribute] // RVA: 0xDCA5BC Offset: 0xDCA5BC VA: 0xDCA5BC
[Serializable]
