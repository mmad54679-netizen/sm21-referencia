// namespace: UnityEngine.Purchasing.Extension
// kind: interface
// source: dump.cs lines 353368-353397

public interface IPurchasingBinder // TypeDefIndex: 6076
{
	// Methods

	// RVA: -1 Offset: -1 Slot: 0
	public abstract void RegisterStore(string name, IStore store);

	// RVA: -1 Offset: -1 Slot: 1
	public abstract void RegisterExtension<T>(T instance);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-IPurchasingBinder.RegisterExtension<object>
	|-IPurchasingBinder.RegisterExtension<IAmazonExtensions>
	|-IPurchasingBinder.RegisterExtension<ISamsungAppsExtensions>
	|-IPurchasingBinder.RegisterExtension<IUDPExtensions>
	*/

	// RVA: -1 Offset: -1 Slot: 2
	public abstract void RegisterConfiguration<T>(T instance);
	/* GenericInstMethod :
	|
	|-RVA: -1 Offset: -1
	|-IPurchasingBinder.RegisterConfiguration<object>
	|-IPurchasingBinder.RegisterConfiguration<IAmazonConfiguration>
	|-IPurchasingBinder.RegisterConfiguration<ISamsungAppsConfiguration>
	*/
}

// Namespace: UnityEngine.Purchasing.Extension
