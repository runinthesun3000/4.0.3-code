using System;
using EB;
using EB.Net;
using UnityEngine;

// Token: 0x0200027B RID: 635
public static class NewRelicPlugin
{
	// Token: 0x0600129B RID: 4763 RVA: 0x000598BC File Offset: 0x00057ABC
	private static long ToPosix(DateTime dt)
	{
		return (long)(dt - NewRelicPlugin._epoch).TotalMilliseconds;
	}

	// Token: 0x0600129C RID: 4764 RVA: 0x000598E0 File Offset: 0x00057AE0
	public static void Init(string apiKey)
	{
		if (NewRelicPlugin._initialized || string.IsNullOrEmpty(apiKey))
		{
			return;
		}
		global::EB.Debug.Log("Initializing new relic", new object[0]);
		try
		{
			using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
			{
				using (AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity"))
				{
					using (AndroidJavaClass androidJavaClass2 = new AndroidJavaClass("com.newrelic.agent.android.NewRelic"))
					{
						using (AndroidJavaClass androidJavaClass3 = new AndroidJavaClass("com.newrelic.agent.android.AndroidAgentImpl"))
						{
							AndroidJavaObject androidJavaObject = androidJavaClass3;
							string text = "init";
							object[] array = new object[6];
							array[0] = @static;
							array[1] = apiKey;
							array[2] = "mobile-collector.newrelic.com";
							array[3] = true;
							array[4] = true;
							androidJavaObject.CallStatic(text, array);
							using (AndroidJavaObject androidJavaObject2 = androidJavaClass2.CallStatic<AndroidJavaObject>("withApplicationToken", new object[] { apiKey }))
							{
								androidJavaObject2.Call("start", new object[] { @static });
							}
						}
					}
				}
			}
			NewRelicPlugin._initialized = true;
		}
		catch (Exception ex)
		{
			global::EB.Debug.LogError("Failed to initialize New Relic: " + ex, new object[0]);
		}
	}

	// Token: 0x0600129D RID: 4765 RVA: 0x00059ABC File Offset: 0x00057CBC
	public static NewRelicPlugin.Timer CreateTimer()
	{
		return new NewRelicPlugin.Timer();
	}

	// Token: 0x0600129E RID: 4766 RVA: 0x00059AC4 File Offset: 0x00057CC4
	public static void LogHttpFailure(string url, NewRelicPlugin.Timer timer, NetworkFailure failure)
	{
		if (NewRelicPlugin._initialized && timer != null)
		{
			timer.Stop();
			global::EB.Debug.Log("LogHttpFailure {0}, {1}", new object[] { url, failure });
			try
			{
				string text = "java.lang.Exception";
				switch (failure + 1006)
				{
				case NetworkFailure.None:
					text = "java.net.UnknownHostException";
					break;
				default:
					if (failure != NetworkFailure.SecureConnectionFailed)
					{
						if (failure == NetworkFailure.BadServerResponse)
						{
							text = "jorg.apache.http.client.HttpResponseException";
						}
					}
					else
					{
						text = "javax.net.ssl.SSLException";
					}
					break;
				case (NetworkFailure)2:
					text = "java.net.ConnectException";
					break;
				case (NetworkFailure)5:
					text = "java.net.SocketTimeoutException";
					break;
				case (NetworkFailure)6:
					text = "java.net.MalformedURLException";
					break;
				}
				long num = NewRelicPlugin.ToPosix(timer.start);
				long num2 = NewRelicPlugin.ToPosix(timer.end);
				using (AndroidJavaObject androidJavaObject = new AndroidJavaObject(text, new object[0]))
				{
					using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.newrelic.agent.android.NewRelic"))
					{
						androidJavaClass.CallStatic("noticeNetworkFailure", new object[] { url, num, num2, androidJavaObject });
					}
				}
			}
			catch (Exception ex)
			{
				global::EB.Debug.LogError("Failed to log http failure: " + ex, new object[0]);
			}
		}
	}

	// Token: 0x0600129F RID: 4767 RVA: 0x00059C8C File Offset: 0x00057E8C
	public static void LogHttpRequest(string url, int statusCode, NewRelicPlugin.Timer timer, long bytesSent, long bytesReceived, string responseBody)
	{
		if (NewRelicPlugin._initialized && timer != null)
		{
			timer.Stop();
			try
			{
				long num = NewRelicPlugin.ToPosix(timer.start);
				long num2 = NewRelicPlugin.ToPosix(timer.end);
				using (AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.newrelic.agent.android.NewRelic"))
				{
					androidJavaClass.CallStatic("noticeHttpTransaction", new object[] { url, statusCode, num, num2, bytesSent, bytesReceived, responseBody });
				}
			}
			catch (Exception ex)
			{
				global::EB.Debug.LogError("Failed to log http request: " + ex, new object[0]);
			}
		}
	}

	// Token: 0x04000C07 RID: 3079
	private static bool _initialized = false;

	// Token: 0x04000C08 RID: 3080
	private static DateTime _epoch = new DateTime(1970, 1, 1);

	// Token: 0x0200027C RID: 636
	public class Timer : IDisposable
	{
		// Token: 0x060012A0 RID: 4768 RVA: 0x00059D84 File Offset: 0x00057F84
		public Timer()
		{
			this.Start();
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x00059D94 File Offset: 0x00057F94
		public void Dispose()
		{
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x00059D98 File Offset: 0x00057F98
		// (set) Token: 0x060012A3 RID: 4771 RVA: 0x00059DA0 File Offset: 0x00057FA0
		public DateTime start { get; private set; }

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x060012A4 RID: 4772 RVA: 0x00059DAC File Offset: 0x00057FAC
		// (set) Token: 0x060012A5 RID: 4773 RVA: 0x00059DB4 File Offset: 0x00057FB4
		public DateTime end { get; private set; }

		// Token: 0x060012A6 RID: 4774 RVA: 0x00059DC0 File Offset: 0x00057FC0
		private void Start()
		{
			if (this._running)
			{
				return;
			}
			this._running = true;
			this.start = DateTime.UtcNow;
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x00059DE0 File Offset: 0x00057FE0
		public void Stop()
		{
			if (!this._running)
			{
				return;
			}
			this._running = false;
			this.end = DateTime.UtcNow;
		}

		// Token: 0x04000C09 RID: 3081
		private bool _running;
	}
}
