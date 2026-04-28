using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200003C RID: 60
public static class Messenger<Type1, Type2, Type3, Type4>
{
	// Token: 0x0600023F RID: 575 RVA: 0x0000CB94 File Offset: 0x0000AD94
	public static void AddListener(GameObject GameObject, string EventName, Callback<Type1, Type2, Type3, Type4> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerAdding(keyValuePair, Handler);
	}

	// Token: 0x06000240 RID: 576 RVA: 0x0000CBB8 File Offset: 0x0000ADB8
	public static void RemoveListener(GameObject GameObject, string EventName, Callback<Type1, Type2, Type3, Type4> Handler)
	{
		KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
		MessengerInternal.OnListenerRemoving(keyValuePair, Handler);
	}

	// Token: 0x06000241 RID: 577 RVA: 0x0000CBDC File Offset: 0x0000ADDC
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, ref Type4 Argument4, bool IgnoreChildren)
	{
		bool flag = false;
		if (null != GameObject)
		{
			KeyValuePair<GameObject, int> keyValuePair = new KeyValuePair<GameObject, int>(GameObject, EventName.GetHashCode());
			Delegate @delegate;
			if (MessengerInternal.s_EventRegistry.TryGetValue(keyValuePair, out @delegate))
			{
				Callback<Type1, Type2, Type3, Type4> callback = @delegate as Callback<Type1, Type2, Type3, Type4>;
				if (callback == null)
				{
					throw new Exception(string.Format("Broadcasting message {0} but listeners have a different signature than the broadcaster.", keyValuePair.Value));
				}
				callback(ref Argument1, ref Argument2, ref Argument3, ref Argument4);
				flag = true;
			}
			if (!IgnoreChildren)
			{
				foreach (object obj in GameObject.transform)
				{
					Transform transform = (Transform)obj;
					Messenger<Type1, Type2, Type3, Type4>.Broadcast(transform.gameObject, EventName, ref Argument1, ref Argument2, ref Argument3, ref Argument4);
				}
			}
		}
		return flag;
	}

	// Token: 0x06000242 RID: 578 RVA: 0x0000CCD4 File Offset: 0x0000AED4
	public static bool Broadcast(GameObject GameObject, string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, ref Type4 Argument4)
	{
		return Messenger<Type1, Type2, Type3, Type4>.Broadcast(GameObject, EventName, ref Argument1, ref Argument2, ref Argument3, ref Argument4, false);
	}

	// Token: 0x06000243 RID: 579 RVA: 0x0000CCE4 File Offset: 0x0000AEE4
	public static bool BroadcastToAllListeners(string EventName, ref Type1 Argument1, ref Type2 Argument2, ref Type3 Argument3, ref Type4 Argument4)
	{
		bool flag = false;
		ArrayList arrayList = null;
		MessengerInternal.OnBroadcastToAll(EventName, ref arrayList);
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				Callback<Type1, Type2, Type3, Type4> callback = (Callback<Type1, Type2, Type3, Type4>)obj;
				callback(ref Argument1, ref Argument2, ref Argument3, ref Argument4);
			}
			flag = true;
		}
		return flag;
	}
}
