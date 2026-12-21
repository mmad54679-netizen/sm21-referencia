using System.Collections.Generic;
using UnityEngine;

namespace ChartAndGraph;

public class ChartCommon
{
	private class IntComparer : IEqualityComparer<int>
	{
		public bool Equals(int x, int y)
		{
			throw null;
		}

		public int GetHashCode(int obj)
		{
			throw null;
		}

		public IntComparer()
		{
			throw null;
		}
	}

	private class DoubleComparer : IEqualityComparer<double>
	{
		public bool Equals(double x, double y)
		{
			throw null;
		}

		public int GetHashCode(double obj)
		{
			throw null;
		}

		public DoubleComparer()
		{
			throw null;
		}
	}

	private class DoubleVector3Comparer : IEqualityComparer<DoubleVector3>
	{
		public bool Equals(DoubleVector3 x, DoubleVector3 y)
		{
			throw null;
		}

		public int GetHashCode(DoubleVector3 obj)
		{
			throw null;
		}

		public DoubleVector3Comparer()
		{
			throw null;
		}
	}

	private static Material mDefaultMaterial;

	private static IEqualityComparer<int> _003CDefaultIntComparer_003Ek__BackingField;

	private static IEqualityComparer<double> _003CDefaultDoubleComparer_003Ek__BackingField;

	private static IEqualityComparer<DoubleVector3> _003CDefaultDoubleVector3Comparer_003Ek__BackingField;

	internal static Material DefaultMaterial
	{
		get
		{
			throw null;
		}
	}

	internal static bool IsInEditMode
	{
		get
		{
			throw null;
		}
	}

	public static IEqualityComparer<int> DefaultIntComparer
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public static IEqualityComparer<double> DefaultDoubleComparer
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	public static IEqualityComparer<DoubleVector3> DefaultDoubleVector3Comparer
	{
		get
		{
			throw null;
		}
		private set
		{
			throw null;
		}
	}

	static ChartCommon()
	{
		throw null;
	}

	internal static float SmoothLerp(float from, float to, float factor)
	{
		throw null;
	}

	internal static GameObject CreateCanvasChartItem()
	{
		throw null;
	}

	internal static double Max(double? x, double y)
	{
		throw null;
	}

	internal static double Min(double? x, double y)
	{
		throw null;
	}

	internal static double Clamp(double val)
	{
		throw null;
	}

	internal static GameObject CreateChartItem()
	{
		throw null;
	}

	internal static double normalizeInRangeX(double value, DoubleVector3 min, DoubleVector3 size)
	{
		throw null;
	}

	internal static double normalizeInRangeY(double value, DoubleVector3 min, DoubleVector3 size)
	{
		throw null;
	}

	internal static double normalizeInRange(double value, double min, double size)
	{
		throw null;
	}

	internal static double interpolateInRectX(Rect rect, double x)
	{
		throw null;
	}

	internal static double interpolateInRectY(Rect rect, double y)
	{
		throw null;
	}

	internal static Rect RectFromCenter(float centerX, float sizeX, float top, float bottom)
	{
		throw null;
	}

	internal static DoubleVector4 interpolateInRect(Rect rect, DoubleVector3 point)
	{
		throw null;
	}

	internal static void HideObject(GameObject obj, bool hideMode)
	{
		throw null;
	}

	internal static float GetAutoLength(AnyChart parent, ChartOrientation orientation)
	{
		throw null;
	}

	internal static float GetAutoDepth(AnyChart parent, ChartOrientation orientation, ChartDivisionInfo info)
	{
		throw null;
	}

	internal static float GetAutoLength(AnyChart parent, ChartOrientation orientation, ChartDivisionInfo info)
	{
		throw null;
	}

	internal static Vector2 Perpendicular(Vector2 v)
	{
		throw null;
	}

	internal static bool SegmentIntersection(Vector2 a1, Vector2 a2, Vector2 b1, Vector2 b2, out Vector2 intersection)
	{
		throw null;
	}

	internal static Vector2 FromPolarRadians(float angleDeg, float radius)
	{
		throw null;
	}

	internal static Vector2 FromPolar(float angleDeg, float radius)
	{
		throw null;
	}

	internal static Rect FixRect(Rect r)
	{
		throw null;
	}

	internal static bool SafeAssignMaterial(Renderer renderer, Material material, Material defualt)
	{
		throw null;
	}

	internal static void CleanMesh(Mesh newMesh, ref Mesh cleanMesh)
	{
		throw null;
	}

	public static void SafeDestroy(Object obj)
	{
		throw null;
	}

	internal static UIVertex CreateVertex(Vector3 pos, Vector2 uv)
	{
		throw null;
	}

	internal static UIVertex CreateVertex(Vector3 pos, Vector2 uv, float z)
	{
		throw null;
	}

	internal static float GetTiling(MaterialTiling tiling)
	{
		throw null;
	}

	internal static void FixBillboardText(ItemLabelsBase labels, BillboardText text)
	{
		throw null;
	}

	internal static T EnsureComponent<T>(GameObject obj) where T : Component
	{
		throw null;
	}

	private static float DotProduct(Vector2 a, Vector2 b, Vector2 c)
	{
		throw null;
	}

	private static float CrossProduct(Vector2 a, Vector2 b, Vector2 c)
	{
		throw null;
	}

	internal static float SegmentPointSqrDistance(Vector2 a, Vector2 b, Vector2 point)
	{
		throw null;
	}

	internal static BillboardText UpdateBillboardText(BillboardText billboardText, Transform parentTransform, string text, float x, float y, float z, float angle, Transform relativeFrom, bool hideHirarechy)
	{
		throw null;
	}

	internal static BillboardText CreateBillboardText(BillboardText item, MonoBehaviour prefab, Transform parentTransform, string text, float x, float y, float z, float angle, Transform relativeFrom, bool hideHirarechy, int fontSize, float sharpness)
	{
		throw null;
	}

	internal static void DoTextSign(MonoBehaviour Text, double sign)
	{
		throw null;
	}

	internal static string GetText(GameObject obj)
	{
		throw null;
	}

	internal static void UpdateTextParams(GameObject obj, string text)
	{
		throw null;
	}

	internal static void MakeMaskable(GameObject obj, bool masksable)
	{
		throw null;
	}

	internal static bool SetTextParams(GameObject obj, string text, int fontSize, float sharpness)
	{
		throw null;
	}

	public ChartCommon()
	{
		throw null;
	}
}
