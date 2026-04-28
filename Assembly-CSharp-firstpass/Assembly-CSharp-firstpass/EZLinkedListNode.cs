using System;

// Token: 0x0200000A RID: 10
public class EZLinkedListNode<T> : IEZLinkedListItem<EZLinkedListNode<T>>
{
	// Token: 0x06000036 RID: 54 RVA: 0x00002B00 File Offset: 0x00000D00
	public EZLinkedListNode(T v)
	{
		this.val = v;
	}

	// Token: 0x17000005 RID: 5
	// (get) Token: 0x06000037 RID: 55 RVA: 0x00002B10 File Offset: 0x00000D10
	// (set) Token: 0x06000038 RID: 56 RVA: 0x00002B18 File Offset: 0x00000D18
	public EZLinkedListNode<T> prev
	{
		get
		{
			return this.m_prev;
		}
		set
		{
			this.m_prev = value;
		}
	}

	// Token: 0x17000006 RID: 6
	// (get) Token: 0x06000039 RID: 57 RVA: 0x00002B24 File Offset: 0x00000D24
	// (set) Token: 0x0600003A RID: 58 RVA: 0x00002B2C File Offset: 0x00000D2C
	public EZLinkedListNode<T> next
	{
		get
		{
			return this.m_next;
		}
		set
		{
			this.m_next = value;
		}
	}

	// Token: 0x0400001A RID: 26
	public T val;

	// Token: 0x0400001B RID: 27
	private EZLinkedListNode<T> m_prev;

	// Token: 0x0400001C RID: 28
	private EZLinkedListNode<T> m_next;
}
