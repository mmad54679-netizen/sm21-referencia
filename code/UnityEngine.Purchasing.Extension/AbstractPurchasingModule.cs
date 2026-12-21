// namespace: UnityEngine.Purchasing.Extension
// kind: class
// source: dump.cs lines 353286-353337

public abstract class AbstractPurchasingModule : IPurchasingModule // TypeDefIndex: 6073
{
	// Fields
	protected IPurchasingBinder m_Binder; // 0x10

	// Methods

	// RVA: 0x2B65D1C Offset: 0x2B65D1C VA: 0x2B65D1C Slot: 4
	public void Configure(IPurchasingBinder binder) { }

	// RVA: 0x2B65D2C Offset: 0x2B65D2C VA: 0x2B65D2C
	protected void RegisterStore(string name, IStore store) { }

	// RVA: -1 Offset: -1
	protected void BindExtension<T>(T instance) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193CAA4 Offset: 0x193CAA4 VA: 0x193CAA4
	|-AbstractPurchasingModule.BindExtension<object>
	|-AbstractPurchasingModule.BindExtension<IAmazonExtensions>
	|-AbstractPurchasingModule.BindExtension<IAppleExtensions>
	|-AbstractPurchasingModule.BindExtension<IGooglePlayStoreExtensions>
	|-AbstractPurchasingModule.BindExtension<IManagedStoreExtensions>
	|-AbstractPurchasingModule.BindExtension<IMicrosoftExtensions>
	|-AbstractPurchasingModule.BindExtension<ISamsungAppsExtensions>
	|-AbstractPurchasingModule.BindExtension<ITransactionHistoryExtensions>
	|-AbstractPurchasingModule.BindExtension<IUDPExtensions>
	*/

	// RVA: -1 Offset: -1
	protected void BindConfiguration<T>(T instance) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x193C9F8 Offset: 0x193C9F8 VA: 0x193C9F8
	|-AbstractPurchasingModule.BindConfiguration<object>
	|-AbstractPurchasingModule.BindConfiguration<IAmazonConfiguration>
	|-AbstractPurchasingModule.BindConfiguration<IAndroidStoreSelection>
	|-AbstractPurchasingModule.BindConfiguration<IAppleConfiguration>
	|-AbstractPurchasingModule.BindConfiguration<IGooglePlayConfiguration>
	|-AbstractPurchasingModule.BindConfiguration<IManagedStoreConfig>
	|-AbstractPurchasingModule.BindConfiguration<IMicrosoftConfiguration>
	|-AbstractPurchasingModule.BindConfiguration<ISamsungAppsConfiguration>
	*/

	// RVA: -1 Offset: -1 Slot: 5
	public abstract void Configure();

	// RVA: 0x2B65DF4 Offset: 0x2B65DF4 VA: 0x2B65DF4
	protected void .ctor() { }
}

// Namespace: UnityEngine.Purchasing.Extension
