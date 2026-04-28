using System;
using System.Collections;
using UnityEngine;

namespace EB
{
	// Token: 0x02000057 RID: 87
	public class Coroutines
	{
		// Token: 0x0600037C RID: 892 RVA: 0x000110B8 File Offset: 0x0000F2B8
		public static Coroutine Run(IEnumerator function)
		{
			if (Coroutines._this == null)
			{
				GameObject gameObject = new GameObject("COROUTINES");
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				global::UnityEngine.Object.DontDestroyOnLoad(gameObject);
				Coroutines._this = gameObject.AddComponent<CoreCoroutines>();
			}
			return Coroutines._this.StartCoroutine(function);
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00011104 File Offset: 0x0000F304
		public static object SetUpdate(Action cb)
		{
			Coroutines.IntervalHandle intervalHandle = new Coroutines.IntervalHandle();
			Coroutines.Run(Coroutines._SetUpdate(intervalHandle, cb));
			return intervalHandle;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00011128 File Offset: 0x0000F328
		public static void ClearUpdate(object handle)
		{
			if (handle != null && handle is Coroutines.IntervalHandle)
			{
				((Coroutines.IntervalHandle)handle).Running = false;
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00011148 File Offset: 0x0000F348
		public static object SetInterval(Action cb, int ms)
		{
			Coroutines.IntervalHandle intervalHandle = new Coroutines.IntervalHandle();
			Coroutines.Run(Coroutines._SetInterval(intervalHandle, cb, ms));
			return intervalHandle;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0001116C File Offset: 0x0000F36C
		public static void ClearInterval(object handle)
		{
			if (handle != null && handle is Coroutines.IntervalHandle)
			{
				((Coroutines.IntervalHandle)handle).Running = false;
			}
		}

		// Token: 0x06000381 RID: 897 RVA: 0x0001118C File Offset: 0x0000F38C
		private static IEnumerator _SetUpdate(Coroutines.IntervalHandle handle, Action cb)
		{
			while (handle.Running)
			{
				cb();
				yield return 1;
			}
			yield break;
			yield break;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000111BC File Offset: 0x0000F3BC
		private static IEnumerator _SetInterval(Coroutines.IntervalHandle handle, Action cb, int ms)
		{
			float seconds = (float)ms / 1000f;
			for (;;)
			{
				float end = Time.realtimeSinceStartup + seconds;
				while (Time.realtimeSinceStartup < end)
				{
					yield return 1;
				}
				if (!handle.Running)
				{
					break;
				}
				cb();
			}
			yield break;
			yield break;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x000111FC File Offset: 0x0000F3FC
		public static object SetTimeout(Action cb, int ms)
		{
			Coroutines.IntervalHandle intervalHandle = new Coroutines.IntervalHandle();
			intervalHandle.Couroutine = Coroutines.Run(Coroutines._SetTimeout(intervalHandle, cb, ms));
			return intervalHandle;
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00011224 File Offset: 0x0000F424
		public static void ClearTimeout(object handle)
		{
			if (handle != null && handle is Coroutines.IntervalHandle)
			{
				((Coroutines.IntervalHandle)handle).Running = false;
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00011244 File Offset: 0x0000F444
		private static IEnumerator _SetTimeout(Coroutines.IntervalHandle handle, Action cb, int ms)
		{
			float seconds = (float)ms / 1000f;
			yield return new WaitForSeconds(seconds);
			if (handle.Running)
			{
				cb();
			}
			yield break;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00011284 File Offset: 0x0000F484
		public static Coroutine NextFrame(Action cb)
		{
			return Coroutines.Run(Coroutines._NextFrame(cb));
		}

		// Token: 0x06000387 RID: 903 RVA: 0x00011294 File Offset: 0x0000F494
		private static IEnumerator _NextFrame(Action cb)
		{
			yield return 1;
			cb();
			yield break;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x000112B8 File Offset: 0x0000F4B8
		public static Coroutine EndOfFrame(Action cb)
		{
			return Coroutines.Run(Coroutines._EndOfFrame(cb));
		}

		// Token: 0x06000389 RID: 905 RVA: 0x000112C8 File Offset: 0x0000F4C8
		private static IEnumerator _EndOfFrame(Action cb)
		{
			yield return new WaitForEndOfFrame();
			cb();
			yield break;
		}

		// Token: 0x040001F1 RID: 497
		private static CoreCoroutines _this;

		// Token: 0x02000058 RID: 88
		private class IntervalHandle
		{
			// Token: 0x040001F2 RID: 498
			public bool Running = true;

			// Token: 0x040001F3 RID: 499
			public Coroutine Couroutine;
		}
	}
}
