using System;
using UnityEngine;

// Token: 0x020001EC RID: 492
[AddComponentMenu("NGUI/Examples/Chat Input")]
[RequireComponent(typeof(UIInput))]
public class ChatInput : MonoBehaviour
{
	// Token: 0x06000ECB RID: 3787 RVA: 0x0003E2BC File Offset: 0x0003C4BC
	private void Start()
	{
		this.mInput = base.GetComponent<UIInput>();
		if (this.fillWithDummyData && this.textList != null)
		{
			for (int i = 0; i < 30; i++)
			{
				this.textList.Add(string.Concat(new object[]
				{
					(i % 2 != 0) ? "[AAAAAA]" : "[FFFFFF]",
					"This is an example paragraph for the text list, testing line ",
					i,
					"[-]"
				}));
			}
		}
	}

	// Token: 0x06000ECC RID: 3788 RVA: 0x0003E350 File Offset: 0x0003C550
	private void Update()
	{
		if (Input.GetKeyUp(KeyCode.Return))
		{
			if (!this.mIgnoreNextEnter && !this.mInput.selected)
			{
				this.mInput.selected = true;
			}
			this.mIgnoreNextEnter = false;
		}
	}

	// Token: 0x06000ECD RID: 3789 RVA: 0x0003E398 File Offset: 0x0003C598
	private void OnSubmit()
	{
		if (this.textList != null)
		{
			string text = NGUITools.StripSymbols(this.mInput.text);
			if (!string.IsNullOrEmpty(text))
			{
				this.textList.Add(text);
				this.mInput.text = string.Empty;
				this.mInput.selected = false;
			}
		}
		this.mIgnoreNextEnter = true;
	}

	// Token: 0x0400084E RID: 2126
	public UITextList textList;

	// Token: 0x0400084F RID: 2127
	public bool fillWithDummyData;

	// Token: 0x04000850 RID: 2128
	private UIInput mInput;

	// Token: 0x04000851 RID: 2129
	private bool mIgnoreNextEnter;
}
