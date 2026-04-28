using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000167 RID: 359
	public class LoginRewardsTileClaim
	{
		// Token: 0x06000A59 RID: 2649 RVA: 0x0003015C File Offset: 0x0002E35C
		public LoginRewardsTileClaim(Hashtable data = null)
		{
			this.X = 0;
			this.Y = 0;
			this.Prizes = new List<RedeemerItem>();
			if (data != null)
			{
				this.X = Dot.Integer("x", data, 0);
				this.Y = Dot.Integer("y", data, 0);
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

		// Token: 0x06000A5A RID: 2650 RVA: 0x00030238 File Offset: 0x0002E438
		public bool IsValid(LoginRewardsBoard board)
		{
			return this.X >= 0 && this.X < board.MaxRows && this.Y >= 0 && this.Y < board.MaxColumns;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x00030280 File Offset: 0x0002E480
		public override string ToString()
		{
			return string.Format("({0},{1})", this.X, this.Y);
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x000302B0 File Offset: 0x0002E4B0
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x000302B8 File Offset: 0x0002E4B8
		public int X { get; private set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x000302C4 File Offset: 0x0002E4C4
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x000302CC File Offset: 0x0002E4CC
		public int Y { get; private set; }

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x000302D8 File Offset: 0x0002E4D8
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x000302E0 File Offset: 0x0002E4E0
		public List<RedeemerItem> Prizes { get; private set; }
	}
}
