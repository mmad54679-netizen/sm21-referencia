// namespace: Microsoft.CSharp.RuntimeBinder.Semantics
// kind: class
// source: dump.cs lines 373510-373755

internal abstract class ExprVisitorBase // TypeDefIndex: 6655
{
	// Methods

	// RVA: 0x1CCB1F8 Offset: 0x1CCB1F8 VA: 0x1CCB1F8
	public Expr Visit(Expr pExpr) { }

	// RVA: 0x1CCB2BC Offset: 0x1CCB2BC VA: 0x1CCB2BC
	private ExprStatement DispatchStatementList(ExprStatement expr) { }

	// RVA: 0x1CCB2B0 Offset: 0x1CCB2B0 VA: 0x1CCB2B0
	private bool IsCachedExpr(Expr pExpr, out Expr pTransformedExpr) { }

	// RVA: 0x1CCB3A4 Offset: 0x1CCB3A4 VA: 0x1CCB3A4
	private Expr CacheExprMapping(Expr pExpr, Expr pTransformedExpr) { }

	// RVA: 0x1CCB3AC Offset: 0x1CCB3AC VA: 0x1CCB3AC Slot: 4
	protected virtual Expr Dispatch(Expr pExpr) { }

	// RVA: 0x1CCBCF4 Offset: 0x1CCBCF4 VA: 0x1CCBCF4
	private void VisitChildren(Expr pExpr) { }

	// RVA: 0x1CCC2A0 Offset: 0x1CCC2A0 VA: 0x1CCC2A0 Slot: 5
	protected virtual Expr VisitEXPR(Expr pExpr) { }

	// RVA: 0x1CCC2C4 Offset: 0x1CCC2C4 VA: 0x1CCC2C4 Slot: 6
	protected virtual Expr VisitBLOCK(ExprBlock pExpr) { }

	// RVA: 0x1CCC2D0 Offset: 0x1CCC2D0 VA: 0x1CCC2D0 Slot: 7
	protected virtual Expr VisitRETURN(ExprReturn pExpr) { }

	// RVA: 0x1CCC2DC Offset: 0x1CCC2DC VA: 0x1CCC2DC Slot: 8
	protected virtual Expr VisitCLASS(ExprClass pExpr) { }

	// RVA: 0x1CCC2E8 Offset: 0x1CCC2E8 VA: 0x1CCC2E8 Slot: 9
	protected virtual Expr VisitSTMT(ExprStatement pExpr) { }

	// RVA: 0x1CCC2F4 Offset: 0x1CCC2F4 VA: 0x1CCC2F4 Slot: 10
	protected virtual Expr VisitBINOP(ExprBinOp pExpr) { }

	// RVA: 0x1CCC300 Offset: 0x1CCC300 VA: 0x1CCC300 Slot: 11
	protected virtual Expr VisitLIST(ExprList pExpr) { }

	// RVA: 0x1CCC30C Offset: 0x1CCC30C VA: 0x1CCC30C Slot: 12
	protected virtual Expr VisitASSIGNMENT(ExprAssignment pExpr) { }

	// RVA: 0x1CCC318 Offset: 0x1CCC318 VA: 0x1CCC318 Slot: 13
	protected virtual Expr VisitARRAYINDEX(ExprArrayIndex pExpr) { }

