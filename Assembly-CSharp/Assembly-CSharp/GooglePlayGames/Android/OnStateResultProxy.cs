using System;
using GooglePlayGames.BasicApi;
using GooglePlayGames.OurUtils;
using UnityEngine;

namespace GooglePlayGames.Android
{
	// Token: 0x02000030 RID: 48
	internal class OnStateResultProxy : AndroidJavaProxy
	{
		// Token: 0x060001B2 RID: 434 RVA: 0x0000824C File Offset: 0x0000644C
		internal OnStateResultProxy(AndroidClient androidClient, OnStateLoadedListener listener)
			: base("com.google.android.gms.common.api.ResultCallback")
		{
			this.mListener = listener;
			this.mAndroidClient = androidClient;
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00008268 File Offset: 0x00006468
		private void OnStateConflict(int stateKey, string resolvedVersion, byte[] localData, byte[] serverData)
		{
			Logger.d(string.Concat(new object[] { "OnStateResultProxy.onStateConflict called, stateKey=", stateKey, ", resolvedVersion=", resolvedVersion }));
			this.debugLogData("localData", localData);
			this.debugLogData("serverData", serverData);
			if (this.mListener != null)
			{
				Logger.d("OnStateResultProxy.onStateConflict invoking conflict callback.");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					byte[] array = this.mListener.OnStateConflict(stateKey, localData, serverData);
					this.mAndroidClient.ResolveState(stateKey, resolvedVersion, array, this.mListener);
				});
			}
			else
			{
				Logger.w("No conflict callback specified! Cannot resolve cloud save conflict.");
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00008330 File Offset: 0x00006530
		private void OnStateLoaded(int statusCode, int stateKey, byte[] localData)
		{
			Logger.d(string.Concat(new object[] { "OnStateResultProxy.onStateLoaded called, status ", statusCode, ", stateKey=", stateKey }));
			this.debugLogData("localData", localData);
			bool success = false;
			switch (statusCode)
			{
			case 0:
				Logger.d("Status is OK, so success.");
				success = true;
				break;
			default:
				if (statusCode != 2002)
				{
					Logger.e("Cloud load failed with status code " + statusCode);
					success = false;
					localData = null;
				}
				else
				{
					Logger.d("Status is KEY NOT FOUND, which is a success, but with no data.");
					success = true;
					localData = null;
				}
				break;
			case 3:
				Logger.d("Status is STALE DATA, so considering as success.");
				success = true;
				break;
			case 4:
				Logger.d("Status is NO DATA (no network?), so it's a failure.");
				success = false;
				localData = null;
				break;
			}
			if (this.mListener != null)
			{
				Logger.d("OnStateResultProxy.onStateLoaded invoking load callback.");
				PlayGamesHelperObject.RunOnGameThread(delegate
				{
					this.mListener.OnStateLoaded(success, stateKey, localData);
				});
			}
			else
			{
				Logger.w("No load callback specified!");
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00008498 File Offset: 0x00006698
		private void debugLogData(string tag, byte[] data)
		{
			Logger.d("   " + tag + ": " + Logger.describe(data));
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000084B8 File Offset: 0x000066B8
		public void onResult(AndroidJavaObject result)
		{
			Logger.d("OnStateResultProxy.onResult, result=" + result);
			int statusCode = JavaUtil.GetStatusCode(result);
			Logger.d("OnStateResultProxy: status code is " + statusCode);
			if (result == null)
			{
				Logger.e("OnStateResultProxy: result is null.");
				return;
			}
			Logger.d("OnstateResultProxy: retrieving result objects...");
			AndroidJavaObject androidJavaObject = JavaUtil.CallNullSafeObjectMethod(result, "getLoadedResult", new object[0]);
			AndroidJavaObject androidJavaObject2 = JavaUtil.CallNullSafeObjectMethod(result, "getConflictResult", new object[0]);
			Logger.d("Got result objects.");
			Logger.d("loadedResult = " + androidJavaObject);
			Logger.d("conflictResult = " + androidJavaObject2);
			if (androidJavaObject2 != null)
			{
				Logger.d("OnStateResultProxy: processing conflict.");
				int num = androidJavaObject2.Call<int>("getStateKey", new object[0]);
				string text = androidJavaObject2.Call<string>("getResolvedVersion", new object[0]);
				byte[] array = JavaUtil.ConvertByteArray(JavaUtil.CallNullSafeObjectMethod(androidJavaObject2, "getLocalData", new object[0]));
				byte[] array2 = JavaUtil.ConvertByteArray(JavaUtil.CallNullSafeObjectMethod(androidJavaObject2, "getServerData", new object[0]));
				Logger.d("OnStateResultProxy: conflict args parsed, calling.");
				this.OnStateConflict(num, text, array, array2);
			}
			else if (androidJavaObject != null)
			{
				Logger.d("OnStateResultProxy: processing normal load.");
				int num2 = androidJavaObject.Call<int>("getStateKey", new object[0]);
				byte[] array3 = JavaUtil.ConvertByteArray(JavaUtil.CallNullSafeObjectMethod(androidJavaObject, "getLocalData", new object[0]));
				Logger.d("OnStateResultProxy: loaded args parsed, calling.");
				this.OnStateLoaded(statusCode, num2, array3);
			}
			else
			{
				Logger.e("OnStateResultProxy: both loadedResult and conflictResult are null!");
			}
		}

		// Token: 0x040000DB RID: 219
		private OnStateLoadedListener mListener;

		// Token: 0x040000DC RID: 220
		private AndroidClient mAndroidClient;
	}
}
