using System;
using UnityEngine;

namespace EB
{
	// Token: 0x02000087 RID: 135
	public static class SafeAction
	{
		// Token: 0x060004B2 RID: 1202 RVA: 0x000172C4 File Offset: 0x000154C4
		public static Action Wrap(MonoBehaviour b, Action cb)
		{
			return delegate
			{
				if (b != null)
				{
					cb();
				}
			};
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x000172F4 File Offset: 0x000154F4
		public static Action<T> Wrap<T>(MonoBehaviour b, Action<T> cb)
		{
			return delegate(T obj)
			{
				if (b != null)
				{
					cb(obj);
				}
			};
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00017324 File Offset: 0x00015524
		public static Action<T, U> Wrap<T, U>(MonoBehaviour b, Action<T, U> cb)
		{
			return delegate(T obj1, U obj2)
			{
				if (b != null)
				{
					cb(obj1, obj2);
				}
			};
		}
	}
}
