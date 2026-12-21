// namespace: (global)
// kind: class
// source: dump.cs lines 489259-489358

public class PlayerHiddenAttributes // TypeDefIndex: 9545
{
	// Fields
	private static readonly Dictionary<byte, byte> HandlingPressureAgeIncrease; // 0x0
	[TupleElementNamesAttribute] // RVA: 0xE42238 Offset: 0xE42238 VA: 0xE42238
	public static readonly ValueTuple<int, int> MinMax; // 0x8
	[TupleElementNamesAttribute] // RVA: 0xE422C0 Offset: 0xE422C0 VA: 0xE422C0
	private static readonly ValueTuple<int, int> AmbitionThreshold; // 0x10
	[TupleElementNamesAttribute] // RVA: 0xE42348 Offset: 0xE42348 VA: 0xE42348
	private static readonly ValueTuple<int, int> LoyaltyThreshold; // 0x18
	[TupleElementNamesAttribute] // RVA: 0xE423D0 Offset: 0xE423D0 VA: 0xE423D0
	private static readonly ValueTuple<int, int> HandlingPressureThreshold; // 0x20
	[TupleElementNamesAttribute] // RVA: 0xE42458 Offset: 0xE42458 VA: 0xE42458
	private static readonly ValueTuple<int, int> LoyaltyRandomnessAgeRange; // 0x28
	[CompilerGeneratedAttribute] // RVA: 0xE424E0 Offset: 0xE424E0 VA: 0xE424E0
	private byte <Ambition>k__BackingField; // 0x10
	[CompilerGeneratedAttribute] // RVA: 0xE424F0 Offset: 0xE424F0 VA: 0xE424F0
	private byte <Loyalty>k__BackingField; // 0x11
	[CompilerGeneratedAttribute] // RVA: 0xE42500 Offset: 0xE42500 VA: 0xE42500
	private byte <HandlingPressure>k__BackingField; // 0x12
	private byte rawLoyalty; // 0x13

	// Properties
	public byte Ambition { get; set; }
	public byte Loyalty { get; set; }
	public byte HandlingPressure { get; set; }
	public AttributeDiscreteValue AmbitionDiscreteValue { get; }
	public AttributeDiscreteValue LoyaltyDiscreteValue { get; }
	public AttributeDiscreteValue HandlingPressureDiscreteValue { get; }

	// Methods

	[CompilerGeneratedAttribute] // RVA: 0xE53714 Offset: 0xE53714 VA: 0xE53714
	// RVA: 0x1474978 Offset: 0x1474978 VA: 0x1474978
	public byte get_Ambition() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53724 Offset: 0xE53724 VA: 0xE53724
	// RVA: 0x1474980 Offset: 0x1474980 VA: 0x1474980
	public void set_Ambition(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE53734 Offset: 0xE53734 VA: 0xE53734
	// RVA: 0x1474988 Offset: 0x1474988 VA: 0x1474988
	public byte get_Loyalty() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53744 Offset: 0xE53744 VA: 0xE53744
	// RVA: 0x1474990 Offset: 0x1474990 VA: 0x1474990
	public void set_Loyalty(byte value) { }

	[CompilerGeneratedAttribute] // RVA: 0xE53754 Offset: 0xE53754 VA: 0xE53754
	// RVA: 0x1474998 Offset: 0x1474998 VA: 0x1474998
	public byte get_HandlingPressure() { }

	[CompilerGeneratedAttribute] // RVA: 0xE53764 Offset: 0xE53764 VA: 0xE53764
	// RVA: 0x14749A0 Offset: 0x14749A0 VA: 0x14749A0
	public void set_HandlingPressure(byte value) { }

	// RVA: 0x146B0E0 Offset: 0x146B0E0 VA: 0x146B0E0
	public AttributeDiscreteValue get_AmbitionDiscreteValue() { }

	// RVA: 0x1468EEC Offset: 0x1468EEC VA: 0x1468EEC
	public AttributeDiscreteValue get_LoyaltyDiscreteValue() { }

	// RVA: 0x146BDBC Offset: 0x146BDBC VA: 0x146BDBC
	public AttributeDiscreteValue get_HandlingPressureDiscreteValue() { }

	// RVA: 0x14749D0 Offset: 0x14749D0 VA: 0x14749D0
	public static void ProcessAnnual() { }

	// RVA: 0x14749A8 Offset: 0x14749A8 VA: 0x14749A8
	private AttributeDiscreteValue GetAttributeDiscreteValue(byte attribute, ValueTuple<int, int> lowHighThreshold) { }

	// RVA: 0x1474D10 Offset: 0x1474D10 VA: 0x1474D10
	public void Init(int playerId) { }

	// RVA: 0x14752C4 Offset: 0x14752C4 VA: 0x14752C4
	public void InitRegen(int playerID) { }

	// RVA: 0x14753DC Offset: 0x14753DC VA: 0x14753DC
	public void SetRawLoyalty(byte rawLoyalty) { }

	// RVA: 0x1474E10 Offset: 0x1474E10 VA: 0x1474E10
	protected byte GenerateAmbition(int playerPotential) { }

	// RVA: 0x1475140 Offset: 0x1475140 VA: 0x1475140
	protected byte GenerateHandlingPressure(byte playerAge) { }

	// RVA: 0x1474F34 Offset: 0x1474F34 VA: 0x1474F34
	protected byte GenerateLoyalty(byte playerAge) { }

	// RVA: 0x1474C3C Offset: 0x1474C3C VA: 0x1474C3C
	private static byte GetHandlingPressureIncrement(byte playerAge) { }

	// RVA: 0x146D1DC Offset: 0x146D1DC VA: 0x146D1DC
	public void .ctor() { }

	// RVA: 0x14753E4 Offset: 0x14753E4 VA: 0x14753E4
	private static void .cctor() { }
}

// Namespace: 
