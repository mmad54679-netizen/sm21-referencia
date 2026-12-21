// namespace: (global)
// kind: class
// source: dump.cs lines 368853-368870

private sealed class ExpressionBinder.ConversionFunc : MulticastDelegate // TypeDefIndex: 6531
{
	// Methods

	// RVA: 0x20B64F0 Offset: 0x20B64F0 VA: 0x20B64F0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x20B6500 Offset: 0x20B6500 VA: 0x20B6500 Slot: 12
	public virtual bool Invoke(Expr pSourceExpr, CType pSourceType, ExprClass pDestinationTypeExpr, CType pDestinationTypeForLambdaErrorReporting, bool needsExprDest, out Expr ppDestinationExpr, CONVERTTYPE flags) { }

	// RVA: 0x20B69D8 Offset: 0x20B69D8 VA: 0x20B69D8 Slot: 13
	public virtual IAsyncResult BeginInvoke(Expr pSourceExpr, CType pSourceType, ExprClass pDestinationTypeExpr, CType pDestinationTypeForLambdaErrorReporting, bool needsExprDest, out Expr ppDestinationExpr, CONVERTTYPE flags, AsyncCallback callback, object object) { }

	// RVA: 0x20B6AC0 Offset: 0x20B6AC0 VA: 0x20B6AC0 Slot: 14
	public virtual bool EndInvoke(out Expr ppDestinationExpr, IAsyncResult result) { }
}

// Namespace: 
