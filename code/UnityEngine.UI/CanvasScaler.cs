// namespace: UnityEngine.UI
// kind: class
// source: dump.cs lines 299458-299605

public class CanvasScaler : UIBehaviour // TypeDefIndex: 4757
{
	// Fields
	[TooltipAttribute] // RVA: 0xDEACAC Offset: 0xDEACAC VA: 0xDEACAC
	[SerializeField] // RVA: 0xDEACAC Offset: 0xDEACAC VA: 0xDEACAC
	private CanvasScaler.ScaleMode m_UiScaleMode; // 0x18
	[TooltipAttribute] // RVA: 0xDEACF8 Offset: 0xDEACF8 VA: 0xDEACF8
	[SerializeField] // RVA: 0xDEACF8 Offset: 0xDEACF8 VA: 0xDEACF8
	protected float m_ReferencePixelsPerUnit; // 0x1C
	[TooltipAttribute] // RVA: 0xDEAD44 Offset: 0xDEAD44 VA: 0xDEAD44
	[SerializeField] // RVA: 0xDEAD44 Offset: 0xDEAD44 VA: 0xDEAD44
	protected float m_ScaleFactor; // 0x20
	[TooltipAttribute] // RVA: 0xDEAD90 Offset: 0xDEAD90 VA: 0xDEAD90
	[SerializeField] // RVA: 0xDEAD90 Offset: 0xDEAD90 VA: 0xDEAD90
	protected Vector2 m_ReferenceResolution; // 0x24
	[TooltipAttribute] // RVA: 0xDEADDC Offset: 0xDEADDC VA: 0xDEADDC
	[SerializeField] // RVA: 0xDEADDC Offset: 0xDEADDC VA: 0xDEADDC
	protected CanvasScaler.ScreenMatchMode m_ScreenMatchMode; // 0x2C
	[TooltipAttribute] // RVA: 0xDEAE28 Offset: 0xDEAE28 VA: 0xDEAE28
	[RangeAttribute] // RVA: 0xDEAE28 Offset: 0xDEAE28 VA: 0xDEAE28
	[SerializeField] // RVA: 0xDEAE28 Offset: 0xDEAE28 VA: 0xDEAE28
	protected float m_MatchWidthOrHeight; // 0x30
	private const float kLogBase = 2;
	[TooltipAttribute] // RVA: 0xDEAE8C Offset: 0xDEAE8C VA: 0xDEAE8C
	[SerializeField] // RVA: 0xDEAE8C Offset: 0xDEAE8C VA: 0xDEAE8C
	protected CanvasScaler.Unit m_PhysicalUnit; // 0x34
	[TooltipAttribute] // RVA: 0xDEAED8 Offset: 0xDEAED8 VA: 0xDEAED8
	[SerializeField] // RVA: 0xDEAED8 Offset: 0xDEAED8 VA: 0xDEAED8
	protected float m_FallbackScreenDPI; // 0x38
	[TooltipAttribute] // RVA: 0xDEAF24 Offset: 0xDEAF24 VA: 0xDEAF24
	[SerializeField] // RVA: 0xDEAF24 Offset: 0xDEAF24 VA: 0xDEAF24
	protected float m_DefaultSpriteDPI; // 0x3C
	[TooltipAttribute] // RVA: 0xDEAF70 Offset: 0xDEAF70 VA: 0xDEAF70
	[SerializeField] // RVA: 0xDEAF70 Offset: 0xDEAF70 VA: 0xDEAF70
	protected float m_DynamicPixelsPerUnit; // 0x40
	private Canvas m_Canvas; // 0x48
	private float m_PrevScaleFactor; // 0x50
	private float m_PrevReferencePixelsPerUnit; // 0x54

	// Properties
	public CanvasScaler.ScaleMode uiScaleMode { get; set; }
	public float referencePixelsPerUnit { get; set; }
	public float scaleFactor { get; set; }
	public Vector2 referenceResolution { get; set; }
	public CanvasScaler.ScreenMatchMode screenMatchMode { get; set; }
	public float matchWidthOrHeight { get; set; }
	public CanvasScaler.Unit physicalUnit { get; set; }
	public float fallbackScreenDPI { get; set; }
	public float defaultSpriteDPI { get; set; }
	public float dynamicPixelsPerUnit { get; set; }

	// Methods

	// RVA: 0x1A69748 Offset: 0x1A69748 VA: 0x1A69748
	public CanvasScaler.ScaleMode get_uiScaleMode() { }

	// RVA: 0x1A69750 Offset: 0x1A69750 VA: 0x1A69750
	public void set_uiScaleMode(CanvasScaler.ScaleMode value) { }

