using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000165 RID: 357
	public class LoginRewardsTile
	{
		// Token: 0x06000A4B RID: 2635 RVA: 0x0002FF4C File Offset: 0x0002E14C
		public LoginRewardsTile(int x, int y, Hashtable data = null)
		{
			this.X = x;
			this.Y = y;
			this.Type = LoginRewardsTile.TileType.Empty;
			this.Data = string.Empty;
			this.Prizes = new List<RedeemerItem>();
			if (data != null)
			{
				this.Type = Dot.Enum<LoginRewardsTile.TileType>("type", data, LoginRewardsTile.TileType.Empty);
				this.Data = Dot.String("data", data, string.Empty);
				ArrayList arrayList = Dot.Array("prizes", data, null);
				if (arrayList != null)
				{
					foreach (object obj in arrayList)
					{
						Hashtable hashtable = obj as Hashtable;
						if (hashtable != null)
						{
							this.Prizes.Add(new RedeemerItem(hashtable));
						}
					}
				}
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x00030040 File Offset: 0x0002E240
		public bool IsValid
		{
			get
			{
				return this.Type != LoginRewardsTile.TileType.Empty;
			}
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x00030050 File Offset: 0x0002E250
		public override string ToString()
		{
			string text = "({0},{1}) : {2} -> {3}";
			object[] array = new object[4];
			array[0] = this.X;
			array[1] = this.Y;
			array[2] = this.Type;
			int num = 3;
			object obj;
			if (this.Prizes.Count > 0)
			{
				obj = string.Join(",", this.Prizes.ConvertAll<string>((RedeemerItem p) => p.ToString()).ToArray());
			}
			else
			{
				obj = this.Data;
			}
			array[num] = obj;
			return string.Format(text, array);
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x000300F0 File Offset: 0x0002E2F0
		// (set) Token: 0x06000A4F RID: 2639 RVA: 0x000300F8 File Offset: 0x0002E2F8
		public int X { get; private set; }

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x00030104 File Offset: 0x0002E304
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x0003010C File Offset: 0x0002E30C
		public int Y { get; private set; }

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x00030118 File Offset: 0x0002E318
		// (set) Token: 0x06000A53 RID: 2643 RVA: 0x00030120 File Offset: 0x0002E320
		public LoginRewardsTile.TileType Type { get; private set; }

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x0003012C File Offset: 0x0002E32C
		// (set) Token: 0x06000A55 RID: 2645 RVA: 0x00030134 File Offset: 0x0002E334
		public string Data { get; private set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000A56 RID: 2646 RVA: 0x00030140 File Offset: 0x0002E340
		// (set) Token: 0x06000A57 RID: 2647 RVA: 0x00030148 File Offset: 0x0002E348
		public List<RedeemerItem> Prizes { get; private set; }

		// Token: 0x02000166 RID: 358
		public enum TileType
		{
			// Token: 0x04000626 RID: 1574
			Empty,
			// Token: 0x04000627 RID: 1575
			Prize,
			// Token: 0x04000628 RID: 1576
			Mystery,
			// Token: 0x04000629 RID: 1577
			Advance
		}
	}
}
