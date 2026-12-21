// namespace: (global)
// kind: class
// source: dump.cs lines 523128-523206

public class PromoAdvertController : MonoBehaviour // TypeDefIndex: 10223
{
	// Fields
	private static PromoAdvertController instance; // 0x0
	private PromoAdvertController.PromoAdvertConfig config; // 0x18
	private List<PromoAdvert> promoAdverts; // 0x20
	private List<PromoAdvert> disabledPromoAdverts; // 0x28
	private PromoAdvertInteractionManager promoAdInteractionManager; // 0x30

	// Properties
	public short Config { set; }

	// Methods

	// RVA: 0x1432B0C Offset: 0x1432B0C VA: 0x1432B0C
	public void set_Config(short value) { }

	// RVA: 0x1432B18 Offset: 0x1432B18 VA: 0x1432B18
	public static PromoAdvertController GetInstance() { }

	// RVA: 0x1432B68 Offset: 0x1432B68 VA: 0x1432B68
	public void Awake() { }

	// RVA: 0x1432D70 Offset: 0x1432D70 VA: 0x1432D70
	public void StorePromoAdvertsFromBackend() { }

	// RVA: 0x1433110 Offset: 0x1433110 VA: 0x1433110
	public void ShowPromoAdvertAndIncrementViewCountIfApplicable() { }

	// RVA: 0x143355C Offset: 0x143355C VA: 0x143355C
	public void DontShowAdvertAgain(short promoId) { }

	// RVA: 0x1433838 Offset: 0x1433838 VA: 0x1433838
	public bool IsDontShowAgainButtonEnabled(PromoAdvert promoAdvert) { }

	// RVA: 0x1433900 Offset: 0x1433900 VA: 0x1433900
	public void ForceShowPromoModalIfExists(short promoId) { }

	// RVA: 0x1433938 Offset: 0x1433938 VA: 0x1433938
	private bool IsDisabedForNewUsers() { }

	// RVA: 0x1433948 Offset: 0x1433948 VA: 0x1433948
	private bool ShowAdsOnAppLaunch() { }

	// RVA: 0x1433958 Offset: 0x1433958 VA: 0x1433958
	private bool ShowAdsOnLoadOrNewGame() { }

	// RVA: 0x1432F9C Offset: 0x1432F9C VA: 0x1432F9C
	private PromoAdvert CreatePromoAdvertFromJSON(PromoAdDatum promoAd) { }

	// RVA: 0x1433768 Offset: 0x1433768 VA: 0x1433768
	private void RemovePromoAdvertFromList(short promoId) { }

	// RVA: 0x1433638 Offset: 0x1433638 VA: 0x1433638
	private PromoAdvert GetPromoAdvert(short promoId) { }

	// RVA: 0x14330F8 Offset: 0x14330F8 VA: 0x14330F8
	private bool IsAdDisabledByUser(short promoId) { }

	// RVA: 0x14338E8 Offset: 0x14338E8 VA: 0x14338E8
	private int GetNumberOfAdViews(short promoId) { }

	// RVA: 0x1433AA8 Offset: 0x1433AA8 VA: 0x1433AA8
	private void IncrementNumberOfAdViews(short promoId) { }

	// RVA: 0x14331A4 Offset: 0x14331A4 VA: 0x14331A4
	private bool IsShowingPromoAdvertsApplicable() { }

	// RVA: 0x143334C Offset: 0x143334C VA: 0x143334C
	private PromoAdvert PickRandomPromoAdvertFromWeights() { }

	// RVA: 0x14332C0 Offset: 0x14332C0 VA: 0x14332C0
	private void ShowPromoAdvertAndIncrementViewCount(PromoAdvert promoAdvert) { }

	// RVA: 0x1433B20 Offset: 0x1433B20 VA: 0x1433B20
	public void .ctor() { }
}

// Namespace: 
