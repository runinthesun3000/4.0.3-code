using System;
using System.Collections;

namespace EB.Sparx
{
	// Token: 0x0200015E RID: 350
	public class InventoryConfig
	{
		// Token: 0x040005F8 RID: 1528
		public InventoryListener Listener = new DefaultInventoryListener();

		// Token: 0x040005F9 RID: 1529
		public bool Enabled = true;

		// Token: 0x040005FA RID: 1530
		public Hashtable StartingInventory = new Hashtable();
	}
}
