using System;
using EB;
using UnityEngine;

// Token: 0x020001CC RID: 460
public class GCMReceiver : MonoBehaviour
{
	// Token: 0x06000E14 RID: 3604 RVA: 0x0003A17C File Offset: 0x0003837C
	private void Awake()
	{
		global::UnityEngine.Object.DontDestroyOnLoad(base.transform.gameObject);
	}

	// Token: 0x06000E15 RID: 3605 RVA: 0x0003A190 File Offset: 0x00038390
	private void OnError(string errorId)
	{
		global::EB.Debug.Log("Error: " + errorId, new object[0]);
		if (GCMReceiver._onError != null)
		{
			GCMReceiver._onError(errorId);
		}
	}

	// Token: 0x06000E16 RID: 3606 RVA: 0x0003A1C0 File Offset: 0x000383C0
	private void OnMessage(string message)
	{
		global::EB.Debug.Log("Message: " + message, new object[0]);
		OtherLevelsSDK.PushPhashForTracking(message);
		OtherLevelsSDK.TrackLastPhashOpen();
		if (GCMReceiver._onMessage != null)
		{
			GCMReceiver._onMessage(message);
		}
	}

	// Token: 0x06000E17 RID: 3607 RVA: 0x0003A204 File Offset: 0x00038404
	private void OnRegistered(string registrationId)
	{
		global::EB.Debug.Log("Registered: " + registrationId, new object[0]);
		OtherLevelsSDK.androidToken = registrationId;
		if (GCMReceiver._onRegistered != null)
		{
			GCMReceiver._onRegistered(registrationId);
		}
	}

	// Token: 0x06000E18 RID: 3608 RVA: 0x0003A238 File Offset: 0x00038438
	private void OnUnregistered(string registrationId)
	{
		global::EB.Debug.Log("Unregistered: " + registrationId, new object[0]);
		if (GCMReceiver._onUnregistered != null)
		{
			GCMReceiver._onUnregistered(registrationId);
		}
	}

	// Token: 0x06000E19 RID: 3609 RVA: 0x0003A268 File Offset: 0x00038468
	private void OnDeleteMessages(string total)
	{
		global::EB.Debug.Log("DeleteMessages: " + total, new object[0]);
		if (GCMReceiver._onDeleteMessages != null)
		{
			int num = Convert.ToInt32(total);
			GCMReceiver._onDeleteMessages(num);
		}
	}

	// Token: 0x040007A9 RID: 1961
	public static global::System.Action<string> _onError;

	// Token: 0x040007AA RID: 1962
	public static global::System.Action<string> _onMessage;

	// Token: 0x040007AB RID: 1963
	public static global::System.Action<string> _onRegistered;

	// Token: 0x040007AC RID: 1964
	public static global::System.Action<string> _onUnregistered;

	// Token: 0x040007AD RID: 1965
	public static global::System.Action<int> _onDeleteMessages;
}
