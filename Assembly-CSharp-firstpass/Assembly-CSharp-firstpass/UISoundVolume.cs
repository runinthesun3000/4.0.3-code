using System;
using UnityEngine;

// Token: 0x02000229 RID: 553
[RequireComponent(typeof(UISlider))]
[AddComponentMenu("NGUI/Interaction/Sound Volume")]
public class UISoundVolume : MonoBehaviour
{
	// Token: 0x06001000 RID: 4096 RVA: 0x00046500 File Offset: 0x00044700
	private void Awake()
	{
		this.mSlider = base.GetComponent<UISlider>();
		this.mSlider.sliderValue = NGUITools.soundVolume;
		this.mSlider.eventReceiver = base.gameObject;
	}

	// Token: 0x06001001 RID: 4097 RVA: 0x0004653C File Offset: 0x0004473C
	private void OnSliderChange(float val)
	{
		NGUITools.soundVolume = val;
	}

	// Token: 0x040009B5 RID: 2485
	private UISlider mSlider;
}
