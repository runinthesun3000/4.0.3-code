using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000234 RID: 564
public class BetterList<T>
{
	// Token: 0x0600102E RID: 4142 RVA: 0x000476A0 File Offset: 0x000458A0
	public IEnumerator<T> GetEnumerator()
	{
		if (this.buffer != null)
		{
			for (int i = 0; i < this.size; i++)
			{
				yield return this.buffer[i];
			}
		}
		yield break;
	}

	// Token: 0x1700024E RID: 590
	public T this[int i]
	{
		get
		{
			return this.buffer[i];
		}
		set
		{
			this.buffer[i] = value;
		}
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x000476DC File Offset: 0x000458DC
	private void AllocateMore()
	{
		T[] array = ((this.buffer == null) ? new T[32] : new T[Mathf.Max(this.buffer.Length << 1, 32)]);
		if (this.buffer != null && this.size > 0)
		{
			this.buffer.CopyTo(array, 0);
		}
		this.buffer = array;
	}

	// Token: 0x06001032 RID: 4146 RVA: 0x00047744 File Offset: 0x00045944
	private void Trim()
	{
		if (this.size > 0)
		{
			if (this.size < this.buffer.Length)
			{
				T[] array = new T[this.size];
				for (int i = 0; i < this.size; i++)
				{
					array[i] = this.buffer[i];
				}
				this.buffer = array;
			}
		}
		else
		{
			this.buffer = null;
		}
	}

	// Token: 0x06001033 RID: 4147 RVA: 0x000477BC File Offset: 0x000459BC
	public void Clear()
	{
		this.size = 0;
	}

	// Token: 0x06001034 RID: 4148 RVA: 0x000477C8 File Offset: 0x000459C8
	public void Add(T item)
	{
		if (this.buffer == null || this.size == this.buffer.Length)
		{
			this.AllocateMore();
		}
		this.buffer[this.size++] = item;
	}

	// Token: 0x06001035 RID: 4149 RVA: 0x00047818 File Offset: 0x00045A18
	public void Copy(BetterList<T> list)
	{
		this.Copy(list.buffer, list.size);
	}

	// Token: 0x06001036 RID: 4150 RVA: 0x0004782C File Offset: 0x00045A2C
	public void Copy(T[] items, int count)
	{
		if (items == null)
		{
			return;
		}
		if (this.buffer == null || this.buffer.Length < this.size + count)
		{
			int num = Mathf.NextPowerOfTwo(this.size + count);
			T[] array = new T[num];
			if (this.buffer != null)
			{
				Array.Copy(this.buffer, array, this.size);
			}
			this.buffer = array;
		}
		Array.Copy(items, 0, this.buffer, this.size, count);
		this.size += count;
	}

	// Token: 0x06001037 RID: 4151 RVA: 0x000478BC File Offset: 0x00045ABC
	public void Insert(int index, T item)
	{
		if (this.buffer == null || this.size == this.buffer.Length)
		{
			this.AllocateMore();
		}
		if (index < this.size)
		{
			for (int i = this.size; i > index; i--)
			{
				this.buffer[i] = this.buffer[i - 1];
			}
			this.buffer[index] = item;
			this.size++;
		}
		else
		{
			this.Add(item);
		}
	}

	// Token: 0x06001038 RID: 4152 RVA: 0x00047954 File Offset: 0x00045B54
	public bool Contains(T item)
	{
		if (this.buffer == null)
		{
			return false;
		}
		for (int i = 0; i < this.size; i++)
		{
			if (this.buffer[i].Equals(item))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001039 RID: 4153 RVA: 0x000479AC File Offset: 0x00045BAC
	public bool Remove(T item)
	{
		if (this.buffer != null)
		{
			EqualityComparer<T> @default = EqualityComparer<T>.Default;
			for (int i = 0; i < this.size; i++)
			{
				if (@default.Equals(this.buffer[i], item))
				{
					this.size--;
					this.buffer[i] = default(T);
					for (int j = i; j < this.size; j++)
					{
						this.buffer[j] = this.buffer[j + 1];
					}
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600103A RID: 4154 RVA: 0x00047A50 File Offset: 0x00045C50
	public void RemoveAt(int index)
	{
		if (this.buffer != null && index < this.size)
		{
			this.size--;
			this.buffer[index] = default(T);
			for (int i = index; i < this.size; i++)
			{
				this.buffer[i] = this.buffer[i + 1];
			}
		}
	}

	// Token: 0x0600103B RID: 4155 RVA: 0x00047AC8 File Offset: 0x00045CC8
	public T[] ToArray()
	{
		this.Trim();
		return this.buffer;
	}

	// Token: 0x0600103C RID: 4156 RVA: 0x00047AD8 File Offset: 0x00045CD8
	public void Sort(Comparison<T> comparer)
	{
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = 1; i < this.size; i++)
			{
				if (comparer(this.buffer[i - 1], this.buffer[i]) > 0)
				{
					T t = this.buffer[i];
					this.buffer[i] = this.buffer[i - 1];
					this.buffer[i - 1] = t;
					flag = true;
				}
			}
		}
	}

	// Token: 0x040009FF RID: 2559
	public T[] buffer;

	// Token: 0x04000A00 RID: 2560
	public int size;
}
