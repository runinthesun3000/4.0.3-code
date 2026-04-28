using System;
using System.Collections;

namespace EB
{
	// Token: 0x02000063 RID: 99
	public class Deferred : IDisposable
	{
		// Token: 0x060003C2 RID: 962 RVA: 0x00011B10 File Offset: 0x0000FD10
		public Deferred(int capacity)
		{
			this._list = new ArrayList(capacity);
			this._copy = new ArrayList(capacity);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00011B30 File Offset: 0x0000FD30
		public void Defer(Delegate callback, params object[] args)
		{
			ArrayList list = this._list;
			lock (list)
			{
				this._list.Add(new Deferred.Info
				{
					Callback = callback,
					Args = args
				});
			}
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00011B9C File Offset: 0x0000FD9C
		public void Dispose()
		{
			ArrayList list = this._list;
			lock (list)
			{
				this._list.Clear();
			}
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00011BEC File Offset: 0x0000FDEC
		public void Dispatch()
		{
			ArrayList list = this._list;
			lock (list)
			{
				if (this._list.Count == 0)
				{
					return;
				}
				this._copy.Clear();
				foreach (object obj in this._list)
				{
					this._copy.Add(obj);
				}
				this._list.Clear();
			}
			foreach (object obj2 in this._copy)
			{
				Deferred.Info info = (Deferred.Info)obj2;
				info.Callback.DynamicInvoke(info.Args);
			}
			this._copy.Clear();
		}

		// Token: 0x04000205 RID: 517
		private ArrayList _list;

		// Token: 0x04000206 RID: 518
		private ArrayList _copy;

		// Token: 0x02000064 RID: 100
		private struct Info
		{
			// Token: 0x04000207 RID: 519
			public Delegate Callback;

			// Token: 0x04000208 RID: 520
			public object[] Args;
		}
	}
}
