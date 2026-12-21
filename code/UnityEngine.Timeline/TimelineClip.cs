// namespace: UnityEngine.Timeline
// kind: class
// source: dump.cs lines 348893-349258

public class TimelineClip : ICurvesOwner, ISerializationCallbackReceiver // TypeDefIndex: 5945
{
	// Fields
	private const int k_LatestVersion = 1;
	[SerializeField] // RVA: 0xE02F1C Offset: 0xE02F1C VA: 0xE02F1C
	[HideInInspector] // RVA: 0xE02F1C Offset: 0xE02F1C VA: 0xE02F1C
	private int m_Version; // 0x10
	public static readonly ClipCaps kDefaultClipCaps; // 0x0
	public static readonly float kDefaultClipDurationInSeconds; // 0x4
	public static readonly double kTimeScaleMin; // 0x8
	public static readonly double kTimeScaleMax; // 0x10
	internal static readonly string kDefaultCurvesName; // 0x18
	internal static readonly double kMinDuration; // 0x20
	internal static readonly double kMaxTimeValue; // 0x28
	[SerializeField] // RVA: 0xE02F54 Offset: 0xE02F54 VA: 0xE02F54
	private double m_Start; // 0x18
	[SerializeField] // RVA: 0xE02F64 Offset: 0xE02F64 VA: 0xE02F64
	private double m_ClipIn; // 0x20
	[SerializeField] // RVA: 0xE02F74 Offset: 0xE02F74 VA: 0xE02F74
	private Object m_Asset; // 0x28
	[SerializeField] // RVA: 0xE02F84 Offset: 0xE02F84 VA: 0xE02F84
	[FormerlySerializedAsAttribute] // RVA: 0xE02F84 Offset: 0xE02F84 VA: 0xE02F84
	private double m_Duration; // 0x30
	[SerializeField] // RVA: 0xE02FD0 Offset: 0xE02FD0 VA: 0xE02FD0
	private double m_TimeScale; // 0x38
	[SerializeField] // RVA: 0xE02FE0 Offset: 0xE02FE0 VA: 0xE02FE0
	private TrackAsset m_ParentTrack; // 0x40
	[SerializeField] // RVA: 0xE02FF0 Offset: 0xE02FF0 VA: 0xE02FF0
	private double m_EaseInDuration; // 0x48
	[SerializeField] // RVA: 0xE03000 Offset: 0xE03000 VA: 0xE03000
	private double m_EaseOutDuration; // 0x50
	[SerializeField] // RVA: 0xE03010 Offset: 0xE03010 VA: 0xE03010
	private double m_BlendInDuration; // 0x58
	[SerializeField] // RVA: 0xE03020 Offset: 0xE03020 VA: 0xE03020
	private double m_BlendOutDuration; // 0x60
	[SerializeField] // RVA: 0xE03030 Offset: 0xE03030 VA: 0xE03030
	private AnimationCurve m_MixInCurve; // 0x68
	[SerializeField] // RVA: 0xE03040 Offset: 0xE03040 VA: 0xE03040
	private AnimationCurve m_MixOutCurve; // 0x70
	[SerializeField] // RVA: 0xE03050 Offset: 0xE03050 VA: 0xE03050
	private TimelineClip.BlendCurveMode m_BlendInCurveMode; // 0x78
	[SerializeField] // RVA: 0xE03060 Offset: 0xE03060 VA: 0xE03060
	private TimelineClip.BlendCurveMode m_BlendOutCurveMode; // 0x7C
	[SerializeField] // RVA: 0xE03070 Offset: 0xE03070 VA: 0xE03070
	private List<string> m_ExposedParameterNames; // 0x80
	[SerializeField] // RVA: 0xE03080 Offset: 0xE03080 VA: 0xE03080
	private AnimationClip m_AnimationCurves; // 0x88
	[SerializeField] // RVA: 0xE03090 Offset: 0xE03090 VA: 0xE03090
	private bool m_Recordable; // 0x90
	[SerializeField] // RVA: 0xE030A0 Offset: 0xE030A0 VA: 0xE030A0
	private TimelineClip.ClipExtrapolation m_PostExtrapolationMode; // 0x94
	[SerializeField] // RVA: 0xE030B0 Offset: 0xE030B0 VA: 0xE030B0
	private TimelineClip.ClipExtrapolation m_PreExtrapolationMode; // 0x98
	[SerializeField] // RVA: 0xE030C0 Offset: 0xE030C0 VA: 0xE030C0
	private double m_PostExtrapolationTime; // 0xA0
	[SerializeField] // RVA: 0xE030D0 Offset: 0xE030D0 VA: 0xE030D0
	private double m_PreExtrapolationTime; // 0xA8
	[SerializeField] // RVA: 0xE030E0 Offset: 0xE030E0 VA: 0xE030E0
	private string m_DisplayName; // 0xB0

