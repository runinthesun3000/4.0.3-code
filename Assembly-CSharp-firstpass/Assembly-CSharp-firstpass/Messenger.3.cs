using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003A RID: 58
public static class Messenger<Type1, Type2>
{
	// Token: 0x06000235 RID: 565 RVA: 0x0000C7FC File Offset: 0x0000A9FC
	public static void AddListener(GameObject GameObject, string EventName, Callback<Type1, Type2> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerAdding(keyValuePair, Handler);
	}

	// Token: 0x06000236 RID: 566 RVA: 0x0000C820 File Offset: 0x0000AA20
	public static void RemoveListener(GameObject GameObject, string EventName, Callback<Type1, Type2> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerRemoving(keyValuePair, Handler);
	}

	// Token: 0x06000237 RID: 567 RVA: 0x0000C844 File Offset: 0x0000AA44
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, bool IgnoreChildren)
	{
		bool flag = false;
		if (null != GameObject)
		{
			KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
			Delegate @delegate;
			if (MessengerInternal.s_EventRegistry.TryGetValue(keyValuePair, out @delegate))
			{
				Callback<Type1, Type2> callback = @delegate as Callback<Type1, Type2>;
				if (callback == null)
				{
					throw new Exception(string.Format("Broadcasting message {0} but listeners have a different signature than the broadcaster.", keyValuePair.Value));
				}
				callback(ref Argument1, ref Argument2);
				flag = true;
			}
			if (!IgnoreChildren)
			{
				foreach (object obj in GameObject.transform)
				{
					Transform transform = (Transform)obj;
					Messenger<Type1, Type2>.Broadcast(transform.gameObject, EventName, ref Argument1, ref Argument2);
				}
			}
		}
		return flag;
	}

	// Token: 0x06000238 RID: 568 RVA: 0x0000C934 File Offset: 0x0000AB34
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2)
	{
		return Messenger<Type1, Type2>.Broadcast(GameObject, EventName, ref Argument1, ref Argument2, false);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x0000C940 File Offset: 0x0000AB40
	public static bool BroadcastToAllListeners(string EventName, ref Type1 Argument1, ref Type2 Argument2)
	{
		bool flag = false;
		ArrayList arrayList = null;
		MessengerInternal.OnBroadcastToAll(EventName, ref arrayList);
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				Callback<Type1, Type2> callback = (Callback<Type1, Type2>)obj;
				callback(ref Argument1, ref Argument2);
			}
			flag = true;
		}
		return flag;
	}
}
