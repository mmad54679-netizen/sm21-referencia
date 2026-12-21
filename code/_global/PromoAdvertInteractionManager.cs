// namespace: (global)
// kind: class
// source: dump.cs lines 523239-523272

public class PromoAdvertInteractionManager // TypeDefIndex: 10226
{
	// Fields
	private Dictionary<short, PromoAdvertInteraction> promoAdvertInteractions; // 0x10

	// Methods

	// RVA: 0x1432CF8 Offset: 0x1432CF8 VA: 0x1432CF8
	public void .ctor() { }

	// RVA: 0x1433604 Offset: 0x1433604 VA: 0x1433604
	public void DontShowAdvertAgain(short promoId) { }

	// RVA: 0x1433968 Offset: 0x1433968 VA: 0x1433968
	public bool IsAdDisabledByUser(short promoId) { }

	// RVA: 0x1433A0C Offset: 0x1433A0C VA: 0x1433A0C
	public int GetNumberOfAdViews(short promoId) { }

	// RVA: 0x1433AC0 Offset: 0x1433AC0 VA: 0x1433AC0
	public void IncrementNumberOfAdViews(short promoId) { }

	// RVA: 0x1433C70 Offset: 0x1433C70 VA: 0x1433C70
	private PromoAdvertInteraction GetPromoAdvertInteractionAndCreateIfNeeded(short promoId) { }

	// RVA: 0x1433D38 Offset: 0x1433D38 VA: 0x1433D38
	private void PersistToPlayerPrefs() { }

	// RVA: 0x1433BE0 Offset: 0x1433BE0 VA: 0x1433BE0
	private void RestoreFromPlayerPrefs() { }
}

// Namespace: 
[Serializable]
