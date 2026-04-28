using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000235 RID: 565
public class ByteReader
{
	// Token: 0x0600103D RID: 4157 RVA: 0x00047B6C File Offset: 0x00045D6C
	public ByteReader(byte[] bytes)
	{
		this.mBuffer = bytes;
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x00047B7C File Offset: 0x00045D7C
	public ByteReader(TextAsset asset)
	{
		this.mBuffer = asset.bytes;
	}

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x0600103F RID: 4159 RVA: 0x00047B90 File Offset: 0x00045D90
	public bool canRead
	{
		get
		{
			return this.mBuffer != null && this.mOffset < this.mBuffer.Length;
		}
	}

	// Token: 0x06001040 RID: 4160 RVA: 0x00047BB0 File Offset: 0x00045DB0
	private static string ReadLine(byte[] buffer, int start, int count)
	{
		return Encoding.UTF8.GetString(buffer, start, count);
	}

	// Token: 0x06001041 RID: 4161 RVA: 0x00047BC0 File Offset: 0x00045DC0
	public string ReadLine()
	{
		int num = this.mBuffer.Length;
		while (this.mOffset < num && this.mBuffer[this.mOffset] < 32)
		{
			this.mOffset++;
		}
		int i = this.mOffset;
		if (i < num)
		{
			while (i < num)
			{
				int num2 = (int)this.mBuffer[i++];
				if (num2 == 10 || num2 == 13)
				{
					IL_0081:
					string text = ByteReader.ReadLine(this.mBuffer, this.mOffset, i - this.mOffset - 1);
					this.mOffset = i;
					return text;
				}
			}
			i++;
			goto IL_0081;
		}
		this.mOffset = num;
		return null;
	}

	// Token: 0x06001042 RID: 4162 RVA: 0x00047C80 File Offset: 0x00045E80
	public Dictionary<string, string> ReadDictionary()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		char[] array = new char[] { '=' };
		while (this.canRead)
		{
			string text = this.ReadLine();
			if (text == null)
			{
				break;
			}
			string[] array2 = text.Split(array, 2, StringSplitOptions.RemoveEmptyEntries);
			if (array2.Length == 2)
			{
				string text2 = array2[0].Trim();
				string text3 = array2[1].Trim();
				dictionary[text2] = text3;
			}
		}
		return dictionary;
	}

	// Token: 0x04000A01 RID: 2561
	private byte[] mBuffer;

	// Token: 0x04000A02 RID: 2562
	private int mOffset;
}
