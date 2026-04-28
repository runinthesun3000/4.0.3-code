using System;
using UnityEngine;

namespace EB.Director.Runtime
{
	// Token: 0x020000B2 RID: 178
	public abstract class ComponentTrackInstance : BlendableTrackInstance
	{
		// Token: 0x060005B3 RID: 1459 RVA: 0x0001CAB4 File Offset: 0x0001ACB4
		public override void SaveState()
		{
			if (this._target != null)
			{
				string targetName = this._group.targetName;
				this._component = (Behaviour)this._target.GetComponent(targetName);
				if (this._component == null)
				{
					this._component = (Behaviour)this._target.AddComponent(targetName);
					this._component.enabled = false;
					this._added = true;
				}
			}
			else
			{
				Debug.LogError("Failed to get target for component enable", new object[0]);
			}
			base.SaveState();
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001CB4C File Offset: 0x0001AD4C
		public override void RestoreState()
		{
			base.RestoreState();
			if (this._component != null && this._added)
			{
				global::UnityEngine.Object.Destroy(this._component);
			}
		}

		// Token: 0x04000358 RID: 856
		protected Behaviour _component;

		// Token: 0x04000359 RID: 857
		private bool _added;
	}
}
