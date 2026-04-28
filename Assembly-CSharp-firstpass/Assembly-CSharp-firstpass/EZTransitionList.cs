using System;

// Token: 0x0200000C RID: 12
[Serializable]
public class EZTransitionList
{
	// Token: 0x06000048 RID: 72 RVA: 0x00003018 File Offset: 0x00001218
	public EZTransitionList(EZTransition[] l)
	{
		this.list = l;
	}

	// Token: 0x06000049 RID: 73 RVA: 0x00003034 File Offset: 0x00001234
	public EZTransitionList()
	{
		this.list = new EZTransition[0];
	}

	// Token: 0x0600004A RID: 74 RVA: 0x00003054 File Offset: 0x00001254
	public void Clone(int source, bool force)
	{
		if (source >= this.list.Length)
		{
			return;
		}
		EZTransition eztransition = this.list[source];
		if (!force && eztransition.animationTypes.Length < 1)
		{
			return;
		}
		for (int i = 0; i < this.list.Length; i++)
		{
			if (i != source && (force || !this.list[i].initialized))
			{
				this.list[i].Copy(eztransition);
			}
		}
	}

	// Token: 0x0600004B RID: 75 RVA: 0x000030D4 File Offset: 0x000012D4
	public void CloneAsNeeded(int source)
	{
		this.Clone(source, false);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x000030E0 File Offset: 0x000012E0
	public void CloneAll(int source)
	{
		this.Clone(source, true);
	}

	// Token: 0x0600004D RID: 77 RVA: 0x000030EC File Offset: 0x000012EC
	public void MarkAllInitialized()
	{
		for (int i = 0; i < this.list.Length; i++)
		{
			this.list[i].initialized = true;
		}
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00003120 File Offset: 0x00001320
	public string[] GetTransitionNames()
	{
		if (this.list == null)
		{
			return null;
		}
		string[] array = new string[this.list.Length];
		for (int i = 0; i < this.list.Length; i++)
		{
			array[i] = this.list[i].name;
		}
		return array;
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00003174 File Offset: 0x00001374
	public void CopyTo(EZTransitionList target)
	{
		this.CopyTo(target, false);
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00003180 File Offset: 0x00001380
	public void CopyTo(EZTransitionList target, bool copyInit)
	{
		if (target == null)
		{
			return;
		}
		if (target.list == null)
		{
			return;
		}
		int num = 0;
		while (num < this.list.Length && num < target.list.Length)
		{
			if (target.list[num] != null)
			{
				target.list[num].Copy(this.list[num]);
				if (copyInit)
				{
					target.list[num].initialized = this.list[num].initialized;
				}
			}
			num++;
		}
	}

	// Token: 0x06000051 RID: 81 RVA: 0x00003210 File Offset: 0x00001410
	public void CopyToNew(EZTransitionList target)
	{
		this.CopyToNew(target, false);
	}

	// Token: 0x06000052 RID: 82 RVA: 0x0000321C File Offset: 0x0000141C
	public void CopyToNew(EZTransitionList target, bool copyInit)
	{
		if (target == null)
		{
			return;
		}
		if (target.list == null)
		{
			return;
		}
		target.list = new EZTransition[this.list.Length];
		for (int i = 0; i < target.list.Length; i++)
		{
			target.list[i] = new EZTransition(this.list[i].name);
		}
		this.CopyTo(target, copyInit);
	}

	// Token: 0x04000023 RID: 35
	public EZTransition[] list = new EZTransition[0];
}
