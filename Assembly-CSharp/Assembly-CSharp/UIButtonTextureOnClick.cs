using System;
using System.Collections;
using EB;
using UnityEngine;

// Token: 0x0200032D RID: 813
public class UIButtonTextureOnClick : MonoBehaviour
{
	// Token: 0x1400000C RID: 12
	// (add) Token: 0x06001881 RID: 6273 RVA: 0x000A7218 File Offset: 0x000A5418
	// (remove) Token: 0x06001882 RID: 6274 RVA: 0x000A724C File Offset: 0x000A544C
	public event UIButtonTextureOnClick.buttonEventHandler onButtonClick
	{
		add
		{
			if (this._onButtonClick.IndexOf(value) < 0)
			{
				global::EB.Debug.Log("Adding a button event handler", new object[0]);
				this._onButtonClick.Add(value);
			}
		}
		remove
		{
			this._onButtonClick.Remove(value);
		}
	}

	// Token: 0x06001883 RID: 6275 RVA: 0x000A725C File Offset: 0x000A545C
	private void Start()
	{
		GameObject objectExactMatch = Util.GetObjectExactMatch(base.gameObject, "Background");
		if (objectExactMatch != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(objectExactMatch);
			uieventListener.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener.onPress, new UIEventListener.BoolDelegate(this.ButtonPress));
			UIEventListener uieventListener2 = UIEventListener.Get(objectExactMatch);
			uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.ButtonClick));
		}
		if (this.TextureOnClick != null)
		{
			NGUITools.SetActive(this.TextureOnClick, false);
		}
		else
		{
			global::EB.Debug.LogError("Unable to add UIEventListener to TextureOnClick " + base.name, new object[] { this });
		}
	}

	// Token: 0x06001884 RID: 6276 RVA: 0x000A7318 File Offset: 0x000A5518
	private void ButtonPress(GameObject go, bool isPressed)
	{
		if (this.TextureOnClick != null)
		{
			NGUITools.SetActive(this.TextureOnClick, isPressed);
		}
	}

	// Token: 0x06001885 RID: 6277 RVA: 0x000A7338 File Offset: 0x000A5538
	private void ButtonClick(GameObject go)
	{
		AudioEmitter component = base.GetComponent<AudioEmitter>();
		if (component != null)
		{
			component.Play();
		}
		ArrayList arrayList = new ArrayList();
		foreach (object obj in this._onButtonClick)
		{
			arrayList.Add(obj);
		}
		foreach (object obj2 in arrayList)
		{
			UIButtonTextureOnClick.buttonEventHandler buttonEventHandler = (UIButtonTextureOnClick.buttonEventHandler)obj2;
			buttonEventHandler(base.gameObject);
		}
	}

	// Token: 0x0400193D RID: 6461
	public GameObject TextureOnClick;

	// Token: 0x0400193E RID: 6462
	private ArrayList _onButtonClick = new ArrayList();

	// Token: 0x02000338 RID: 824
	// (Invoke) Token: 0x060018CC RID: 6348
	public delegate void buttonEventHandler(GameObject go);
}
