using System;
using System.Collections.Generic;

// Token: 0x0200000B RID: 11
public class EZLinkedList<T> where T : IEZLinkedListItem<T>
{
	// Token: 0x17000007 RID: 7
	// (get) Token: 0x0600003C RID: 60 RVA: 0x00002B58 File Offset: 0x00000D58
	public int Count
	{
		get
		{
			return this.count;
		}
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x0600003D RID: 61 RVA: 0x00002B60 File Offset: 0x00000D60
	public bool Empty
	{
		get
		{
			return this.head == null;
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x0600003E RID: 62 RVA: 0x00002B70 File Offset: 0x00000D70
	public T Head
	{
		get
		{
			return this.head;
		}
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x0600003F RID: 63 RVA: 0x00002B78 File Offset: 0x00000D78
	// (set) Token: 0x06000040 RID: 64 RVA: 0x00002B80 File Offset: 0x00000D80
	public T Current
	{
		get
		{
			return this.cur;
		}
		set
		{
			this.cur = value;
		}
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00002B8C File Offset: 0x00000D8C
	public EZLinkedListIterator<T> Begin()
	{
		EZLinkedListIterator<T> ezlinkedListIterator;
		if (this.freeIters.Count > 0)
		{
			ezlinkedListIterator = this.freeIters[this.freeIters.Count - 1];
			this.freeIters.RemoveAt(this.freeIters.Count - 1);
		}
		else
		{
			ezlinkedListIterator = new EZLinkedListIterator<T>();
		}
		this.iters.Add(ezlinkedListIterator);
		ezlinkedListIterator.Begin(this);
		return ezlinkedListIterator;
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00002BFC File Offset: 0x00000DFC
	public void End(EZLinkedListIterator<T> it)
	{
		if (this.iters.Remove(it))
		{
			this.freeIters.Add(it);
		}
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00002C1C File Offset: 0x00000E1C
	public bool Rewind()
	{
		this.cur = this.head;
		if (this.cur != null)
		{
			this.nextItem = this.cur.next;
			return true;
		}
		this.nextItem = default(T);
		return false;
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00002C70 File Offset: 0x00000E70
	public bool MoveNext()
	{
		this.cur = this.nextItem;
		if (this.cur != null)
		{
			this.nextItem = this.cur.next;
		}
		return this.cur != null;
	}

	// Token: 0x06000045 RID: 69 RVA: 0x00002CC4 File Offset: 0x00000EC4
	public void Add(T item)
	{
		if (this.head != null)
		{
			item.next = this.head;
			this.head.prev = item;
		}
		this.head = item;
		this.count++;
	}

	// Token: 0x06000046 RID: 70 RVA: 0x00002D1C File Offset: 0x00000F1C
	public void Remove(T item)
	{
		if (this.head == null || item == null)
		{
			return;
		}
		if (this.head.Equals(item))
		{
			this.head = item.next;
			if (this.iters.Count > 0)
			{
				for (int i = 0; i < this.iters.Count; i++)
				{
					if (this.iters[i].Current != null)
					{
						T t = this.iters[i].Current;
						if (t.Equals(item))
						{
							this.iters[i].Current = item.next;
						}
					}
				}
			}
		}
		else
		{
			if (this.iters.Count > 0)
			{
				for (int j = 0; j < this.iters.Count; j++)
				{
					if (this.iters[j].Current != null)
					{
						T t2 = this.iters[j].Current;
						if (t2.Equals(item))
						{
							this.iters[j].Current = item.prev;
						}
					}
				}
			}
			if (item.next != null)
			{
				T prev = item.prev;
				prev.next = item.next;
				T next = item.next;
				next.prev = item.prev;
			}
			else if (item.prev != null)
			{
				T prev2 = item.prev;
				prev2.next = default(T);
			}
		}
		item.next = default(T);
		item.prev = default(T);
		this.count--;
	}

	// Token: 0x06000047 RID: 71 RVA: 0x00002F80 File Offset: 0x00001180
	public void Clear()
	{
		if (this.head == null)
		{
			return;
		}
		this.cur = this.head;
		this.head = default(T);
		do
		{
			T next = this.cur.next;
			this.cur.prev = default(T);
			this.cur.next = default(T);
			this.cur = next;
		}
		while (this.cur != null);
	}

	// Token: 0x0400001D RID: 29
	private List<EZLinkedListIterator<T>> iters = new List<EZLinkedListIterator<T>>();

	// Token: 0x0400001E RID: 30
	private List<EZLinkedListIterator<T>> freeIters = new List<EZLinkedListIterator<T>>();

	// Token: 0x0400001F RID: 31
	protected T head;

	// Token: 0x04000020 RID: 32
	protected T cur;

	// Token: 0x04000021 RID: 33
	protected T nextItem;

	// Token: 0x04000022 RID: 34
	protected int count;
}
