using UnityEngine;

namespace ChartAndGraph;

public struct DoubleVector3
{
	public double x;

	public double y;

	public double z;

	public double Item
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

	public DoubleVector3 normalized
	{
		get
		{
			throw null;
		}
	}

	public double magnitude
	{
		get
		{
			throw null;
		}
	}

	public double sqrMagnitude
	{
		get
		{
			throw null;
		}
	}

	public static DoubleVector3 zero
	{
		get
		{
			throw null;
		}
	}

	public static DoubleVector3 one
	{
		get
		{
			throw null;
		}
	}

	public static DoubleVector3 forward
	{
		get
		{
			throw null;
		}
	}

	public static DoubleVector3 back
	{
		get
		{
			throw null;
		}
	}

	public static DoubleVector3 up
	{
		get
		{
			throw null;
		}
	}

	public static DoubleVector3 down
	{
		get
		{
			throw null;
		}
	}

	public static DoubleVector3 left
	{
		get
		{
			throw null;
		}
	}

	public static DoubleVector3 right
	{
		get
		{
			throw null;
		}
	}

	public static DoubleVector3 fwd
	{
		get
		{
			throw null;
		}
	}

	public Vector2 ToVector2()
	{
		throw null;
	}

	public Vector3 ToVector3()
	{
		throw null;
	}

	public Vector3 ToVector4()
	{
		throw null;
	}

	public DoubleVector4 ToDoubleVector4()
	{
		throw null;
	}

	public DoubleVector2 ToDoubleVector2()
	{
		throw null;
	}

	public DoubleVector3(double x, double y, double z)
	{
		throw null;
	}

	public DoubleVector3(double x, double y)
	{
		throw null;
	}

	public static DoubleVector3 Lerp(DoubleVector3 a, DoubleVector3 b, double t)
	{
		throw null;
	}

	public static DoubleVector3 LerpUnclamped(DoubleVector3 a, DoubleVector3 b, double t)
	{
		throw null;
	}

	public static DoubleVector3 MoveTowards(DoubleVector3 current, DoubleVector3 target, double maxDistanceDelta)
	{
		throw null;
	}

	public void Set(double new_x, double new_y, double new_z)
	{
		throw null;
	}

	public static DoubleVector3 Scale(DoubleVector3 a, DoubleVector3 b)
	{
		throw null;
	}

	public void Scale(DoubleVector3 scale)
	{
		throw null;
	}

	public static DoubleVector3 Cross(DoubleVector3 lhs, DoubleVector3 rhs)
	{
		throw null;
	}

	public override int GetHashCode()
	{
		throw null;
	}

	public override bool Equals(object other)
	{
		throw null;
	}

	public static DoubleVector3 Reflect(DoubleVector3 inDirection, DoubleVector3 inNormal)
	{
		throw null;
	}

	public static DoubleVector3 Normalize(DoubleVector3 value)
	{
		throw null;
	}

	public void Normalize()
	{
		throw null;
	}

	public static double Dot(DoubleVector3 lhs, DoubleVector3 rhs)
	{
		throw null;
	}

	public static double Distance(DoubleVector3 a, DoubleVector3 b)
	{
		throw null;
	}

	public static DoubleVector3 ClampMagnitude(DoubleVector3 vector, double maxLength)
	{
		throw null;
	}

	public static double Magnitude(DoubleVector3 a)
	{
		throw null;
	}

	public static double SqrMagnitude(DoubleVector3 a)
	{
		throw null;
	}

	public static DoubleVector3 Min(DoubleVector3 lhs, DoubleVector3 rhs)
	{
		throw null;
	}

	public static DoubleVector3 Max(DoubleVector3 lhs, DoubleVector3 rhs)
	{
		throw null;
	}

	public static DoubleVector3 operator +(DoubleVector3 a, DoubleVector3 b)
	{
		throw null;
	}

	public static DoubleVector3 operator -(DoubleVector3 a, DoubleVector3 b)
	{
		throw null;
	}

	public static DoubleVector3 operator -(DoubleVector3 a)
	{
		throw null;
	}

	public static DoubleVector3 operator *(DoubleVector3 a, double d)
	{
		throw null;
	}

	public static DoubleVector3 operator *(double d, DoubleVector3 a)
	{
		throw null;
	}

	public static DoubleVector3 operator /(DoubleVector3 a, double d)
	{
		throw null;
	}

	public static bool operator ==(DoubleVector3 lhs, DoubleVector3 rhs)
	{
		throw null;
	}

	public static bool operator !=(DoubleVector3 lhs, DoubleVector3 rhs)
	{
		throw null;
	}

	public override string ToString()
	{
		throw null;
	}

	public string ToString(string format)
	{
		throw null;
	}
}
