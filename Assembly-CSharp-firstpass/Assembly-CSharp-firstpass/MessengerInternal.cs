using System;
using System.Collections;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000037 RID: 55
internal static class MessengerInternal
{
	// Token: 0x06000226 RID: 550 RVA: 0x0000C060 File Offset: 0x0000A260
	public static void OnListenerAdding(KeyValuePair<GameObject, int> Key, Delegate Listener)
	{
		Delegate @delegate = null;
		if (!MessengerInternal.s_EventRegistry.TryGetValue(Key, out @delegate))
		{
			MessengerInternal.s_EventRegistry.Add(Key, Listener);
		}
		if (@delegate != null && @delegate.GetType() != Listener.GetType())
		{
			throw new Exception(string.Format("Attempting to add listener with inconsistent signature for event {0}.  Current listeners have type {1} and listener being added has type {2}.", Key.Value, @delegate.GetType().Name, Listener.GetType().Name));
		}
		if (@delegate != null)
		{
			MessengerInternal.s_EventRegistry[Key] = Delegate.Combine(@delegate, Listener);
		}
		HashSet<Delegate> hashSet = null;
		if (!MessengerInternal.s_BroadcastEventRegistry.TryGetValue(Key.Value, out hashSet))
		{
			hashSet = new HashSet<Delegate>();
			MessengerInternal.s_BroadcastEventRegistry.Add(Key.Value, hashSet);
		}
		hashSet.Add(Listener);
	}

	// Token: 0x06000227 RID: 551 RVA: 0x0000C128 File Offset: 0x0000A328
	public static void OnListenerRemoving(KeyValuePair<GameObject, int> Key, Delegate Listener)
	{
		Delegate @delegate = null;
		if (!MessengerInternal.s_EventRegistry.TryGetValue(Key, out @delegate))
		{
			throw new Exception(string.Format("Attempting to remove listener for unknown event {0}.", Key.Value));
		}
		if (@delegate == null)
		{
			throw new Exception(string.Format("Attempting to remove listener for event {0} but current listener is null.", Key.Value));
		}
		if (@delegate.GetType() != Listener.GetType())
		{
			throw new Exception(string.Format("Attempting to remove listener with inconsistent signature for event {0}.  Current listeners have type {1} and listener being removed has type {2}.", Key.Value, @delegate.GetType(), Listener.GetType()));
		}
		Delegate delegate2 = Delegate.Remove(@delegate, Listener);
		if (delegate2 == null)
		{
			MessengerInternal.s_EventRegistry.Remove(Key);
		}
		else
		{
			MessengerInternal.s_EventRegistry[Key] = delegate2;
		}
		HashSet<Delegate> hashSet = null;
		if (MessengerInternal.s_BroadcastEventRegistry.TryGetValue(Key.Value, out hashSet))
		{
			hashSet.Remove(Listener);
		}
	}

	// Token: 0x06000228 RID: 552 RVA: 0x0000C214 File Offset: 0x0000A414
	public static void ShowDebugInfo(bool UseTime)
	{
		if (global::UnityEngine.Time.time - MessengerInternal.LastTime > 5f || !UseTime)
		{
			int num = 0;
			foreach (KeyValuePair<int, HashSet<Delegate>> keyValuePair in MessengerInternal.s_BroadcastEventRegistry)
			{
				num += keyValuePair.Value.Count;
				foreach (Delegate @delegate in keyValuePair.Value)
				{
					MonoBehaviour monoBehaviour = @delegate.Target as MonoBehaviour;
					if (null == monoBehaviour)
					{
						global::EB.Debug.LogWarning("NULL THING:" + keyValuePair.Key, new object[0]);
						MessengerInternal.OrphanedMessages.Add(keyValuePair.Key);
					}
					else if (!UseTime)
					{
						global::EB.Debug.Log(string.Concat(new object[] { "Listener(", @delegate.Target, "):", keyValuePair.Key }), new object[0]);
					}
				}
			}
			global::EB.Debug.Log("MSGS:" + num, new object[0]);
			MessengerInternal.LastTime = global::UnityEngine.Time.time;
		}
	}

	// Token: 0x06000229 RID: 553 RVA: 0x0000C3AC File Offset: 0x0000A5AC
	public static void OnBroadcastToAll(string EventName, ref ArrayList CallbacksToFire)
	{
		HashSet<Delegate> hashSet = null;
		int hashCode = EventName.GetHashCode();
		if (MessengerInternal.s_BroadcastEventRegistry.TryGetValue(hashCode, out hashSet))
		{
			CallbacksToFire = new ArrayList(hashSet.Count);
			foreach (Delegate @delegate in hashSet)
			{
				MonoBehaviour monoBehaviour = @delegate.Target as MonoBehaviour;
				if (null != monoBehaviour && monoBehaviour.enabled)
				{
					CallbacksToFire.Add(@delegate);
				}
			}
			if (CallbacksToFire.Count == 0)
			{
				CallbacksToFire = null;
			}
		}
	}

	// Token: 0x04000190 RID: 400
	public static Dictionary<KeyValuePair<GameObject, int>, Delegate> s_EventRegistry = new Dictionary<KeyValuePair<GameObject, int>, Delegate>();

	// Token: 0x04000191 RID: 401
	public static Dictionary<int, HashSet<Delegate>> s_BroadcastEventRegistry = new Dictionary<int, HashSet<Delegate>>();

	// Token: 0x04000192 RID: 402
	private static float LastTime = 0f;

	// Token: 0x04000193 RID: 403
	private static HashSet<int> OrphanedMessages = new HashSet<int>();
}
