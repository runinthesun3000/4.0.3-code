using System;
using UnityEngine;

// Token: 0x02000247 RID: 583
[ExecuteInEditMode]
[RequireComponent(typeof(UIWidget))]
public class AnimatedColor : MonoBehaviour
{
	// Token: 0x0600110E RID: 4366 RVA: 0x0004C41C File Offset: 0x0004A61C
	private void Awake()
	{
		this.mLabel = base.GetComponent<UILabel>();
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x0004C42C File Offset: 0x0004A62C
	private void Update()
	{
		this.mLabel.color = this.color;
	}

	// Token: 0x04000A79 RID: 2681
	public Color color = Color.white;

	// Token: 0x04000A7A RID: 2682
	private UILabel mLabel;
}
