using System;
using System.Collections;

namespace EB.Collections
{
	// Token: 0x02000056 RID: 86
	public class CircularBuffer : IEnumerable
	{
		// Token: 0x06000374 RID: 884 RVA: 0x00010F90 File Offset: 0x0000F190
		public CircularBuffer(int size)
		{
			this._buffer = new object[size];
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00010FA4 File Offset: 0x0000F1A4
		public void Clear()
		{
			this._head = (this._tail = 0);
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00010FC4 File Offset: 0x0000F1C4
		public int Count
		{
			get
			{
				return (this._tail + this._buffer.Length - this._head) % this._buffer.Length;
			}
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00010FE8 File Offset: 0x0000F1E8
		public object[] ToArray()
		{
			object[] array = new object[this.Count];
			for (int i = 0; i < array.Length; i++)
			{
				int num = (this._head + i) % this._buffer.Length;
				array[i] = this._buffer[num];
			}
			return array;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00011034 File Offset: 0x0000F234
		public void Push(object obj)
		{
			this._buffer[this._tail] = obj;
			this._tail = (this._tail + 1) % this._buffer.Length;
			if (this._tail == this._head)
			{
				this._head = (this._head + 1) % this._buffer.Length;
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00011090 File Offset: 0x0000F290
		public IEnumerator GetEnumerator()
		{
			for (int i = this._head; i != this._tail; i = (i + 1) % this._buffer.Length)
			{
				yield return this._buffer[i];
			}
			yield break;
		}

		// Token: 0x040001EE RID: 494
		private object[] _buffer;

		// Token: 0x040001EF RID: 495
		private int _head;

		// Token: 0x040001F0 RID: 496
		private int _tail;
	}
}
