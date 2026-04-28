using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000039 RID: 57
public static class Messenger<Type1>
{
	// Token: 0x06000230 RID: 560 RVA: 0x0000C638 File Offset: 0x0000A838
	public static void AddListener(GameObject GameObject, string EventName, Callback<Type1> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerAdding(keyValuePair, Handler);
	}

	// Token: 0x06000231 RID: 561 RVA: 0x0000C65C File Offset: 0x0000A85C
	public static void RemoveListener(GameObject GameObject, string EventName, Callback<Type1> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerRemoving(keyValuePair, Handler);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x0000C680 File Offset: 0x0000A880
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, bool IgnoreChildren)
	{
		bool flag = false;
		if (null != GameObject)
		{
			KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
			Delegate @delegate;
			if (MessengerInternal.s_EventRegistry.TryGetValue(keyValuePair, out @delegate))
			{
				Callback<Type1> callback = @delegate as Callback<Type1>;
				if (callback == null)
				{
					throw new Exception(string.Format("Broadcasting message {0} but listeners have a different signature than the broadcaster.", keyValuePair.Value));
				}
				callback(ref Argument1);
				flag = true;
			}
			if (!IgnoreChildren)
			{
				foreach (object obj in GameObject.transform)
				{
					Transform transform = (Transform)obj;
					Messenger<Type1>.Broadcast(transform.gameObject, EventName, ref Argument1);
				}
			}
		}
		return flag;
	}

	// Token: 0x06000233 RID: 563 RVA: 0x0000C76C File Offset: 0x0000A96C
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1)
	{
		return Messenger<Type1>.Broadcast(GameObject, EventName, ref Argument1, false);
	}

	// Token: 0x06000234 RID: 564 RVA: 0x0000C778 File Offset: 0x0000A978
	public static bool BroadcastToAllListeners(string EventName, ref Type1 Argument1)
	{
		bool flag = false;
		ArrayList arrayList = null;
		MessengerInternal.OnBroadcastToAll(EventName, ref arrayList);
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				Callback<Type1> callback = (Callback<Type1>)obj;
				callback(ref Argument1);
			}
			flag = true;
		}
		return flag;
	}
}
