using System;
using EB;
using EB.Sequence;
using EB.Sequence.Runtime;
using UnityEngine;

// Token: 0x020000DF RID: 223
[MenuItem(Path = "Actions/Override PI Display")]
public class SequenceAction_OverridePIDisplay : global::EB.Sequence.Runtime.Action
{
	// Token: 0x060005FE RID: 1534 RVA: 0x00024B5C File Offset: 0x00022D5C
	[Entry]
	public void In()
	{
		global::EB.Debug.LogWarning("Attempting to override PI Display", new object[0]);
		if (this.OverridePlayerPI)
		{
			GameObject gameObject = GameObject.Find("LOCATOR_PLAYER");
			if (gameObject != null)
			{
				GameObject objectExactMatch = Util.GetObjectExactMatch(gameObject, "PILabel");
				if (objectExactMatch != null)
				{
					UILabel component = objectExactMatch.GetComponent<UILabel>();
					if (component != null)
					{
						component.text = this.PI.ToString();
					}
				}
			}
		}
		if (this.OverrideAIPI)
		{
			GameObject gameObject2 = GameObject.Find("LOCATOR_AI");
			if (gameObject2 != null)
			{
				GameObject objectExactMatch2 = Util.GetObjectExactMatch(gameObject2, "PILabel");
				if (objectExactMatch2 != null)
				{
					UILabel component2 = objectExactMatch2.GetComponent<UILabel>();
					if (component2 != null)
					{
						component2.text = this.PI.ToString();
					}
				}
			}
		}
		this.Out.Invoke();
	}

	// Token: 0x04000570 RID: 1392
	[Property]
	public float PI;

	// Token: 0x04000571 RID: 1393
	[Property]
	public bool OverridePlayerPI;

	// Token: 0x04000572 RID: 1394
	[Property]
	public bool OverrideAIPI;

	// Token: 0x04000573 RID: 1395
	[Trigger]
	public Trigger Out = new Trigger();
}
