// namespace: UnityEngine
// kind: class
// source: dump.cs lines 291288-291347

public sealed class RectTransformUtility // TypeDefIndex: 4569
{
	// Fields
	private static readonly Vector3[] s_Corners; // 0x0

	// Methods

	// RVA: 0x2BBC540 Offset: 0x2BBC540 VA: 0x2BBC540
	public static Vector2 PixelAdjustPoint(Vector2 point, Transform elementTransform, Canvas canvas) { }

	// RVA: 0x2BBC65C Offset: 0x2BBC65C VA: 0x2BBC65C
	public static Rect PixelAdjustRect(RectTransform rectTransform, Canvas canvas) { }

	// RVA: 0x2BBC764 Offset: 0x2BBC764 VA: 0x2BBC764
	private static bool PointInRectangle(Vector2 screenPoint, RectTransform rect, Camera cam, Vector4 offset) { }

	// RVA: 0x2BBC884 Offset: 0x2BBC884 VA: 0x2BBC884
	public static bool RectangleContainsScreenPoint(RectTransform rect, Vector2 screenPoint) { }

	// RVA: 0x2BBC904 Offset: 0x2BBC904 VA: 0x2BBC904
	public static bool RectangleContainsScreenPoint(RectTransform rect, Vector2 screenPoint, Camera cam) { }

	// RVA: 0x2BBC9E8 Offset: 0x2BBC9E8 VA: 0x2BBC9E8
	public static bool RectangleContainsScreenPoint(RectTransform rect, Vector2 screenPoint, Camera cam, Vector4 offset) { }

	// RVA: 0x2BBCAA4 Offset: 0x2BBCAA4 VA: 0x2BBCAA4
	public static bool ScreenPointToWorldPointInRectangle(RectTransform rect, Vector2 screenPoint, Camera cam, out Vector3 worldPoint) { }

	// RVA: 0x2BBCE64 Offset: 0x2BBCE64 VA: 0x2BBCE64
	public static bool ScreenPointToLocalPointInRectangle(RectTransform rect, Vector2 screenPoint, Camera cam, out Vector2 localPoint) { }

	// RVA: 0x2BBCCC4 Offset: 0x2BBCCC4 VA: 0x2BBCCC4
	public static Ray ScreenPointToRay(Camera cam, Vector2 screenPos) { }

	// RVA: 0x2BBCFA8 Offset: 0x2BBCFA8 VA: 0x2BBCFA8
	public static Vector2 WorldToScreenPoint(Camera cam, Vector3 worldPoint) { }

	// RVA: 0x2BBD0B8 Offset: 0x2BBD0B8 VA: 0x2BBD0B8
	public static void FlipLayoutOnAxis(RectTransform rect, int axis, bool keepPositioning, bool recursive) { }

	// RVA: 0x2BBD35C Offset: 0x2BBD35C VA: 0x2BBD35C
	public static void FlipLayoutAxes(RectTransform rect, bool keepPositioning, bool recursive) { }

	// RVA: 0x2BBD624 Offset: 0x2BBD624 VA: 0x2BBD624
	private static Vector2 GetTransposed(Vector2 input) { }

	// RVA: 0x2BBD65C Offset: 0x2BBD65C VA: 0x2BBD65C
	private static void .cctor() { }

	// RVA: 0x2BBC5F4 Offset: 0x2BBC5F4 VA: 0x2BBC5F4
	private static void PixelAdjustPoint_Injected(ref Vector2 point, Transform elementTransform, Canvas canvas, out Vector2 ret) { }

	// RVA: 0x2BBC70C Offset: 0x2BBC70C VA: 0x2BBC70C
	private static void PixelAdjustRect_Injected(RectTransform rectTransform, Canvas canvas, out Rect ret) { }

	// RVA: 0x2BBC81C Offset: 0x2BBC81C VA: 0x2BBC81C
	private static bool PointInRectangle_Injected(ref Vector2 screenPoint, RectTransform rect, Camera cam, ref Vector4 offset) { }
}

// Namespace: UnityEngine