	// Properties
	public bool hasPreExtrapolation { get; }
	public bool hasPostExtrapolation { get; }
	public double timeScale { get; set; }
	public double start { get; set; }
	public double duration { get; set; }
	public double end { get; }
	public double clipIn { get; set; }
	public string displayName { get; set; }
	public double clipAssetDuration { get; }
	public AnimationClip curves { get; set; }
	private string UnityEngine.Timeline.ICurvesOwner.defaultCurvesName { get; }
	public bool hasCurves { get; }
	public Object asset { get; set; }
	private Object UnityEngine.Timeline.ICurvesOwner.assetOwner { get; }
	private TrackAsset UnityEngine.Timeline.ICurvesOwner.targetTrack { get; }
	[ObsoleteAttribute] // RVA: 0xE0438C Offset: 0xE0438C VA: 0xE0438C
	public Object underlyingAsset { get; set; }
	public TrackAsset parentTrack { get; set; }
	public double easeInDuration { get; set; }
	public double easeOutDuration { get; set; }
	[ObsoleteAttribute] // RVA: 0xE043C8 Offset: 0xE043C8 VA: 0xE043C8
	public double eastOutTime { get; }
	public double easeOutTime { get; }
	public double blendInDuration { get; set; }
	public double blendOutDuration { get; set; }
	public TimelineClip.BlendCurveMode blendInCurveMode { get; set; }
	public TimelineClip.BlendCurveMode blendOutCurveMode { get; set; }
	public bool hasBlendIn { get; }
	public bool hasBlendOut { get; }
	public AnimationCurve mixInCurve { get; set; }
	public float mixInPercentage { get; }
	public double mixInDuration { get; }
	public AnimationCurve mixOutCurve { get; set; }
	public double mixOutTime { get; }
	public double mixOutDuration { get; }
	public float mixOutPercentage { get; }
	public bool recordable { get; set; }
	[ObsoleteAttribute] // RVA: 0xE04404 Offset: 0xE04404 VA: 0xE04404
	public List<string> exposedParameters { get; }
	public ClipCaps clipCaps { get; }
	public AnimationClip animationClip { get; }
	public TimelineClip.ClipExtrapolation postExtrapolationMode { get; set; }
	public TimelineClip.ClipExtrapolation preExtrapolationMode { get; set; }
	public double extrapolatedStart { get; }
	public double extrapolatedDuration { get; }

	// Methods

	// RVA: 0x1E57B88 Offset: 0x1E57B88 VA: 0x1E57B88
	private void UpgradeToLatestVersion() { }

	// RVA: 0x1E57BA0 Offset: 0x1E57BA0 VA: 0x1E57BA0
	internal void .ctor(TrackAsset parent) { }

	// RVA: 0x1E57CFC Offset: 0x1E57CFC VA: 0x1E57CFC
	public bool get_hasPreExtrapolation() { }

	// RVA: 0x1E57D1C Offset: 0x1E57D1C VA: 0x1E57D1C
	public bool get_hasPostExtrapolation() { }

	// RVA: 0x1E47A14 Offset: 0x1E47A14 VA: 0x1E47A14
	public double get_timeScale() { }