	// RVA: 0x1CCC324 Offset: 0x1CCC324 VA: 0x1CCC324 Slot: 14
	protected virtual Expr VisitUNARYOP(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC330 Offset: 0x1CCC330 VA: 0x1CCC330 Slot: 15
	protected virtual Expr VisitUSERLOGOP(ExprUserLogicalOp pExpr) { }

	// RVA: 0x1CCC33C Offset: 0x1CCC33C VA: 0x1CCC33C Slot: 16
	protected virtual Expr VisitTYPEOF(ExprTypeOf pExpr) { }

	// RVA: 0x1CCC348 Offset: 0x1CCC348 VA: 0x1CCC348 Slot: 17
	protected virtual Expr VisitCAST(ExprCast pExpr) { }

	// RVA: 0x1CCC354 Offset: 0x1CCC354 VA: 0x1CCC354 Slot: 18
	protected virtual Expr VisitUSERDEFINEDCONVERSION(ExprUserDefinedConversion pExpr) { }

	// RVA: 0x1CCC360 Offset: 0x1CCC360 VA: 0x1CCC360 Slot: 19
	protected virtual Expr VisitZEROINIT(ExprZeroInit pExpr) { }

	// RVA: 0x1CCC36C Offset: 0x1CCC36C VA: 0x1CCC36C Slot: 20
	protected virtual Expr VisitMEMGRP(ExprMemberGroup pExpr) { }

	// RVA: 0x1CCC378 Offset: 0x1CCC378 VA: 0x1CCC378 Slot: 21
	protected virtual Expr VisitCALL(ExprCall pExpr) { }

	// RVA: 0x1CCC384 Offset: 0x1CCC384 VA: 0x1CCC384 Slot: 22
	protected virtual Expr VisitPROP(ExprProperty pExpr) { }

	// RVA: 0x1CCC390 Offset: 0x1CCC390 VA: 0x1CCC390 Slot: 23
	protected virtual Expr VisitFIELD(ExprField pExpr) { }

	// RVA: 0x1CCC39C Offset: 0x1CCC39C VA: 0x1CCC39C Slot: 24
	protected virtual Expr VisitLOCAL(ExprLocal pExpr) { }

	// RVA: 0x1CCC3A8 Offset: 0x1CCC3A8 VA: 0x1CCC3A8 Slot: 25
	protected virtual Expr VisitCONSTANT(ExprConstant pExpr) { }

	// RVA: 0x1CCC3B4 Offset: 0x1CCC3B4 VA: 0x1CCC3B4 Slot: 26
	protected virtual Expr VisitMULTIGET(ExprMultiGet pExpr) { }

	// RVA: 0x1CCC3C0 Offset: 0x1CCC3C0 VA: 0x1CCC3C0 Slot: 27
	protected virtual Expr VisitMULTI(ExprMulti pExpr) { }

	// RVA: 0x1CCC3CC Offset: 0x1CCC3CC VA: 0x1CCC3CC Slot: 28
	protected virtual Expr VisitWRAP(ExprWrap pExpr) { }

	// RVA: 0x1CCC3D8 Offset: 0x1CCC3D8 VA: 0x1CCC3D8 Slot: 29
	protected virtual Expr VisitCONCAT(ExprConcat pExpr) { }

	// RVA: 0x1CCC3E4 Offset: 0x1CCC3E4 VA: 0x1CCC3E4 Slot: 30
	protected virtual Expr VisitARRINIT(ExprArrayInit pExpr) { }

	// RVA: 0x1CCC3F0 Offset: 0x1CCC3F0 VA: 0x1CCC3F0 Slot: 31
	protected virtual Expr VisitBOUNDLAMBDA(ExprBoundLambda pExpr) { }

	// RVA: 0x1CCC3FC Offset: 0x1CCC3FC VA: 0x1CCC3FC Slot: 32
	protected virtual Expr VisitHOISTEDLOCALEXPR(ExprHoistedLocalExpr pExpr) { }

	// RVA: 0x1CCC408 Offset: 0x1CCC408 VA: 0x1CCC408 Slot: 33
	protected virtual Expr VisitFIELDINFO(ExprFieldInfo pExpr) { }

	// RVA: 0x1CCC414 Offset: 0x1CCC414 VA: 0x1CCC414 Slot: 34
	protected virtual Expr VisitMETHODINFO(ExprMethodInfo pExpr) { }

	// RVA: 0x1CCC420 Offset: 0x1CCC420 VA: 0x1CCC420 Slot: 35
	protected virtual Expr VisitEQUALS(ExprBinOp pExpr) { }

	// RVA: 0x1CCC42C Offset: 0x1CCC42C VA: 0x1CCC42C Slot: 36
	protected virtual Expr VisitCOMPARE(ExprBinOp pExpr) { }

	// RVA: 0x1CCC438 Offset: 0x1CCC438 VA: 0x1CCC438 Slot: 37
	protected virtual Expr VisitEQ(ExprBinOp pExpr) { }

	// RVA: 0x1CCC444 Offset: 0x1CCC444 VA: 0x1CCC444 Slot: 38
	protected virtual Expr VisitNE(ExprBinOp pExpr) { }

	// RVA: 0x1CCC450 Offset: 0x1CCC450 VA: 0x1CCC450 Slot: 39
	protected virtual Expr VisitLE(ExprBinOp pExpr) { }

	// RVA: 0x1CCC45C Offset: 0x1CCC45C VA: 0x1CCC45C Slot: 40
	protected virtual Expr VisitGE(ExprBinOp pExpr) { }

	// RVA: 0x1CCC468 Offset: 0x1CCC468 VA: 0x1CCC468 Slot: 41
	protected virtual Expr VisitADD(ExprBinOp pExpr) { }

	// RVA: 0x1CCC474 Offset: 0x1CCC474 VA: 0x1CCC474 Slot: 42
	protected virtual Expr VisitSUB(ExprBinOp pExpr) { }

	// RVA: 0x1CCC480 Offset: 0x1CCC480 VA: 0x1CCC480 Slot: 43
	protected virtual Expr VisitDIV(ExprBinOp pExpr) { }

	// RVA: 0x1CCC48C Offset: 0x1CCC48C VA: 0x1CCC48C Slot: 44
	protected virtual Expr VisitBITAND(ExprBinOp pExpr) { }

	// RVA: 0x1CCC498 Offset: 0x1CCC498 VA: 0x1CCC498 Slot: 45
	protected virtual Expr VisitBITOR(ExprBinOp pExpr) { }

	// RVA: 0x1CCC4A4 Offset: 0x1CCC4A4 VA: 0x1CCC4A4 Slot: 46
	protected virtual Expr VisitLSHIFT(ExprBinOp pExpr) { }

	// RVA: 0x1CCC4B0 Offset: 0x1CCC4B0 VA: 0x1CCC4B0 Slot: 47
	protected virtual Expr VisitLOGAND(ExprBinOp pExpr) { }

	// RVA: 0x1CCC4BC Offset: 0x1CCC4BC VA: 0x1CCC4BC Slot: 48
	protected virtual Expr VisitSEQUENCE(ExprBinOp pExpr) { }

	// RVA: 0x1CCC4C8 Offset: 0x1CCC4C8 VA: 0x1CCC4C8 Slot: 49
	protected virtual Expr VisitSAVE(ExprBinOp pExpr) { }

	// RVA: 0x1CCC4D4 Offset: 0x1CCC4D4 VA: 0x1CCC4D4 Slot: 50
	protected virtual Expr VisitINDIR(ExprBinOp pExpr) { }

	// RVA: 0x1CCC4E0 Offset: 0x1CCC4E0 VA: 0x1CCC4E0 Slot: 51
	protected virtual Expr VisitSTRINGEQ(ExprBinOp pExpr) { }

	// RVA: 0x1CCC4EC Offset: 0x1CCC4EC VA: 0x1CCC4EC Slot: 52
	protected virtual Expr VisitDELEGATEEQ(ExprBinOp pExpr) { }

	// RVA: 0x1CCC4F8 Offset: 0x1CCC4F8 VA: 0x1CCC4F8 Slot: 53
	protected virtual Expr VisitDELEGATEADD(ExprBinOp pExpr) { }

	// RVA: 0x1CCC504 Offset: 0x1CCC504 VA: 0x1CCC504 Slot: 54
	protected virtual Expr VisitLT(ExprBinOp pExpr) { }

	// RVA: 0x1CCC510 Offset: 0x1CCC510 VA: 0x1CCC510 Slot: 55
	protected virtual Expr VisitMUL(ExprBinOp pExpr) { }

	// RVA: 0x1CCC51C Offset: 0x1CCC51C VA: 0x1CCC51C Slot: 56
	protected virtual Expr VisitBITXOR(ExprBinOp pExpr) { }

	// RVA: 0x1CCC528 Offset: 0x1CCC528 VA: 0x1CCC528 Slot: 57
	protected virtual Expr VisitRSHIFT(ExprBinOp pExpr) { }

	// RVA: 0x1CCC534 Offset: 0x1CCC534 VA: 0x1CCC534 Slot: 58
	protected virtual Expr VisitLOGOR(ExprBinOp pExpr) { }

	// RVA: 0x1CCC540 Offset: 0x1CCC540 VA: 0x1CCC540 Slot: 59
	protected virtual Expr VisitSEQREV(ExprBinOp pExpr) { }

	// RVA: 0x1CCC54C Offset: 0x1CCC54C VA: 0x1CCC54C Slot: 60
	protected virtual Expr VisitSTRINGNE(ExprBinOp pExpr) { }

	// RVA: 0x1CCC558 Offset: 0x1CCC558 VA: 0x1CCC558 Slot: 61
	protected virtual Expr VisitDELEGATENE(ExprBinOp pExpr) { }

	// RVA: 0x1CCC564 Offset: 0x1CCC564 VA: 0x1CCC564 Slot: 62
	protected virtual Expr VisitGT(ExprBinOp pExpr) { }

	// RVA: 0x1CCC570 Offset: 0x1CCC570 VA: 0x1CCC570 Slot: 63
	protected virtual Expr VisitMOD(ExprBinOp pExpr) { }

	// RVA: 0x1CCC57C Offset: 0x1CCC57C VA: 0x1CCC57C Slot: 64
	protected virtual Expr VisitSWAP(ExprBinOp pExpr) { }

	// RVA: 0x1CCC588 Offset: 0x1CCC588 VA: 0x1CCC588 Slot: 65
	protected virtual Expr VisitDELEGATESUB(ExprBinOp pExpr) { }

	// RVA: 0x1CCC594 Offset: 0x1CCC594 VA: 0x1CCC594 Slot: 66
	protected virtual Expr VisitTRUE(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC5A4 Offset: 0x1CCC5A4 VA: 0x1CCC5A4 Slot: 67
	protected virtual Expr VisitINC(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC5B4 Offset: 0x1CCC5B4 VA: 0x1CCC5B4 Slot: 68
	protected virtual Expr VisitLOGNOT(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC5C4 Offset: 0x1CCC5C4 VA: 0x1CCC5C4 Slot: 69
	protected virtual Expr VisitNEG(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC5D4 Offset: 0x1CCC5D4 VA: 0x1CCC5D4 Slot: 70
	protected virtual Expr VisitBITNOT(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC5E4 Offset: 0x1CCC5E4 VA: 0x1CCC5E4 Slot: 71
	protected virtual Expr VisitADDR(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC5F4 Offset: 0x1CCC5F4 VA: 0x1CCC5F4 Slot: 72
	protected virtual Expr VisitDECIMALNEG(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC604 Offset: 0x1CCC604 VA: 0x1CCC604 Slot: 73
	protected virtual Expr VisitDECIMALDEC(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC614 Offset: 0x1CCC614 VA: 0x1CCC614 Slot: 74
	protected virtual Expr VisitFALSE(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC624 Offset: 0x1CCC624 VA: 0x1CCC624 Slot: 75
	protected virtual Expr VisitDEC(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC634 Offset: 0x1CCC634 VA: 0x1CCC634 Slot: 76
	protected virtual Expr VisitUPLUS(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC644 Offset: 0x1CCC644 VA: 0x1CCC644 Slot: 77
	protected virtual Expr VisitDECIMALINC(ExprUnaryOp pExpr) { }

	// RVA: 0x1CCC654 Offset: 0x1CCC654 VA: 0x1CCC654
	protected void .ctor() { }
}

// Namespace: Microsoft.CSharp.RuntimeBinder.Semantics
