using UnityEngine;

public class APaymentHelper
{
	public class PayResult
	{
		public const string PAY_SUCCESS = "0";

		public const string PAY_FAILURE = "1";

		public const string PAY_ORDER_NO = "2";

		public PayResult()
		{
			throw null;
		}
	}

	public class LoginResult
	{
		public const string LOGOUT = "0";

		public const string LOGIN_SUCCESS = "1";

		public const string LOGIN_FAILED = "2";

		public LoginResult()
		{
			throw null;
		}
	}

	public class ExitResult
	{
		public const string SDKEXIT = "0";

		public const string SDKEXIT_NO_PROVIDE = "1";

		public ExitResult()
		{
			throw null;
		}
	}

	private AndroidJavaClass klass;

	private static APaymentHelper _instance;

	public static APaymentHelper Instance
	{
		get
		{
			throw null;
		}
	}

	public void Init()
	{
		throw null;
	}

	public void Pay(string payId, string gameObject, string runtimeScriptMethod, string usedPrice, string remained)
	{
		throw null;
	}

	public void Exit()
	{
		throw null;
	}

	public bool isPaid(string id)
	{
		throw null;
	}

	public void setPaid(string id, bool paid)
	{
		throw null;
	}

	public string getPayingResult(string id)
	{
		throw null;
	}

	public long getUserId()
	{
		throw null;
	}

	public APaymentHelper()
	{
		throw null;
	}
}
