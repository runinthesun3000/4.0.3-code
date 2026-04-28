using System;
using UnityEngine;

// Token: 0x020001F4 RID: 500
[AddComponentMenu("NGUI/Examples/Load Level On Click")]
public class LoadLevelOnClick : MonoBehaviour
{
	// Token: 0x06000EE4 RID: 3812 RVA: 0x0003E9AC File Offset: 0x0003CBAC
	private void OnClick()
	{
		if (!string.IsNullOrEmpty(this.levelName))
		{
			Application.LoadLevel(this.levelName);
		}
	}

	// Token: 0x04000867 RID: 2151
	public string levelName;
}