	// RVA: 0x1A69758 Offset: 0x1A69758 VA: 0x1A69758
	public float get_referencePixelsPerUnit() { }

	// RVA: 0x1A69760 Offset: 0x1A69760 VA: 0x1A69760
	public void set_referencePixelsPerUnit(float value) { }

	// RVA: 0x1A69768 Offset: 0x1A69768 VA: 0x1A69768
	public float get_scaleFactor() { }

	// RVA: 0x1A69770 Offset: 0x1A69770 VA: 0x1A69770
	public void set_scaleFactor(float value) { }

	// RVA: 0x1A697F4 Offset: 0x1A697F4 VA: 0x1A697F4
	public Vector2 get_referenceResolution() { }

	// RVA: 0x1A697FC Offset: 0x1A697FC VA: 0x1A697FC
	public void set_referenceResolution(Vector2 value) { }

	// RVA: 0x1A698FC Offset: 0x1A698FC VA: 0x1A698FC
	public CanvasScaler.ScreenMatchMode get_screenMatchMode() { }

	// RVA: 0x1A69904 Offset: 0x1A69904 VA: 0x1A69904
	public void set_screenMatchMode(CanvasScaler.ScreenMatchMode value) { }

	// RVA: 0x1A6990C Offset: 0x1A6990C VA: 0x1A6990C
	public float get_matchWidthOrHeight() { }

	// RVA: 0x1A69914 Offset: 0x1A69914 VA: 0x1A69914
	public void set_matchWidthOrHeight(float value) { }

	// RVA: 0x1A6991C Offset: 0x1A6991C VA: 0x1A6991C
	public CanvasScaler.Unit get_physicalUnit() { }

	// RVA: 0x1A69924 Offset: 0x1A69924 VA: 0x1A69924
	public void set_physicalUnit(CanvasScaler.Unit value) { }

	// RVA: 0x1A6992C Offset: 0x1A6992C VA: 0x1A6992C
	public float get_fallbackScreenDPI() { }

	// RVA: 0x1A69934 Offset: 0x1A69934 VA: 0x1A69934
	public void set_fallbackScreenDPI(float value) { }

	// RVA: 0x1A6993C Offset: 0x1A6993C VA: 0x1A6993C
	public float get_defaultSpriteDPI() { }

	// RVA: 0x1A69944 Offset: 0x1A69944 VA: 0x1A69944
	public void set_defaultSpriteDPI(float value) { }

	// RVA: 0x1A699C4 Offset: 0x1A699C4 VA: 0x1A699C4
	public float get_dynamicPixelsPerUnit() { }

	// RVA: 0x1A699CC Offset: 0x1A699CC VA: 0x1A699CC
	public void set_dynamicPixelsPerUnit(float value) { }

	// RVA: 0x1A699D4 Offset: 0x1A699D4 VA: 0x1A699D4
	protected void .ctor() { }

	// RVA: 0x1A69A58 Offset: 0x1A69A58 VA: 0x1A69A58 Slot: 5
	protected override void OnEnable() { }

	// RVA: 0x1A69AC0 Offset: 0x1A69AC0 VA: 0x1A69AC0 Slot: 7
	protected override void OnDisable() { }

	// RVA: 0x1A69B88 Offset: 0x1A69B88 VA: 0x1A69B88 Slot: 17
	protected virtual void Update() { }

	// RVA: 0x1A69B98 Offset: 0x1A69B98 VA: 0x1A69B98 Slot: 18
	protected virtual void Handle() { }

	// RVA: 0x1A69CA4 Offset: 0x1A69CA4 VA: 0x1A69CA4 Slot: 19
	protected virtual void HandleWorldCanvas() { }

	// RVA: 0x1A69CD0 Offset: 0x1A69CD0 VA: 0x1A69CD0 Slot: 20
	protected virtual void HandleConstantPixelSize() { }

	// RVA: 0x1A69CFC Offset: 0x1A69CFC VA: 0x1A69CFC Slot: 21
	protected virtual void HandleScaleWithScreenSize() { }

	// RVA: 0x1A69F6C Offset: 0x1A69F6C VA: 0x1A69F6C Slot: 22
	protected virtual void HandleConstantPhysicalSize() { }

	// RVA: 0x1A69AF0 Offset: 0x1A69AF0 VA: 0x1A69AF0
	protected void SetScaleFactor(float scaleFactor) { }

	// RVA: 0x1A69B3C Offset: 0x1A69B3C VA: 0x1A69B3C
	protected void SetReferencePixelsPerUnit(float referencePixelsPerUnit) { }
}

// Namespace: 
