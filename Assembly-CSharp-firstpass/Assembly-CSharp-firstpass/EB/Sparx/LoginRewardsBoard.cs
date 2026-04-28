using System;
using System.Collections;
using System.Collections.Generic;

namespace EB.Sparx
{
	// Token: 0x02000168 RID: 360
	public class LoginRewardsBoard
	{
		// Token: 0x06000A62 RID: 2658 RVA: 0x000302EC File Offset: 0x0002E4EC
		public LoginRewardsBoard(Hashtable data = null)
		{
			this.MaxRows = 0;
			this.MaxColumns = 0;
			this.Tiles = new List<LoginRewardsTile>();
			if (data != null)
			{
				this.MaxRows = Dot.Integer("rows", data, 0);
				this.MaxColumns = Dot.Integer("columns", data, 0);
				Hashtable hashtable = Dot.Object("items", data, null);
				if (hashtable != null)
				{
					for (int i = 0; i < this.MaxRows; i++)
					{
						Hashtable hashtable2 = Dot.Object(i.ToString(), hashtable, null);
						if (hashtable2 != null)
						{
							for (int j = 0; j < this.MaxColumns; j++)
							{
								Hashtable hashtable3 = Dot.Object(j.ToString(), hashtable2, null);
								if (hashtable3 != null)
								{
									LoginRewardsTile loginRewardsTile = new LoginRewardsTile(i, j, hashtable3);
									if (loginRewardsTile.IsValid)
									{
										this.Tiles.Add(loginRewardsTile);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x000303D4 File Offset: 0x0002E5D4
		// (set) Token: 0x06000A64 RID: 2660 RVA: 0x000303DC File Offset: 0x0002E5DC
		public int MaxRows { get; private set; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x000303E8 File Offset: 0x0002E5E8
		// (set) Token: 0x06000A66 RID: 2662 RVA: 0x000303F0 File Offset: 0x0002E5F0
		public int MaxColumns { get; private set; }

		// Token: 0x0400062D RID: 1581
		public List<LoginRewardsTile> Tiles;
	}
}
