using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x0200011A RID: 282
[MenuItem(Path = "Actions/Turn Off Car Extras")]
public class SequenceAction_TurnOffCarExtras : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060006AB RID: 1707 RVA: 0x00028D70 File Offset: 0x00026F70
	[Entry]
	public void TurnOff()
	{
		GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
		if (gameObject != null)
		{
			if (this._disableHeadlights)
			{
				GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "Headlight");
				if (objectExactMatch != null)
				{
					objectExactMatch.SetActive(false);
				}
			}
			if (this._disableShadow)
			{
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject, "Shadow");
				if (objectExactMatch2 != null)
				{
					objectExactMatch2.SetActive(false);
				}
			}
			if (this._disableUnderglow)
			{
				GameObject objectExactMatch3 = Util.GetObjectExactMatch(gameObject, "Underglow");
				if (objectExactMatch3 != null)
				{
					objectExactMatch3.SetActive(false);
				}
			}
		}
	}

	// Token: 0x04000651 RID: 1617
	[Property]
	public bool _disableHeadlights;

	// Token: 0x04000652 RID: 1618
	[Property]
	public bool _disableShadow;

	// Token: 0x04000653 RID: 1619
	[Property]
	public bool _disableUnderglow;
}
