using System;
using UnityEngine;

// Token: 0x020001F9 RID: 505
[AddComponentMenu("NGUI/Examples/Shader Quality")]
[ExecuteInEditMode]
public class ShaderQuality : MonoBehaviour
{
	// Token: 0x06000EF1 RID: 3825 RVA: 0x0003EFA4 File Offset: 0x0003D1A4
	private void Update()
	{
		int num = (QualitySettings.GetQualityLevel() + 1) * 100;
		if (this.mCurrent != num)
		{
			this.mCurrent = num;
			Shader.globalMaximumLOD = this.mCurrent;
		}
	}

	// Token: 0x04000878 RID: 2168
	private int mCurrent = 600;
}
