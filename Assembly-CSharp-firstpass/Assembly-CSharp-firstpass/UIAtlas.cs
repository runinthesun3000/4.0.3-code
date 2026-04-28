using System;
using System.Collections.Generic;
using EB;
using UnityEngine;

// Token: 0x02000257 RID: 599
[AddComponentMenu("NGUI/UI/Atlas")]
public class UIAtlas : MonoBehaviour
{
	// Token: 0x1700027E RID: 638
	// (get) Token: 0x0600115C RID: 4444 RVA: 0x0004E040 File Offset: 0x0004C240
	// (set) Token: 0x0600115D RID: 4445 RVA: 0x0004E06C File Offset: 0x0004C26C
	public Material spriteMaterial
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.material : this.mReplacement.spriteMaterial;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.spriteMaterial = value;
			}
			else if (this.material == null)
			{
				this.mPMA = 0;
				this.material = value;
			}
			else
			{
				this.MarkAsDirty();
				this.mPMA = -1;
				this.material = value;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x1700027F RID: 639
	// (get) Token: 0x0600115E RID: 4446 RVA: 0x0004E0DC File Offset: 0x0004C2DC
	public bool premultipliedAlpha
	{
		get
		{
			if (this.mReplacement != null)
			{
				return this.mReplacement.premultipliedAlpha;
			}
			if (this.mPMA == -1)
			{
				Material spriteMaterial = this.spriteMaterial;
				this.mPMA = ((!(spriteMaterial != null) || !(spriteMaterial.shader != null) || !spriteMaterial.shader.name.Contains("Premultiplied")) ? 0 : 1);
			}
			return this.mPMA == 1;
		}
	}

	// Token: 0x17000280 RID: 640
	// (get) Token: 0x0600115F RID: 4447 RVA: 0x0004E168 File Offset: 0x0004C368
	// (set) Token: 0x06001160 RID: 4448 RVA: 0x0004E194 File Offset: 0x0004C394
	public List<UIAtlas.Sprite> spriteList
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.sprites : this.mReplacement.spriteList;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.spriteList = value;
			}
			else
			{
				this.sprites = value;
			}
		}
	}

	// Token: 0x17000281 RID: 641
	// (get) Token: 0x06001161 RID: 4449 RVA: 0x0004E1C0 File Offset: 0x0004C3C0
	public Texture texture
	{
		get
		{
			return (!(this.mReplacement != null)) ? ((!(this.material != null)) ? null : this.material.mainTexture) : this.mReplacement.texture;
		}
	}

	// Token: 0x17000282 RID: 642
	// (get) Token: 0x06001162 RID: 4450 RVA: 0x0004E210 File Offset: 0x0004C410
	// (set) Token: 0x06001163 RID: 4451 RVA: 0x0004E23C File Offset: 0x0004C43C
	public UIAtlas.Coordinates coordinates
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.mCoordinates : this.mReplacement.coordinates;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.coordinates = value;
			}
			else if (this.mCoordinates != value)
			{
				if (this.material == null || this.material.mainTexture == null)
				{
					global::EB.Debug.LogError("Can't switch coordinates until the atlas material has a valid texture", new object[0]);
					return;
				}
				this.mCoordinates = value;
				Texture mainTexture = this.material.mainTexture;
				int i = 0;
				int count = this.sprites.Count;
				while (i < count)
				{
					UIAtlas.Sprite sprite = this.sprites[i];
					if (this.mCoordinates == UIAtlas.Coordinates.TexCoords)
					{
						sprite.outer = NGUIMath.ConvertToTexCoords(sprite.outer, mainTexture.width, mainTexture.height);
						sprite.inner = NGUIMath.ConvertToTexCoords(sprite.inner, mainTexture.width, mainTexture.height);
					}
					else
					{
						sprite.outer = NGUIMath.ConvertToPixels(sprite.outer, mainTexture.width, mainTexture.height, true);
						sprite.inner = NGUIMath.ConvertToPixels(sprite.inner, mainTexture.width, mainTexture.height, true);
					}
					i++;
				}
			}
		}
	}

	// Token: 0x17000283 RID: 643
	// (get) Token: 0x06001164 RID: 4452 RVA: 0x0004E374 File Offset: 0x0004C574
	// (set) Token: 0x06001165 RID: 4453 RVA: 0x0004E3A0 File Offset: 0x0004C5A0
	public float pixelSize
	{
		get
		{
			return (!(this.mReplacement != null)) ? this.mPixelSize : this.mReplacement.pixelSize;
		}
		set
		{
			if (this.mReplacement != null)
			{
				this.mReplacement.pixelSize = value;
			}
			else
			{
				float num = Mathf.Clamp(value, 0.25f, 4f);
				if (this.mPixelSize != num)
				{
					this.mPixelSize = num;
					this.MarkAsDirty();
				}
			}
		}
	}

	// Token: 0x17000284 RID: 644
	// (get) Token: 0x06001166 RID: 4454 RVA: 0x0004E3FC File Offset: 0x0004C5FC
	// (set) Token: 0x06001167 RID: 4455 RVA: 0x0004E404 File Offset: 0x0004C604
	public UIAtlas replacement
	{
		get
		{
			return this.mReplacement;
		}
		set
		{
			UIAtlas uiatlas = value;
			if (uiatlas == this)
			{
				uiatlas = null;
			}
			if (this.mReplacement != uiatlas)
			{
				if (uiatlas != null && uiatlas.replacement == this)
				{
					uiatlas.replacement = null;
				}
				if (this.mReplacement != null)
				{
					this.MarkAsDirty();
				}
				this.mReplacement = uiatlas;
				this.MarkAsDirty();
			}
		}
	}

	// Token: 0x06001168 RID: 4456 RVA: 0x0004E47C File Offset: 0x0004C67C
	public UIAtlas.Sprite GetSprite(string name)
	{
		if (this.mReplacement != null)
		{
			return this.mReplacement.GetSprite(name);
		}
		if (!string.IsNullOrEmpty(name))
		{
			int i = 0;
			int count = this.sprites.Count;
			while (i < count)
			{
				UIAtlas.Sprite sprite = this.sprites[i];
				if (!string.IsNullOrEmpty(sprite.name) && name == sprite.name)
				{
					return sprite;
				}
				i++;
			}
		}
		else
		{
			global::EB.Debug.LogWarning("Expected a valid name, found nothing", new object[0]);
		}
		return null;
	}

	// Token: 0x06001169 RID: 4457 RVA: 0x0004E518 File Offset: 0x0004C718
	private static int CompareString(string a, string b)
	{
		return a.CompareTo(b);
	}

	// Token: 0x0600116A RID: 4458 RVA: 0x0004E524 File Offset: 0x0004C724
	public BetterList<string> GetListOfSprites()
	{
		if (this.mReplacement != null)
		{
			return this.mReplacement.GetListOfSprites();
		}
		BetterList<string> betterList = new BetterList<string>();
		int i = 0;
		int count = this.sprites.Count;
		while (i < count)
		{
			UIAtlas.Sprite sprite = this.sprites[i];
			if (sprite != null && !string.IsNullOrEmpty(sprite.name))
			{
				betterList.Add(sprite.name);
			}
			i++;
		}
		return betterList;
	}

	// Token: 0x0600116B RID: 4459 RVA: 0x0004E5A4 File Offset: 0x0004C7A4
	public BetterList<string> GetListOfSprites(string match)
	{
		if (this.mReplacement != null)
		{
			return this.mReplacement.GetListOfSprites(match);
		}
		if (string.IsNullOrEmpty(match))
		{
			return this.GetListOfSprites();
		}
		BetterList<string> betterList = new BetterList<string>();
		int i = 0;
		int count = this.sprites.Count;
		while (i < count)
		{
			UIAtlas.Sprite sprite = this.sprites[i];
			if (sprite != null && !string.IsNullOrEmpty(sprite.name) && string.Equals(match, sprite.name, StringComparison.OrdinalIgnoreCase))
			{
				betterList.Add(sprite.name);
				return betterList;
			}
			i++;
		}
		string[] array = match.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = array[j].ToLower();
		}
		int k = 0;
		int count2 = this.sprites.Count;
		while (k < count2)
		{
			UIAtlas.Sprite sprite2 = this.sprites[k];
			if (sprite2 != null && !string.IsNullOrEmpty(sprite2.name))
			{
				string text = sprite2.name.ToLower();
				int num = 0;
				for (int l = 0; l < array.Length; l++)
				{
					if (text.Contains(array[l]))
					{
						num++;
					}
				}
				if (num == array.Length)
				{
					betterList.Add(sprite2.name);
				}
			}
			k++;
		}
		return betterList;
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x0004E72C File Offset: 0x0004C92C
	private bool References(UIAtlas atlas)
	{
		return !(atlas == null) && (atlas == this || (this.mReplacement != null && this.mReplacement.References(atlas)));
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x0004E778 File Offset: 0x0004C978
	public static bool CheckIfRelated(UIAtlas a, UIAtlas b)
	{
		return !(a == null) && !(b == null) && (a == b || a.References(b) || b.References(a));
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x0004E7C4 File Offset: 0x0004C9C4
	public void MarkAsDirty()
	{
		if (this.mReplacement != null)
		{
			this.mReplacement.MarkAsDirty();
		}
		UISprite[] array = NGUITools.FindActive<UISprite>();
		int i = 0;
		int num = array.Length;
		while (i < num)
		{
			UISprite uisprite = array[i];
			if (UIAtlas.CheckIfRelated(this, uisprite.atlas))
			{
				UIAtlas atlas = uisprite.atlas;
				uisprite.atlas = null;
				uisprite.atlas = atlas;
			}
			i++;
		}
		UIFont[] array2 = Resources.FindObjectsOfTypeAll(typeof(UIFont)) as UIFont[];
		int j = 0;
		int num2 = array2.Length;
		while (j < num2)
		{
			UIFont uifont = array2[j];
			if (UIAtlas.CheckIfRelated(this, uifont.atlas))
			{
				UIAtlas atlas2 = uifont.atlas;
				uifont.atlas = null;
				uifont.atlas = atlas2;
			}
			j++;
		}
		UILabel[] array3 = NGUITools.FindActive<UILabel>();
		int k = 0;
		int num3 = array3.Length;
		while (k < num3)
		{
			UILabel uilabel = array3[k];
			if (uilabel.font != null && uilabel.font is UIFont && UIAtlas.CheckIfRelated(this, ((UIFont)uilabel.font).atlas))
			{
				UIFont uifont2 = (UIFont)uilabel.font;
				uilabel.font = null;
				uilabel.font = uifont2;
			}
			k++;
		}
	}

	// Token: 0x04000ADA RID: 2778
	[SerializeField]
	[HideInInspector]
	private Material material;

	// Token: 0x04000ADB RID: 2779
	[SerializeField]
	[HideInInspector]
	private List<UIAtlas.Sprite> sprites = new List<UIAtlas.Sprite>();

	// Token: 0x04000ADC RID: 2780
	[SerializeField]
	[HideInInspector]
	private UIAtlas.Coordinates mCoordinates;

	// Token: 0x04000ADD RID: 2781
	[SerializeField]
	[HideInInspector]
	private float mPixelSize = 1f;

	// Token: 0x04000ADE RID: 2782
	[SerializeField]
	[HideInInspector]
	private UIAtlas mReplacement;

	// Token: 0x04000ADF RID: 2783
	private int mPMA = -1;

	// Token: 0x02000258 RID: 600
	[global::System.Serializable]
	public class Sprite
	{
		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06001170 RID: 4464 RVA: 0x0004E980 File Offset: 0x0004CB80
		public bool hasPadding
		{
			get
			{
				return this.paddingLeft != 0f || this.paddingRight != 0f || this.paddingTop != 0f || this.paddingBottom != 0f;
			}
		}

		// Token: 0x04000AE0 RID: 2784
		public string name = "Unity Bug";

		// Token: 0x04000AE1 RID: 2785
		public Rect outer = new Rect(0f, 0f, 1f, 1f);

		// Token: 0x04000AE2 RID: 2786
		public Rect inner = new Rect(0f, 0f, 1f, 1f);

		// Token: 0x04000AE3 RID: 2787
		public bool rotated;

		// Token: 0x04000AE4 RID: 2788
		public float paddingLeft;

		// Token: 0x04000AE5 RID: 2789
		public float paddingRight;

		// Token: 0x04000AE6 RID: 2790
		public float paddingTop;

		// Token: 0x04000AE7 RID: 2791
		public float paddingBottom;
	}

	// Token: 0x02000259 RID: 601
	public enum Coordinates
	{
		// Token: 0x04000AE9 RID: 2793
		Pixels,
		// Token: 0x04000AEA RID: 2794
		TexCoords
	}
}
