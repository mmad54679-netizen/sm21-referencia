using UnityEngine;

public class v3d
{
	public float vx;

	public float vy;

	public float vz;

	private static v3d distSqrdVec;

	private static v3d distSqrdXYVec;

	private static v3d direction1;

	private static v3d direction2;

	public float Item
	{
		get
		{
			throw null;
		}
		set
		{
			throw null;
		}
	}

	public v3d(Vector3 vector)
	{
		throw null;
	}

	public v3d(float x = 0f, float y = 0f, float z = 0f)
	{
		throw null;
	}

	public Vector3 toVector3(bool pitchVector = false)
	{
		throw null;
	}

	public static v3d fromVector3(Vector3 v)
	{
		throw null;
	}

	public void Reset()
	{
		throw null;
	}

	public static v3d add(v3d vec, v3d vec2, bool makeNew = false)
	{
		throw null;
	}

	public static v3d set(v3d vec, float x = 0f, float y = 0f, float z = 0f)
	{
		throw null;
	}

	public static float sqDistPointLineSeg(v3d a, v3d b, v3d p)
	{
		throw null;
	}

	public static v3d nearestPoint(v3d a, v3d b, v3d p)
	{
		throw null;
	}

	public static v3d distanceFrom(v3d centre, float radius, v3d start)
	{
		throw null;
	}

	public static v3d scale(v3d vec, float scale, bool makeNew = false)
	{
		throw null;
	}

	public static v3d scale(v3d vec, float scale, v3d res)
	{
		throw null;
	}

	public static v3d scaleXY(v3d vec, float scale, v3d res = null)
	{
		throw null;
	}

	public static v3d normScale(v3d vec, float scale, bool makeNew = false)
	{
		throw null;
	}

	public static v3d sub(v3d vec, v3d vec2, bool makeNew = false)
	{
		throw null;
	}

	public static v3d sub(v3d vec, v3d vec2, bool makeNew, v3d vMakeNewOverwrite)
	{
		throw null;
	}

	public static v3d projectionOf(v3d vec, v3d vVector)
	{
		throw null;
	}

	public static v3d rejectionOf(v3d vec, v3d vVector, v3d projection = null)
	{
		throw null;
	}

	public static v3d bounce(v3d vec, v3d normal)
	{
		throw null;
	}

	public static v3d negate(v3d vec, bool makeNew = false)
	{
		throw null;
	}

	public static float length(v3d vec)
	{
		throw null;
	}

	public static float lengthSquared(v3d vec)
	{
		throw null;
	}

	public static float distSquared(v3d v0, v3d v1)
	{
		throw null;
	}

	public static float distSquaredXY(v3d v0, v3d v1)
	{
		throw null;
	}

	public static float dist(v3d v0, v3d v1)
	{
		throw null;
	}

	public static v3d normalize(v3d vec, bool makeNew = false)
	{
		throw null;
	}

	public static v3d normalize(v3d vec, v3d res)
	{
		throw null;
	}

	public static v3d setLengthXY(v3d vec, float val, bool makeNew = false)
	{
		throw null;
	}

	public static float getLengthXY(v3d vec)
	{
		throw null;
	}

	public static float directionXY(v3d vec)
	{
		throw null;
	}

	public static float v3d_directionXZ(v3d vec)
	{
		throw null;
	}

	public static v3d rotateXY(v3d vec, float angle, bool makeNew = false)
	{
		throw null;
	}

	public static v3d rotateXZ(v3d vec, float angle, bool makeNew = false)
	{
		throw null;
	}

	public static v3d rotateYZ(v3d vec, float angle, bool makeNew)
	{
		throw null;
	}

	public static void checkNaN(v3d vec)
	{
		throw null;
	}

	public static float xyDirectionTo(v3d vec, v3d vVec)
	{
		throw null;
	}

	public static float xzDirectionTo(v3d vec, v3d vVec)
	{
		throw null;
	}

	public static float distXY(v3d v0, v3d v1)
	{
		throw null;
	}

	public static float xzDistanceTo(v3d vec, v3d vPoint)
	{
		throw null;
	}

	public static v3d flattenZ(v3d vec, bool makeNew = false)
	{
		throw null;
	}

	public static v3d flattenY(v3d vec, bool makeNew)
	{
		throw null;
	}

	public static float angleTo(v3d vec, v3d vVector)
	{
		throw null;
	}

	public static v3d rotateZ(v3d vec, float angle, bool makeNew = false)
	{
		throw null;
	}

	public static float radToDeg(float angle)
	{
		throw null;
	}

	public static float degToRad(float angle)
	{
		throw null;
	}

	public static float dot(v3d vec, v3d vec2)
	{
		throw null;
	}

	public static v3d cross(v3d vec, v3d vec2, bool makeNew = false)
	{
		throw null;
	}

	public static v3d clone(v3d vec = null)
	{
		throw null;
	}

	public static void copy(v3d vec0, v3d vec1)
	{
		throw null;
	}

	public static v3d v3d_toLocalXY(v3d vLocalOrigin, v3d vLocalDirection, v3d v, bool isVelocity, bool makeNew)
	{
		throw null;
	}

	public static cMinPath minPathToLine(v3d vPoint, v3d vStart, v3d vEnd, bool noEndCheck = false)
	{
		throw null;
	}

	public static v3d pitchPos(float goalDirection, v3d pos, bool makeNew = false)
	{
		throw null;
	}

	public new string ToString()
	{
		throw null;
	}

	public static v3d Lerp(v3d start, v3d end, float time)
	{
		throw null;
	}

	public string toString()
	{
		throw null;
	}

	public void equals(v3d v)
	{
		throw null;
	}

	public static float CompareDirection(v3d common, v3d v1, v3d v2)
	{
		throw null;
	}

	static v3d()
	{
		throw null;
	}
}