	// RVA: 0x1E57D3C Offset: 0x1E57D3C VA: 0x1E57D3C
	public void set_timeScale(double value) { }

	// RVA: 0x1E57E34 Offset: 0x1E57E34 VA: 0x1E57E34
	public double get_start() { }

	// RVA: 0x1E440F8 Offset: 0x1E440F8 VA: 0x1E440F8
	public void set_start(double value) { }

	// RVA: 0x1E57F9C Offset: 0x1E57F9C VA: 0x1E57F9C Slot: 6
	public double get_duration() { }

	// RVA: 0x1E44208 Offset: 0x1E44208 VA: 0x1E44208
	public void set_duration(double value) { }

	// RVA: 0x1E4D50C Offset: 0x1E4D50C VA: 0x1E4D50C
	public double get_end() { }

	// RVA: 0x1E50518 Offset: 0x1E50518 VA: 0x1E50518
	public double get_clipIn() { }

	// RVA: 0x1E57FA4 Offset: 0x1E57FA4 VA: 0x1E57FA4
	public void set_clipIn(double value) { }

	// RVA: 0x1E58098 Offset: 0x1E58098 VA: 0x1E58098
	public string get_displayName() { }

	// RVA: 0x1E580A0 Offset: 0x1E580A0 VA: 0x1E580A0
	public void set_displayName(string value) { }

	// RVA: 0x1E580A8 Offset: 0x1E580A8 VA: 0x1E580A8
	public double get_clipAssetDuration() { }

	// RVA: 0x1E58178 Offset: 0x1E58178 VA: 0x1E58178 Slot: 4
	public AnimationClip get_curves() { }

	// RVA: 0x1E58180 Offset: 0x1E58180 VA: 0x1E58180
	internal void set_curves(AnimationClip value) { }

	// RVA: 0x1E58188 Offset: 0x1E58188 VA: 0x1E58188 Slot: 8
	private string UnityEngine.Timeline.ICurvesOwner.get_defaultCurvesName() { }

	// RVA: 0x1E581F0 Offset: 0x1E581F0 VA: 0x1E581F0 Slot: 5
	public bool get_hasCurves() { }

	// RVA: 0x1E5828C Offset: 0x1E5828C VA: 0x1E5828C Slot: 9
	public Object get_asset() { }

	// RVA: 0x1E58294 Offset: 0x1E58294 VA: 0x1E58294
	public void set_asset(Object value) { }

	// RVA: 0x1E5829C Offset: 0x1E5829C VA: 0x1E5829C Slot: 10
	private Object UnityEngine.Timeline.ICurvesOwner.get_assetOwner() { }

	// RVA: 0x1E582A4 Offset: 0x1E582A4 VA: 0x1E582A4 Slot: 11
	private TrackAsset UnityEngine.Timeline.ICurvesOwner.get_targetTrack() { }

	// RVA: 0x1E582AC Offset: 0x1E582AC VA: 0x1E582AC
	public Object get_underlyingAsset() { }

	// RVA: 0x1E582B4 Offset: 0x1E582B4 VA: 0x1E582B4
	public void set_underlyingAsset(Object value) { }

	// RVA: 0x1E582B8 Offset: 0x1E582B8 VA: 0x1E582B8
	public TrackAsset get_parentTrack() { }

	// RVA: 0x1E57BE0 Offset: 0x1E57BE0 VA: 0x1E57BE0
	public void set_parentTrack(TrackAsset value) { }

	// RVA: 0x1E582C0 Offset: 0x1E582C0 VA: 0x1E582C0
	public double get_easeInDuration() { }

	// RVA: 0x1E5837C Offset: 0x1E5837C VA: 0x1E5837C
	public void set_easeInDuration(double value) { }

	// RVA: 0x1E58474 Offset: 0x1E58474 VA: 0x1E58474
	public double get_easeOutDuration() { }

	// RVA: 0x1E58530 Offset: 0x1E58530 VA: 0x1E58530
	public void set_easeOutDuration(double value) { }

	// RVA: 0x1E58628 Offset: 0x1E58628 VA: 0x1E58628
	public double get_eastOutTime() { }

