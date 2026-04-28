using System;
using System.Collections.Generic;

namespace EB.Collections
{
	// Token: 0x02000053 RID: 83
	public class Queue<T> : List<T>
	{
		// Token: 0x0600036A RID: 874 RVA: 0x00010EDC File Offset: 0x0000F0DC
		public Queue()
		{
		}

		// Token: 0x0600036B RID: 875 RVA: 0x00010EE4 File Offset: 0x0000F0E4
		public Queue(int capacity)
			: base(capacity)
		{
		}

		// Token: 0x0600036C RID: 876 RVA: 0x00010EF0 File Offset: 0x0000F0F0
		public void Enqueue(T obj)
		{
			this.Add(obj);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00010EFC File Offset: 0x0000F0FC
		public T Peek()
		{
			return this[0];
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00010F08 File Offset: 0x0000F108
		public T Dequeue()
		{
			T t = this[0];
			this.RemoveAt(0);
			return t;
		}
	}
}
