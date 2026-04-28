using System;
using EB.Sequence;
using UnityEngine;

// Token: 0x020001B0 RID: 432
public class DriftLight : MonoBehaviour
{
	// Token: 0x06000A6F RID: 2671 RVA: 0x00041190 File Offset: 0x0003F390
	private void Start()
	{
		this._thisSprite = base.gameObject.GetComponent<UISprite>();
		global::UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06000A70 RID: 2672 RVA: 0x000411B0 File Offset: 0x0003F3B0
	private void OnTriggerEnter(Collider col)
	{
		if (col.tag == "Player")
		{
			EB.Sequence.Component.Activate(base.gameObject, this.lightNumber.ToString(), typeof(SequenceEvent_DriftLightsMessage));
		}
	}

	// Token: 0x04000A69 RID: 2665
	private UISprite _thisSprite;

	// Token: 0x04000A6A RID: 2666
	public Color _onColor;

	// Token: 0x04000A6B RID: 2667
	public int lightNumber;
}
