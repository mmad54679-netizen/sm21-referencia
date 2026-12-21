// namespace: System.Globalization
// kind: class
// source: dump.cs lines 75239-75347

public class RegionInfo // TypeDefIndex: 767
{
	// Fields
	private static RegionInfo currentRegion; // 0x0
	private int regionId; // 0x10
	private string iso2Name; // 0x18
	private string iso3Name; // 0x20
	private string win3Name; // 0x28
	private string englishName; // 0x30
	private string nativeName; // 0x38
	private string currencySymbol; // 0x40
	private string isoCurrencySymbol; // 0x48
	private string currencyEnglishName; // 0x50
	private string currencyNativeName; // 0x58

	// Properties
	public static RegionInfo CurrentRegion { get; }
	[ComVisibleAttribute] // RVA: 0xD9C82C Offset: 0xD9C82C VA: 0xD9C82C
	public virtual string CurrencyEnglishName { get; }
	public virtual string CurrencySymbol { get; }
	[MonoTODOAttribute] // RVA: 0xD9C840 Offset: 0xD9C840 VA: 0xD9C840
	public virtual string DisplayName { get; }
	public virtual string EnglishName { get; }
	[ComVisibleAttribute] // RVA: 0xD9C878 Offset: 0xD9C878 VA: 0xD9C878
	public virtual int GeoId { get; }
	public virtual bool IsMetric { get; }
	public virtual string ISOCurrencySymbol { get; }
	[ComVisibleAttribute] // RVA: 0xD9C88C Offset: 0xD9C88C VA: 0xD9C88C
	public virtual string NativeName { get; }
	[ComVisibleAttribute] // RVA: 0xD9C8A0 Offset: 0xD9C8A0 VA: 0xD9C8A0
	public virtual string CurrencyNativeName { get; }
	public virtual string Name { get; }
	public virtual string ThreeLetterISORegionName { get; }
	public virtual string ThreeLetterWindowsRegionName { get; }
	public virtual string TwoLetterISORegionName { get; }

	// Methods

	// RVA: 0x2434C00 Offset: 0x2434C00 VA: 0x2434C00
	public static RegionInfo get_CurrentRegion() { }

	// RVA: 0x2434E24 Offset: 0x2434E24 VA: 0x2434E24
	public void .ctor(int culture) { }

	// RVA: 0x2435004 Offset: 0x2435004 VA: 0x2435004
	public void .ctor(string name) { }

	// RVA: 0x2434CD0 Offset: 0x2434CD0 VA: 0x2434CD0
	private void .ctor(CultureInfo ci) { }

	// RVA: 0x2434F34 Offset: 0x2434F34 VA: 0x2434F34
	private bool GetByTerritory(CultureInfo ci) { }

	// RVA: 0x2435148 Offset: 0x2435148 VA: 0x2435148
	private bool construct_internal_region_from_name(string name) { }

	// RVA: 0x243514C Offset: 0x243514C VA: 0x243514C Slot: 4
	public virtual string get_CurrencyEnglishName() { }

	// RVA: 0x2435154 Offset: 0x2435154 VA: 0x2435154 Slot: 5
	public virtual string get_CurrencySymbol() { }

	// RVA: 0x243515C Offset: 0x243515C VA: 0x243515C Slot: 6
	public virtual string get_DisplayName() { }

	// RVA: 0x2435164 Offset: 0x2435164 VA: 0x2435164 Slot: 7
	public virtual string get_EnglishName() { }

	// RVA: 0x243516C Offset: 0x243516C VA: 0x243516C Slot: 8
	public virtual int get_GeoId() { }

	// RVA: 0x2435174 Offset: 0x2435174 VA: 0x2435174 Slot: 9
	public virtual bool get_IsMetric() { }

	// RVA: 0x24351FC Offset: 0x24351FC VA: 0x24351FC Slot: 10
	public virtual string get_ISOCurrencySymbol() { }

	// RVA: 0x2435204 Offset: 0x2435204 VA: 0x2435204 Slot: 11
	public virtual string get_NativeName() { }

	// RVA: 0x243520C Offset: 0x243520C VA: 0x243520C Slot: 12
	public virtual string get_CurrencyNativeName() { }

	// RVA: 0x2435214 Offset: 0x2435214 VA: 0x2435214 Slot: 13
	public virtual string get_Name() { }

	// RVA: 0x243521C Offset: 0x243521C VA: 0x243521C Slot: 14
	public virtual string get_ThreeLetterISORegionName() { }

	// RVA: 0x2435224 Offset: 0x2435224 VA: 0x2435224 Slot: 15
	public virtual string get_ThreeLetterWindowsRegionName() { }

	// RVA: 0x243522C Offset: 0x243522C VA: 0x243522C Slot: 16
	public virtual string get_TwoLetterISORegionName() { }

	// RVA: 0x2435234 Offset: 0x2435234 VA: 0x2435234 Slot: 0
	public override bool Equals(object value) { }

	// RVA: 0x2435310 Offset: 0x2435310 VA: 0x2435310 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x2435340 Offset: 0x2435340 VA: 0x2435340 Slot: 3
	public override string ToString() { }

	// RVA: 0x2435350 Offset: 0x2435350 VA: 0x2435350
	internal static void ClearCachedData() { }
}

// Namespace: System.Numerics.Hashing
