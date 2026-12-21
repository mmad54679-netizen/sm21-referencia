// namespace: UnityEngine
// kind: class
// source: dump.cs lines 284862-284990

public sealed class TextGenerator : IDisposable // TypeDefIndex: 4409
{
	// Fields
	internal IntPtr m_Ptr; // 0x10
	private string m_LastString; // 0x18
	private TextGenerationSettings m_LastSettings; // 0x20
	private bool m_HasGenerated; // 0x80
	private TextGenerationError m_LastValid; // 0x84
	private readonly List<UIVertex> m_Verts; // 0x88
	private readonly List<UICharInfo> m_Characters; // 0x90
	private readonly List<UILineInfo> m_Lines; // 0x98
	private bool m_CachedVerts; // 0xA0
	private bool m_CachedCharacters; // 0xA1
	private bool m_CachedLines; // 0xA2

	// Properties
	public int characterCountVisible { get; }
	public IList<UIVertex> verts { get; }
	public IList<UICharInfo> characters { get; }
	public IList<UILineInfo> lines { get; }
	public Rect rectExtents { get; }
	public int characterCount { get; }
	public int lineCount { get; }

	// Methods

	// RVA: 0x2BC05D4 Offset: 0x2BC05D4 VA: 0x2BC05D4
	public void .ctor() { }

	// RVA: 0x2BC05DC Offset: 0x2BC05DC VA: 0x2BC05DC
	public void .ctor(int initialCapacity) { }

	// RVA: 0x2BC0718 Offset: 0x2BC0718 VA: 0x2BC0718 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x2BC0808 Offset: 0x2BC0808 VA: 0x2BC0808 Slot: 4
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2BC08D4 Offset: 0x2BC08D4 VA: 0x2BC08D4
	public int get_characterCountVisible() { }

	// RVA: 0x2BC095C Offset: 0x2BC095C VA: 0x2BC095C
	private TextGenerationSettings ValidatedSettings(TextGenerationSettings settings) { }

	// RVA: 0x2BC0C24 Offset: 0x2BC0C24 VA: 0x2BC0C24
	public void Invalidate() { }

	// RVA: 0x2BC0C2C Offset: 0x2BC0C2C VA: 0x2BC0C2C
	public void GetCharacters(List<UICharInfo> characters) { }

	// RVA: 0x2BC0CCC Offset: 0x2BC0CCC VA: 0x2BC0CCC
	public void GetLines(List<UILineInfo> lines) { }

	// RVA: 0x2BC0D6C Offset: 0x2BC0D6C VA: 0x2BC0D6C
	public void GetVertices(List<UIVertex> vertices) { }

	// RVA: 0x2BC0E0C Offset: 0x2BC0E0C VA: 0x2BC0E0C
	public float GetPreferredWidth(string str, TextGenerationSettings settings) { }

	// RVA: 0x2BC0F34 Offset: 0x2BC0F34 VA: 0x2BC0F34
	public float GetPreferredHeight(string str, TextGenerationSettings settings) { }

	// RVA: 0x2BC0FA8 Offset: 0x2BC0FA8 VA: 0x2BC0FA8
	public bool PopulateWithErrors(string str, TextGenerationSettings settings, GameObject context) { }

	// RVA: 0x2BC0E84 Offset: 0x2BC0E84 VA: 0x2BC0E84
	public bool Populate(string str, TextGenerationSettings settings) { }

	// RVA: 0x2BC1164 Offset: 0x2BC1164 VA: 0x2BC1164
	private TextGenerationError PopulateWithError(string str, TextGenerationSettings settings) { }

	// RVA: 0x2BC1200 Offset: 0x2BC1200 VA: 0x2BC1200
	private TextGenerationError PopulateAlways(string str, TextGenerationSettings settings) { }

	// RVA: 0x2BC14D4 Offset: 0x2BC14D4 VA: 0x2BC14D4
	public IList<UIVertex> get_verts() { }

	// RVA: 0x2BC153C Offset: 0x2BC153C VA: 0x2BC153C
	public IList<UICharInfo> get_characters() { }

	// RVA: 0x2BC15A4 Offset: 0x2BC15A4 VA: 0x2BC15A4
	public IList<UILineInfo> get_lines() { }

	// RVA: 0x2BC0ED8 Offset: 0x2BC0ED8 VA: 0x2BC0ED8
	public Rect get_rectExtents() { }

	// RVA: 0x2BC091C Offset: 0x2BC091C VA: 0x2BC091C
	public int get_characterCount() { }

	// RVA: 0x2BC165C Offset: 0x2BC165C VA: 0x2BC165C
	public int get_lineCount() { }

	[NativeMethodAttribute] // RVA: 0xDC3E68 Offset: 0xDC3E68 VA: 0xDC3E68
	// RVA: 0x2BC06E4 Offset: 0x2BC06E4 VA: 0x2BC06E4
	private static IntPtr Internal_Create() { }

	[NativeMethodAttribute] // RVA: 0xDC3E9C Offset: 0xDC3E9C VA: 0xDC3E9C
	// RVA: 0x2BC0894 Offset: 0x2BC0894 VA: 0x2BC0894
	private static void Internal_Destroy(IntPtr ptr) { }

	// RVA: 0x2BC169C Offset: 0x2BC169C VA: 0x2BC169C
	internal bool Populate_Internal(string str, Font font, Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, out uint error) { }

	// RVA: 0x2BC131C Offset: 0x2BC131C VA: 0x2BC131C
	internal bool Populate_Internal(string str, Font font, Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, VerticalWrapMode verticalOverFlow, HorizontalWrapMode horizontalOverflow, bool updateBounds, TextAnchor anchor, Vector2 extents, Vector2 pivot, bool generateOutOfBounds, bool alignByGeometry, out TextGenerationError error) { }

	// RVA: 0x2BC1924 Offset: 0x2BC1924 VA: 0x2BC1924
	public UILineInfo[] GetLinesArray() { }

	[NativeThrowsAttribute] // RVA: 0xDC3ED0 Offset: 0xDC3ED0 VA: 0xDC3ED0
	// RVA: 0x2BC0DBC Offset: 0x2BC0DBC VA: 0x2BC0DBC
	private void GetVerticesInternal(object vertices) { }

	[NativeThrowsAttribute] // RVA: 0xDC3EE0 Offset: 0xDC3EE0 VA: 0xDC3EE0
	// RVA: 0x2BC0C7C Offset: 0x2BC0C7C VA: 0x2BC0C7C
	private void GetCharactersInternal(object characters) { }

	[NativeThrowsAttribute] // RVA: 0xDC3EF0 Offset: 0xDC3EF0 VA: 0xDC3EF0
	// RVA: 0x2BC0D1C Offset: 0x2BC0D1C VA: 0x2BC0D1C
	private void GetLinesInternal(object lines) { }

	// RVA: 0x2BC160C Offset: 0x2BC160C VA: 0x2BC160C
	private void get_rectExtents_Injected(out Rect ret) { }

	// RVA: 0x2BC17EC Offset: 0x2BC17EC VA: 0x2BC17EC
	private bool Populate_Internal_Injected(string str, Font font, ref Color color, int fontSize, float scaleFactor, float lineSpacing, FontStyle style, bool richText, bool resizeTextForBestFit, int resizeTextMinSize, int resizeTextMaxSize, int verticalOverFlow, int horizontalOverflow, bool updateBounds, TextAnchor anchor, float extentsX, float extentsY, float pivotX, float pivotY, bool generateOutOfBounds, bool alignByGeometry, out uint error) { }
}

// Namespace: UnityEngine