	// RVA: 0x1E58660 Offset: 0x1E58660 VA: 0x1E58660
	public double get_easeOutTime() { }

	// RVA: 0x1E58698 Offset: 0x1E58698 VA: 0x1E58698
	public double get_blendInDuration() { }

	// RVA: 0x1E586D0 Offset: 0x1E586D0 VA: 0x1E586D0
	public void set_blendInDuration(double value) { }

	// RVA: 0x1E58778 Offset: 0x1E58778 VA: 0x1E58778
	public double get_blendOutDuration() { }

	// RVA: 0x1E587B0 Offset: 0x1E587B0 VA: 0x1E587B0
	public void set_blendOutDuration(double value) { }

	// RVA: 0x1E58858 Offset: 0x1E58858 VA: 0x1E58858
	public TimelineClip.BlendCurveMode get_blendInCurveMode() { }

	// RVA: 0x1E58860 Offset: 0x1E58860 VA: 0x1E58860
	public void set_blendInCurveMode(TimelineClip.BlendCurveMode value) { }

	// RVA: 0x1E58868 Offset: 0x1E58868 VA: 0x1E58868
	public TimelineClip.BlendCurveMode get_blendOutCurveMode() { }

	// RVA: 0x1E58870 Offset: 0x1E58870 VA: 0x1E58870
	public void set_blendOutCurveMode(TimelineClip.BlendCurveMode value) { }

	// RVA: 0x1E58878 Offset: 0x1E58878 VA: 0x1E58878
	public bool get_hasBlendIn() { }

	// RVA: 0x1E588BC Offset: 0x1E588BC VA: 0x1E588BC
	public bool get_hasBlendOut() { }

	// RVA: 0x1E58900 Offset: 0x1E58900 VA: 0x1E58900
	public AnimationCurve get_mixInCurve() { }

	// RVA: 0x1E589B4 Offset: 0x1E589B4 VA: 0x1E589B4
	public void set_mixInCurve(AnimationCurve value) { }

	// RVA: 0x1E589BC Offset: 0x1E589BC VA: 0x1E589BC
	public float get_mixInPercentage() { }

	// RVA: 0x1E589E8 Offset: 0x1E589E8 VA: 0x1E589E8
	public double get_mixInDuration() { }

	// RVA: 0x1E58A20 Offset: 0x1E58A20 VA: 0x1E58A20
	public AnimationCurve get_mixOutCurve() { }

	// RVA: 0x1E58AD4 Offset: 0x1E58AD4 VA: 0x1E58AD4
	public void set_mixOutCurve(AnimationCurve value) { }

	// RVA: 0x1E58ADC Offset: 0x1E58ADC VA: 0x1E58ADC
	public double get_mixOutTime() { }

	// RVA: 0x1E58B14 Offset: 0x1E58B14 VA: 0x1E58B14
	public double get_mixOutDuration() { }

	// RVA: 0x1E58B4C Offset: 0x1E58B4C VA: 0x1E58B4C
	public float get_mixOutPercentage() { }

	// RVA: 0x1E58B78 Offset: 0x1E58B78 VA: 0x1E58B78
	public bool get_recordable() { }

	// RVA: 0x1E58B80 Offset: 0x1E58B80 VA: 0x1E58B80
	internal void set_recordable(bool value) { }

	// RVA: 0x1E58B8C Offset: 0x1E58B8C VA: 0x1E58B8C
	public List<string> get_exposedParameters() { }

	// RVA: 0x1E54E44 Offset: 0x1E54E44 VA: 0x1E54E44
	public ClipCaps get_clipCaps() { }

	// RVA: 0x1E58C00 Offset: 0x1E58C00 VA: 0x1E58C00
	internal int Hash() { }

	// RVA: 0x1E509A8 Offset: 0x1E509A8 VA: 0x1E509A8
	public float EvaluateMixOut(double time) { }

	// RVA: 0x1E50828 Offset: 0x1E50828 VA: 0x1E50828
	public float EvaluateMixIn(double time) { }

