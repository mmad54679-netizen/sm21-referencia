// namespace: UnityEngine
// kind: struct
// source: dump.cs lines 265964-266113

public struct Rect : IEquatable<Rect> // TypeDefIndex: 3847
{
	// Fields
	[NativeNameAttribute] // RVA: 0xDB25C4 Offset: 0xDB25C4 VA: 0xDB25C4
	private float m_XMin; // 0x0
	[NativeNameAttribute] // RVA: 0xDB25FC Offset: 0xDB25FC VA: 0xDB25FC
	private float m_YMin; // 0x4
	[NativeNameAttribute] // RVA: 0xDB2634 Offset: 0xDB2634 VA: 0xDB2634
	private float m_Width; // 0x8
	[NativeNameAttribute] // RVA: 0xDB266C Offset: 0xDB266C VA: 0xDB266C
	private float m_Height; // 0xC

	// Properties
	public static Rect zero { get; }
	public float x { get; set; }
	public float y { get; set; }
	public Vector2 position { get; set; }
	public Vector2 center { get; set; }
	public Vector2 min { get; }
	public Vector2 max { get; }
	public float width { get; set; }
	public float height { get; set; }
	public Vector2 size { get; }
	public float xMin { get; set; }
	public float yMin { get; set; }
	public float xMax { get; set; }
	public float yMax { get; set; }

	// Methods

	// RVA: 0xF5BB2C Offset: 0xF5BB2C VA: 0xF5BB2C
	public void .ctor(float x, float y, float width, float height) { }

	// RVA: 0xF5BB38 Offset: 0xF5BB38 VA: 0xF5BB38
	public void .ctor(Vector2 position, Vector2 size) { }

	// RVA: 0xF5BB44 Offset: 0xF5BB44 VA: 0xF5BB44
	public void .ctor(Rect source) { }

	// RVA: 0x24E37F0 Offset: 0x24E37F0 VA: 0x24E37F0
	public static Rect get_zero() { }

	// RVA: 0x24E3804 Offset: 0x24E3804 VA: 0x24E3804
	public static Rect MinMaxRect(float xmin, float ymin, float xmax, float ymax) { }

	// RVA: 0xF5BB50 Offset: 0xF5BB50 VA: 0xF5BB50
	public float get_x() { }

	// RVA: 0xF5BB58 Offset: 0xF5BB58 VA: 0xF5BB58
	public void set_x(float value) { }

	// RVA: 0xF5BB60 Offset: 0xF5BB60 VA: 0xF5BB60
	public float get_y() { }

	// RVA: 0xF5BB68 Offset: 0xF5BB68 VA: 0xF5BB68
	public void set_y(float value) { }

	// RVA: 0xF5BB70 Offset: 0xF5BB70 VA: 0xF5BB70
	public Vector2 get_position() { }

	// RVA: 0xF5BBA0 Offset: 0xF5BBA0 VA: 0xF5BBA0
	public void set_position(Vector2 value) { }

	// RVA: 0xF5BBA8 Offset: 0xF5BBA8 VA: 0xF5BBA8
	public Vector2 get_center() { }

	// RVA: 0xF5BBB0 Offset: 0xF5BBB0 VA: 0xF5BBB0
	public void set_center(Vector2 value) { }

	// RVA: 0xF5BBCC Offset: 0xF5BBCC VA: 0xF5BBCC
	public Vector2 get_min() { }

	// RVA: 0xF5BBFC Offset: 0xF5BBFC VA: 0xF5BBFC
	public Vector2 get_max() { }

	// RVA: 0xF5BC38 Offset: 0xF5BC38 VA: 0xF5BC38
	public float get_width() { }

	// RVA: 0xF5BC40 Offset: 0xF5BC40 VA: 0xF5BC40
	public void set_width(float value) { }

	// RVA: 0xF5BC48 Offset: 0xF5BC48 VA: 0xF5BC48
	public float get_height() { }

	// RVA: 0xF5BC50 Offset: 0xF5BC50 VA: 0xF5BC50
	public void set_height(float value) { }

	// RVA: 0xF5BC58 Offset: 0xF5BC58 VA: 0xF5BC58
	public Vector2 get_size() { }

	// RVA: 0xF5BC88 Offset: 0xF5BC88 VA: 0xF5BC88
	public float get_xMin() { }

	// RVA: 0xF5BC90 Offset: 0xF5BC90 VA: 0xF5BC90
	public void set_xMin(float value) { }

	// RVA: 0xF5BCAC Offset: 0xF5BCAC VA: 0xF5BCAC
	public float get_yMin() { }

	// RVA: 0xF5BCB4 Offset: 0xF5BCB4 VA: 0xF5BCB4
	public void set_yMin(float value) { }

	// RVA: 0xF5BCD0 Offset: 0xF5BCD0 VA: 0xF5BCD0
	public float get_xMax() { }

	// RVA: 0xF5BCE0 Offset: 0xF5BCE0 VA: 0xF5BCE0
	public void set_xMax(float value) { }

	// RVA: 0xF5BCF0 Offset: 0xF5BCF0 VA: 0xF5BCF0
	public float get_yMax() { }

	// RVA: 0xF5BD00 Offset: 0xF5BD00 VA: 0xF5BD00
	public void set_yMax(float value) { }

	// RVA: 0xF5BD10 Offset: 0xF5BD10 VA: 0xF5BD10
	public bool Contains(Vector2 point) { }

	// RVA: 0xF5BD54 Offset: 0xF5BD54 VA: 0xF5BD54
	public bool Contains(Vector3 point) { }

	// RVA: 0x24E3A98 Offset: 0x24E3A98 VA: 0x24E3A98
	private static Rect OrderMinMax(Rect rect) { }

	// RVA: 0xF5BD98 Offset: 0xF5BD98 VA: 0xF5BD98
	public bool Overlaps(Rect other) { }

	// RVA: 0xF5BDA0 Offset: 0xF5BDA0 VA: 0xF5BDA0
	public bool Overlaps(Rect other, bool allowInverse) { }

	// RVA: 0x24E3BA4 Offset: 0x24E3BA4 VA: 0x24E3BA4
	public static bool op_Inequality(Rect lhs, Rect rhs) { }

	// RVA: 0x24E3BD8 Offset: 0x24E3BD8 VA: 0x24E3BD8
	public static bool op_Equality(Rect lhs, Rect rhs) { }

	// RVA: 0xF5BDAC Offset: 0xF5BDAC VA: 0xF5BDAC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0xF5BDB4 Offset: 0xF5BDB4 VA: 0xF5BDB4 Slot: 0
	public override bool Equals(object other) { }

	// RVA: 0xF5BDBC Offset: 0xF5BDBC VA: 0xF5BDBC Slot: 4
	public bool Equals(Rect other) { }

	// RVA: 0xF5BDC4 Offset: 0xF5BDC4 VA: 0xF5BDC4 Slot: 3
	public override string ToString() { }
}

// Namespace: UnityEngine
[UsedByNativeCodeAttribute] // RVA: 0xDAD83C Offset: 0xDAD83C VA: 0xDAD83C
