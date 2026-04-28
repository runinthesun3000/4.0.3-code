using System;

// Token: 0x02000009 RID: 9
public class EZLinkedListIterator<T> where T : IEZLinkedListItem<T>
{
	// Token: 0x17000003 RID: 3
	// (get) Token: 0x0600002F RID: 47 RVA: 0x00002A0C File Offset: 0x00000C0C
	// (set) Token: 0x06000030 RID: 48 RVA: 0x00002A14 File Offset: 0x00000C14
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

	// Token: 0x06000031 RID: 49 RVA: 0x00002A20 File Offset: 0x00000C20
	public bool Begin(EZLinkedList<T> l)
	{
		this.list = l;
		this.cur = l.Head;
		return this.cur == null;
	}

	// Token: 0x06000032 RID: 50 RVA: 0x00002A44 File Offset: 0x00000C44
	public void End()
	{
		this.list.End(this);
	}

	// Token: 0x17000004 RID: 4
	// (get) Token: 0x06000033 RID: 51 RVA: 0x00002A54 File Offset: 0x00000C54
	public bool Done
	{
		get
		{
			return this.cur == null;
		}
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00002A64 File Offset: 0x00000C64
	public bool Next()
	{
		if (this.cur != null)
		{
			this.cur = this.cur.next;
		}
		if (this.cur == null)
		{
			this.list.End(this);
			return false;
		}
		return true;
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00002AB8 File Offset: 0x00000CB8
	public bool NextNoRemove()
	{
		if (this.cur != null)
		{
			this.cur = this.cur.next;
		}
		return this.cur != null;
	}

	// Token: 0x04000018 RID: 24
	protected T cur;

	// Token: 0x04000019 RID: 25
	protected EZLinkedList<T> list;
}