	// RVA: 0x1E5899C Offset: 0x1E5899C VA: 0x1E5899C
	private static AnimationCurve GetDefaultMixInCurve() { }

	// RVA: 0x1E58ABC Offset: 0x1E58ABC VA: 0x1E58ABC
	private static AnimationCurve GetDefaultMixOutCurve() { }

	// RVA: 0x1E50AF0 Offset: 0x1E50AF0 VA: 0x1E50AF0
	public double ToLocalTime(double time) { }

	// RVA: 0x1E58DE8 Offset: 0x1E58DE8 VA: 0x1E58DE8
	public double ToLocalTimeUnbound(double time) { }

	// RVA: 0x1E58E38 Offset: 0x1E58E38 VA: 0x1E58E38
	internal double FromLocalTimeUnbound(double time) { }

	// RVA: 0x1E58E80 Offset: 0x1E58E80 VA: 0x1E58E80
	public AnimationClip get_animationClip() { }

	// RVA: 0x1E57E3C Offset: 0x1E57E3C VA: 0x1E57E3C
	private static double SanitizeTimeValue(double value, double defaultValue) { }

	// RVA: 0x1E4D51C Offset: 0x1E4D51C VA: 0x1E4D51C
	public TimelineClip.ClipExtrapolation get_postExtrapolationMode() { }

	// RVA: 0x1E4434C Offset: 0x1E4434C VA: 0x1E4434C
	internal void set_postExtrapolationMode(TimelineClip.ClipExtrapolation value) { }

	// RVA: 0x1E58F8C Offset: 0x1E58F8C VA: 0x1E58F8C
	public TimelineClip.ClipExtrapolation get_preExtrapolationMode() { }

	// RVA: 0x1E44308 Offset: 0x1E44308 VA: 0x1E44308
	internal void set_preExtrapolationMode(TimelineClip.ClipExtrapolation value) { }

	// RVA: 0x1E58FC8 Offset: 0x1E58FC8 VA: 0x1E58FC8
	internal void SetPostExtrapolationTime(double time) { }

	// RVA: 0x1E58FD0 Offset: 0x1E58FD0 VA: 0x1E58FD0
	internal void SetPreExtrapolationTime(double time) { }

	// RVA: 0x1E58FD8 Offset: 0x1E58FD8 VA: 0x1E58FD8
	public bool IsExtrapolatedTime(double sequenceTime) { }

	// RVA: 0x1E507D4 Offset: 0x1E507D4 VA: 0x1E507D4
	public bool IsPreExtrapolatedTime(double sequenceTime) { }

	// RVA: 0x1E5094C Offset: 0x1E5094C VA: 0x1E5094C
	public bool IsPostExtrapolatedTime(double sequenceTime) { }

	// RVA: 0x1E50324 Offset: 0x1E50324 VA: 0x1E50324
	public double get_extrapolatedStart() { }

	// RVA: 0x1E47B04 Offset: 0x1E47B04 VA: 0x1E47B04
	public double get_extrapolatedDuration() { }

	// RVA: 0x1E58CBC Offset: 0x1E58CBC VA: 0x1E58CBC
	private static double GetExtrapolatedTime(double time, TimelineClip.ClipExtrapolation mode, double duration) { }

	// RVA: 0x1E59064 Offset: 0x1E59064 VA: 0x1E59064 Slot: 7
	public void CreateCurves(string curvesClipName) { }

	// RVA: 0x1E5913C Offset: 0x1E5913C VA: 0x1E5913C Slot: 12
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x1E59148 Offset: 0x1E59148 VA: 0x1E59148 Slot: 13
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	// RVA: 0x1E59160 Offset: 0x1E59160 VA: 0x1E59160 Slot: 3
	public override string ToString() { }

	// RVA: 0x1E57E30 Offset: 0x1E57E30 VA: 0x1E57E30
	private void UpdateDirty(double oldValue, double newValue) { }

	// RVA: 0x1E59328 Offset: 0x1E59328 VA: 0x1E59328
	private static void .cctor() { }
}

// Namespace: 
