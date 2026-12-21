// namespace: TMPro
// kind: class
// source: dump.cs lines 396562-396641

public static class TMP_TextUtilities // TypeDefIndex: 7164
{
	// Fields
	private static Vector3[] m_rectWorldCorners; // 0x0
	private const string k_lookupStringL = "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@abcdefghijklmnopqrstuvwxyz[-]^_`abcdefghijklmnopqrstuvwxyz{|}~-";
	private const string k_lookupStringU = "-------------------------------- !-#$%&-()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[-]^_`ABCDEFGHIJKLMNOPQRSTUVWXYZ{|}~-";

	// Methods

	// RVA: 0x1A2B444 Offset: 0x1A2B444 VA: 0x1A2B444
	public static int GetCursorIndexFromPosition(TMP_Text textComponent, Vector3 position, Camera camera) { }

	// RVA: 0x1A2BC28 Offset: 0x1A2BC28 VA: 0x1A2BC28
	public static int GetCursorIndexFromPosition(TMP_Text textComponent, Vector3 position, Camera camera, out CaretPosition cursor) { }

	// RVA: 0x1A2BE64 Offset: 0x1A2BE64 VA: 0x1A2BE64
	public static int FindNearestLine(TMP_Text text, Vector3 position, Camera camera) { }

	// RVA: 0x1A2C0A0 Offset: 0x1A2C0A0 VA: 0x1A2C0A0
	public static int FindNearestCharacterOnLine(TMP_Text text, Vector3 position, int line, Camera camera, bool visibleOnly) { }

	// RVA: 0x1A2C9A0 Offset: 0x1A2C9A0 VA: 0x1A2C9A0
	public static bool IsIntersectingRectTransform(RectTransform rectTransform, Vector3 position, Camera camera) { }

	// RVA: 0x1A2CB1C Offset: 0x1A2CB1C VA: 0x1A2CB1C
	public static int FindIntersectingCharacter(TMP_Text text, Vector3 position, Camera camera, bool visibleOnly) { }

	// RVA: 0x1A2B5F4 Offset: 0x1A2B5F4 VA: 0x1A2B5F4
	public static int FindNearestCharacter(TMP_Text text, Vector3 position, Camera camera, bool visibleOnly) { }

	// RVA: 0x1A2CDC8 Offset: 0x1A2CDC8 VA: 0x1A2CDC8
	public static int FindIntersectingWord(TMP_Text text, Vector3 position, Camera camera) { }

	// RVA: 0x1A2D490 Offset: 0x1A2D490 VA: 0x1A2D490
	public static int FindNearestWord(TMP_Text text, Vector3 position, Camera camera) { }

	// RVA: 0x1A2DCFC Offset: 0x1A2DCFC VA: 0x1A2DCFC
	public static int FindIntersectingLine(TMP_Text text, Vector3 position, Camera camera) { }

	// RVA: 0x1A2DEE4 Offset: 0x1A2DEE4 VA: 0x1A2DEE4
	public static int FindIntersectingLink(TMP_Text text, Vector3 position, Camera camera) { }

	// RVA: 0x1A2E328 Offset: 0x1A2E328 VA: 0x1A2E328
	public static int FindNearestLink(TMP_Text text, Vector3 position, Camera camera) { }

	// RVA: 0x1A2C4D8 Offset: 0x1A2C4D8 VA: 0x1A2C4D8
	private static bool PointIntersectRectangle(Vector3 m, Vector3 a, Vector3 b, Vector3 c, Vector3 d) { }

	// RVA: 0x1A2B9E8 Offset: 0x1A2B9E8 VA: 0x1A2B9E8
	public static bool ScreenPointToWorldPointInRectangle(Transform transform, Vector2 screenPoint, Camera cam, out Vector3 worldPoint) { }

	// RVA: 0x1A2EBA4 Offset: 0x1A2EBA4 VA: 0x1A2EBA4
	private static bool IntersectLinePlane(TMP_TextUtilities.LineSegment line, Vector3 point, Vector3 normal, out Vector3 intersectingPoint) { }

	// RVA: 0x1A2C730 Offset: 0x1A2C730 VA: 0x1A2C730
	public static float DistanceToLine(Vector3 a, Vector3 b, Vector3 point) { }

	// RVA: 0x1A2EDC4 Offset: 0x1A2EDC4 VA: 0x1A2EDC4
	public static char ToLowerFast(char c) { }

	// RVA: 0x1A2EE40 Offset: 0x1A2EE40 VA: 0x1A2EE40
	public static char ToUpperFast(char c) { }

	// RVA: 0x1A2EEBC Offset: 0x1A2EEBC VA: 0x1A2EEBC
	public static int GetSimpleHashCode(string s) { }

	// RVA: 0x1A2EF34 Offset: 0x1A2EF34 VA: 0x1A2EF34
	public static uint GetSimpleHashCodeLowercase(string s) { }

	// RVA: 0x1A2F008 Offset: 0x1A2F008 VA: 0x1A2F008
	public static int HexToInt(char hex) { }

	// RVA: 0x1A2F034 Offset: 0x1A2F034 VA: 0x1A2F034
	public static int StringHexToInt(string s) { }

	// RVA: 0x1A2F15C Offset: 0x1A2F15C VA: 0x1A2F15C
	private static void .cctor() { }
}

// Namespace: 
