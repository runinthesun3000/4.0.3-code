using System;
using System.Collections.Generic;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x0200002A RID: 42
	internal class GameHelperManager
	{
		// Token: 0x06000189 RID: 393 RVA: 0x00007400 File Offset: 0x00005600
		internal GameHelperManager(AndroidClient client)
		{
			this.mAndroidClient = client;
			Logger.d("Setting up GameHelperManager.");
			Logger.d("GHM creating GameHelper.");
			int num = 7;
			Logger.d("GHM calling GameHelper constructor with flags=" + num);
			this.mGameHelper = new AndroidJavaObject("com.google.example.games.basegameutils.GameHelper", new object[]
			{
				this.mAndroidClient.GetActivity(),
				num
			});
			if (this.mGameHelper == null)
			{
				throw new Exception("Failed to create GameHelper.");
			}
			Logger.d("GHM setting up GameHelper.");
			this.mGameHelper.Call("enableDebugLog", new object[] { Logger.DebugLogEnabled });
			GameHelperManager.GameHelperListener gameHelperListener = new GameHelperManager.GameHelperListener(this, 1000);
			Logger.d("GHM Setting GameHelper options.");
			this.mGameHelper.Call("setMaxAutoSignInAttempts", new object[] { 0 });
			AndroidJavaClass gmsClass = JavaUtil.GetGmsClass("games.Games$GamesOptions");
			AndroidJavaObject androidJavaObject = gmsClass.CallStatic<AndroidJavaObject>("builder", new object[0]);
			AndroidJavaObject androidJavaObject2 = androidJavaObject.Call<AndroidJavaObject>("setSdkVariant", new object[] { 37143 });
			AndroidJavaObject androidJavaObject3 = androidJavaObject.Call<AndroidJavaObject>("build", new object[0]);
			this.mGameHelper.Call("setGamesApiOptions", new object[] { androidJavaObject3 });
			androidJavaObject3.Dispose();
			androidJavaObject2.Dispose();
			androidJavaObject.Dispose();
			Logger.d("GHM calling GameHelper.setup");
			this.mGameHelper.Call("setup", new object[] { gameHelperListener });
			Logger.d("GHM: GameHelper setup done.");
			Logger.d("GHM Setting up lifecycle.");
			PlayGamesHelperObject.SetPauseCallback(delegate(bool paused)
			{
				if (paused)
				{
					this.OnPause();
				}
				else
				{
					this.OnResume();
				}
			});
			Logger.d("GHM calling GameHelper.onStart to try initial auth.");
			this.mGameHelper.Call("onStart", new object[] { this.mAndroidClient.GetActivity() });
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600018A RID: 394 RVA: 0x000075F4 File Offset: 0x000057F4
		internal GameHelperManager.ConnectionState State
		{
			get
			{
				if (this.mGameHelper.Call<bool>("isSignedIn", new object[0]))
				{
					return GameHelperManager.ConnectionState.Connected;
				}
				if (this.mGameHelper.Call<bool>("isConnecting", new object[0]))
				{
					return GameHelperManager.ConnectionState.Connecting;
				}
				return GameHelperManager.ConnectionState.Disconnected;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600018B RID: 395 RVA: 0x00007634 File Offset: 0x00005834
		internal bool Connecting
		{
			get
			{
				return this.mGameHelper.Call<bool>("isConnecting", new object[0]);
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000764C File Offset: 0x0000584C
		private void OnResume()
		{
			this.mPaused = false;
			Logger.d("GHM got OnResume, relaying to GameHelper");
			this.mGameHelper.Call("onStart", new object[] { this.mAndroidClient.GetActivity() });
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00007690 File Offset: 0x00005890
		private void OnPause()
		{
			Logger.d("GHM got OnPause, relaying to GameHelper");
			this.mPaused = true;
			foreach (GameHelperManager.OnStopDelegate onStopDelegate in this.mOnStopDelegates)
			{
				onStopDelegate();
			}
			this.mGameHelper.Call("onStop", new object[0]);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000771C File Offset: 0x0000591C
		private void OnSignInFailed(int origin)
		{
			Logger.d("GHM got onSignInFailed, origin " + origin + ", notifying AndroidClient.");
			if (origin == 1001)
			{
				Logger.d("GHM got onSignInFailed from Sign In Helper. Showing error message.");
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.example.games.pluginsupport.SignInHelperManager"))
				{
					androidJavaClass.CallStatic("showErrorDialog", new object[] { this.mAndroidClient.GetActivity() });
				}
				Logger.d("Error message shown.");
			}
			this.mAndroidClient.OnSignInFailed();
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000077C8 File Offset: 0x000059C8
		private void OnSignInSucceeded(int origin)
		{
			Logger.d("GHM got onSignInSucceeded, origin " + origin + ", notifying AndroidClient.");
			if (origin == 1000)
			{
				this.mAndroidClient.OnSignInSucceeded();
			}
			else if (origin == 1001)
			{
				Logger.d("GHM got helper's OnSignInSucceeded.");
			}
		}

		// Token: 0x06000190 RID: 400 RVA: 0x00007820 File Offset: 0x00005A20
		internal void BeginUserInitiatedSignIn()
		{
			Logger.d("GHM Starting user-initiated sign in.");
			Logger.d("Forcing GameHelper's connect-on-start flag to true.");
			this.mGameHelper.Call("setConnectOnStart", new object[] { true });
			Logger.d("GHM launching sign-in Activity via SignInHelperManager.launchSignIn");
			AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.google.example.games.pluginsupport.SignInHelperManager");
			androidJavaClass.CallStatic("launchSignIn", new object[]
			{
				this.mAndroidClient.GetActivity(),
				new GameHelperManager.GameHelperListener(this, 1001),
				Logger.DebugLogEnabled
			});
		}

		// Token: 0x06000191 RID: 401 RVA: 0x000078B0 File Offset: 0x00005AB0
		public AndroidJavaObject GetApiClient()
		{
			return this.mGameHelper.Call<AndroidJavaObject>("getApiClient", new object[0]);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x000078C8 File Offset: 0x00005AC8
		public AndroidJavaObject GetInvitation()
		{
			bool flag = this.mGameHelper.Call<bool>("hasInvitation", new object[0]);
			if (flag)
			{
				return this.mGameHelper.Call<AndroidJavaObject>("getInvitation", new object[0]);
			}
			return null;
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000790C File Offset: 0x00005B0C
		public AndroidJavaObject GetTurnBasedMatch()
		{
			bool flag = this.mGameHelper.Call<bool>("hasTurnBasedMatch", new object[0]);
			if (flag)
			{
				return this.mGameHelper.Call<AndroidJavaObject>("getTurnBasedMatch", new object[0]);
			}
			return null;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00007950 File Offset: 0x00005B50
		public void ClearInvitationAndTurnBasedMatch()
		{
			Logger.d("GHM clearing invitation and turn-based match on GameHelper.");
			this.mGameHelper.Call("clearInvitation", new object[0]);
			this.mGameHelper.Call("clearTurnBasedMatch", new object[0]);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00007994 File Offset: 0x00005B94
		public bool IsConnected()
		{
			return this.mGameHelper.Call<bool>("isSignedIn", new object[0]);
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000196 RID: 406 RVA: 0x000079AC File Offset: 0x00005BAC
		public bool Paused
		{
			get
			{
				return this.mPaused;
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x000079B4 File Offset: 0x00005BB4
		public void SignOut()
		{
			Logger.d("GHM SignOut");
			this.mGameHelper.Call("signOut", new object[0]);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x000079E4 File Offset: 0x00005BE4
		public void AddOnStopDelegate(GameHelperManager.OnStopDelegate del)
		{
			this.mOnStopDelegates.Add(del);
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000079F4 File Offset: 0x00005BF4
		private object[] makeGmsCallArgs(object[] args)
		{
			object[] array = new object[args.Length + 1];
			array[0] = this.GetApiClient();
			for (int i = 1; i < array.Length; i++)
			{
				array[i] = args[i - 1];
			}
			return array;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00007A34 File Offset: 0x00005C34
		public ReturnType CallGmsApi<ReturnType>(string className, string fieldName, string methodName, params object[] args)
		{
			object[] array = this.makeGmsCallArgs(args);
			if (fieldName != null)
			{
				return JavaUtil.GetGmsField(className, fieldName).Call<ReturnType>(methodName, array);
			}
			return JavaUtil.GetGmsClass(className).CallStatic<ReturnType>(methodName, array);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00007A6C File Offset: 0x00005C6C
		public void CallGmsApi(string className, string fieldName, string methodName, params object[] args)
		{
			object[] array = this.makeGmsCallArgs(args);
			if (fieldName != null)
			{
				JavaUtil.GetGmsField(className, fieldName).Call(methodName, array);
			}
			else
			{
				JavaUtil.GetGmsClass(className).CallStatic(methodName, array);
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00007AA8 File Offset: 0x00005CA8
		public void CallGmsApiWithResult(string className, string fieldName, string methodName, AndroidJavaProxy callbackProxy, params object[] args)
		{
			using (AndroidJavaObject androidJavaObject = this.CallGmsApi<AndroidJavaObject>(className, fieldName, methodName, args))
			{
				androidJavaObject.Call("setResultCallback", new object[] { callbackProxy });
			}
		}

		// Token: 0x04000091 RID: 145
		private const string SignInHelperManagerClass = "com.google.example.games.pluginsupport.SignInHelperManager";

		// Token: 0x04000092 RID: 146
		private const string BaseGameUtilsPkg = "com.google.example.games.basegameutils";

		// Token: 0x04000093 RID: 147
		private const string GameHelperClass = "com.google.example.games.basegameutils.GameHelper";

		// Token: 0x04000094 RID: 148
		private const string GameHelperListenerClass = "com.google.example.games.basegameutils.GameHelper$GameHelperListener";

		// Token: 0x04000095 RID: 149
		private const int ORIGIN_MAIN_ACTIVITY = 1000;

		// Token: 0x04000096 RID: 150
		private const int ORIGIN_SIGN_IN_HELPER_ACTIVITY = 1001;

		// Token: 0x04000097 RID: 151
		private AndroidJavaObject mGameHelper;

		// Token: 0x04000098 RID: 152
		private AndroidClient mAndroidClient;

		// Token: 0x04000099 RID: 153
		private bool mPaused;

		// Token: 0x0400009A RID: 154
		private List<GameHelperManager.OnStopDelegate> mOnStopDelegates = new List<GameHelperManager.OnStopDelegate>();

		// Token: 0x0200002B RID: 43
		internal enum ConnectionState
		{
			// Token: 0x0400009C RID: 156
			Disconnected,
			// Token: 0x0400009D RID: 157
			Connecting,
			// Token: 0x0400009E RID: 158
			Connected
		}

		// Token: 0x0200002C RID: 44
		private class GameHelperListener : AndroidJavaProxy
		{
			// Token: 0x0600019E RID: 414 RVA: 0x00007B24 File Offset: 0x00005D24
			internal GameHelperListener(GameHelperManager mgr, int origin)
				: base("com.google.example.games.basegameutils.GameHelper$GameHelperListener")
			{
				this.mContainer = mgr;
				this.mOrigin = origin;
			}

			// Token: 0x0600019F RID: 415 RVA: 0x00007B40 File Offset: 0x00005D40
			private void onSignInFailed()
			{
				Logger.d("GHM/GameHelperListener got onSignInFailed, origin " + this.mOrigin + ", notifying GHM.");
				this.mContainer.OnSignInFailed(this.mOrigin);
			}

			// Token: 0x060001A0 RID: 416 RVA: 0x00007B80 File Offset: 0x00005D80
			private void onSignInSucceeded()
			{
				Logger.d("GHM/GameHelperListener got onSignInSucceeded, origin " + this.mOrigin + ", notifying GHM.");
				this.mContainer.OnSignInSucceeded(this.mOrigin);
			}

			// Token: 0x0400009F RID: 159
			private GameHelperManager mContainer;

			// Token: 0x040000A0 RID: 160
			private int mOrigin;
		}

		// Token: 0x02000333 RID: 819
		// (Invoke) Token: 0x060018B8 RID: 6328
		public delegate void OnStopDelegate();
	}
}
