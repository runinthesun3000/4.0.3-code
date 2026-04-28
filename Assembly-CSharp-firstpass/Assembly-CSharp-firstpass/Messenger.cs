using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000038 RID: 56
public static class Messenger
{
	// Token: 0x0600022A RID: 554 RVA: 0x0000C46C File Offset: 0x0000A66C
	public static void ShowDebugInfo()
	{
		MessengerInternal.ShowDebugInfo(false);
	}

	// Token: 0x0600022B RID: 555 RVA: 0x0000C474 File Offset: 0x0000A674
	public static void AddListener(GameObject GameObject, string EventName, Callback Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerAdding(keyValuePair, Handler);
	}

	// Token: 0x0600022C RID: 556 RVA: 0x0000C498 File Offset: 0x0000A698
	public static void RemoveListener(GameObject GameObject, string EventName, Callback Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerRemoving(keyValuePair, Handler);
	}

	// Token: 0x0600022D RID: 557 RVA: 0x0000C4BC File Offset: 0x0000A6BC
	public static bool Broadcast(GameObject GameObject, string EventName, bool IgnoreChildren)
	{
		bool flag = false;
		if (null != GameObject)
		{
			KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
			Delegate @delegate;
			if (MessengerInternal.s_EventRegistry.TryGetValue(keyValuePair, out @delegate))
			{
				Callback callback = @delegate as Callback;
				if (callback == null)
				{
					throw new Exception(string.Format("Broadcasting message {0} but listeners have a different signature than the broadcaster.", keyValuePair.Value));
				}
				callback();
				flag = true;
			}
			if (!IgnoreChildren)
			{
				foreach (object obj in GameObject.transform)
				{
					Transform transform = (Transform)obj;
					Messenger.Broadcast(transform.gameObject, EventName);
				}
			}
		}
		return flag;
	}

	// Token: 0x0600022E RID: 558 RVA: 0x0000C5A8 File Offset: 0x0000A7A8
	public static bool Broadcast(GameObject GameObject, string EventName)
	{
		return Messenger.Broadcast(GameObject, EventName, false);
	}

	// Token: 0x0600022F RID: 559 RVA: 0x0000C5B4 File Offset: 0x0000A7B4
	public static bool BroadcastToAllListeners(string EventName)
	{
		bool flag = false;
		ArrayList arrayList = null;
		MessengerInternal.OnBroadcastToAll(EventName, ref arrayList);
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				Callback callback = (Callback)obj;
				callback();
			}
			flag = true;
		}
		return flag;
	}
}
