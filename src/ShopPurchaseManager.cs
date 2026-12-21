using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using SimpleJSON;
using UnityEngine;
using UnityEngine.Purchasing;

public class ShopPurchaseManager : MonoBehaviour, IStoreListener
{
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		public ShopPurchaseManager _003C_003E4__this;

		public PurchaseEventArgs args;

		public _003C_003Ec__DisplayClass11_0()
		{
			throw null;
		}
	}

	private sealed class _003C_003Ec__DisplayClass11_1
	{
		public string purchaseToken;

		public _003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals1;

		public _003C_003Ec__DisplayClass11_1()
		{
			throw null;
		}

		internal Task<string> _003CProcessPurchase_003Eb__0()
		{
			throw null;
		}
	}

	[StructLayout(3)]
	private struct _003CVerifyWithServerInAppProduct_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

		public Product product;

		public string purchaseToken;

		private TaskAwaiter<HttpResponseMessage> _003C_003Eu__1;

		private TaskAwaiter<string> _003C_003Eu__2;

		private void MoveNext()
		{
			throw null;
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			throw null;
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private IStoreController m_StoreController;

	private IExtensionProvider m_StoreExtensionProvider;

	public int curError;

	public static ShopPurchaseManager Instance;

	public void Awake()
	{
		throw null;
	}

	public void InitializePurchasing()
	{
		throw null;
	}

	private bool IsInitialized()
	{
		throw null;
	}

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		throw null;
	}

	public Dictionary<string, string> GetShopPrices()
	{
		throw null;
	}

	public Dictionary<string, decimal> GetShopPricesDecimal()
	{
		throw null;
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
		throw null;
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
	{
		throw null;
	}

	private PurchasedProductData CreateSendableProductObjectIOS(string transactionID, string productID)
	{
		throw null;
	}

	private PurchasedProductData CreateSendableProductObjectAndroid(JSONNode deepData)
	{
		throw null;
	}

	private void TrackPurchasesEvent(int purchasesMade, string productID)
	{
		throw null;
	}

	public Task<string> VerifyWithServerInAppProduct(Product product, string purchaseToken)
	{
		throw null;
	}

	public void OnPurchaseFailed(Product i, PurchaseFailureReason p)
	{
		throw null;
	}

	public bool UserAbleToPurchase(bool logs = false)
	{
		throw null;
	}

	public void PurchaseInAppProduct(string productId)
	{
		throw null;
	}

	public void PurchaseNonIAPItem(string productID, AjaxRequestUnityWebRequestCallback callback)
	{
		throw null;
	}

	public ShopPurchaseManager()
	{
		throw null;
	}
}
