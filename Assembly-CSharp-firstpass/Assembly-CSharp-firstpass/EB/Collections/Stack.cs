using System;
using System.Collections.Generic;

namespace EB.Collections
{
	// Token: 0x02000054 RID: 84
	public class Stack<T> : List<T>
	{
		// Token: 0x06000370 RID: 880 RVA: 0x00010F30 File Offset: 0x0000F130
		public void Push(T obj)
		{
			this.Add(obj);
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00010F3C File Offset: 0x0000F13C
		public T Peek()
		{
			return this[this.Count - 1];
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00010F4C File Offset: 0x0000F14C
		public T Pop()
		{
			T t = this[this.Count - 1];
			this.RemoveAt(this.Count - 1);
			return t;
		}
	}
}
