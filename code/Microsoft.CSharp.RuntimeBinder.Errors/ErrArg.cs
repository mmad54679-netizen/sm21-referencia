// namespace: Microsoft.CSharp.RuntimeBinder.Errors
// kind: class
// source: dump.cs lines 375410-375479

internal class ErrArg // TypeDefIndex: 6702
{
	// Fields
	public ErrArgKind eak; // 0x10
	public ErrArgFlags eaf; // 0x14
	internal MessageID ids; // 0x18
	internal int n; // 0x1C
	internal SYMKIND sk; // 0x20
	internal Name name; // 0x28
	internal Symbol sym; // 0x30
	internal string psz; // 0x38
	internal CType pType; // 0x40
	internal MethPropWithInstMemo mpwiMemo; // 0x48
	internal SymWithTypeMemo swtMemo; // 0x50

	// Methods

	// RVA: 0x1B8643C Offset: 0x1B8643C VA: 0x1B8643C
	public void .ctor() { }

	// RVA: 0x1B86444 Offset: 0x1B86444 VA: 0x1B86444
	public void .ctor(int n) { }

	// RVA: 0x1B86474 Offset: 0x1B86474 VA: 0x1B86474
	public void .ctor(Name name) { }

	// RVA: 0x1B864AC Offset: 0x1B864AC VA: 0x1B864AC
	public void .ctor(string psz) { }

	// RVA: 0x1B864E4 Offset: 0x1B864E4 VA: 0x1B864E4
	public void .ctor(CType pType) { }

	// RVA: 0x1B8651C Offset: 0x1B8651C VA: 0x1B8651C
	public void .ctor(CType pType, ErrArgFlags eaf) { }

	// RVA: 0x1B8655C Offset: 0x1B8655C VA: 0x1B8655C
	public void .ctor(Symbol pSym) { }

	// RVA: 0x1B86594 Offset: 0x1B86594 VA: 0x1B86594
	private void .ctor(Symbol pSym, ErrArgFlags eaf) { }

	// RVA: 0x1B865D4 Offset: 0x1B865D4 VA: 0x1B865D4
	public void .ctor(SymWithType swt) { }

	// RVA: 0x1B86684 Offset: 0x1B86684 VA: 0x1B86684
	public void .ctor(MethPropWithInst mpwi) { }

	// RVA: 0x1B86744 Offset: 0x1B86744 VA: 0x1B86744
	public static ErrArg op_Implicit(int n) { }

	// RVA: 0x1B867AC Offset: 0x1B867AC VA: 0x1B867AC
	public static ErrArg op_Implicit(CType type) { }

	// RVA: 0x1B8681C Offset: 0x1B8681C VA: 0x1B8681C
	public static ErrArg op_Implicit(string psz) { }

	// RVA: 0x1B8688C Offset: 0x1B8688C VA: 0x1B8688C
	public static ErrArg op_Implicit(Name name) { }

	// RVA: 0x1B868FC Offset: 0x1B868FC VA: 0x1B868FC
	public static ErrArg op_Implicit(Symbol pSym) { }

	// RVA: 0x1B8696C Offset: 0x1B8696C VA: 0x1B8696C
	public static ErrArg op_Implicit(SymWithType swt) { }

	// RVA: 0x1B869CC Offset: 0x1B869CC VA: 0x1B869CC
	public static ErrArg op_Implicit(MethPropWithInst mpwi) { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Errors
