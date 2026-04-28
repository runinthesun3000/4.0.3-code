using System;
using UnityEngine;

// Token: 0x020001C5 RID: 453
public class FBSettings : ScriptableObject
{
	// Token: 0x170001FE RID: 510
	// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x000393A8 File Offset: 0x000375A8
	private static FBSettings Instance
	{
		get
		{
			if (FBSettings.instance == null)
			{
				FBSettings.instance = Resources.Load("FacebookSettings") as FBSettings;
				if (FBSettings.instance == null)
				{
					FBSettings.instance = ScriptableObject.CreateInstance<FBSettings>();
					FBSettings.instance.SetAppId(0, "352930141483598");
				}
			}
			return FBSettings.instance;
		}
	}

	// Token: 0x06000DC1 RID: 3521 RVA: 0x00039408 File Offset: 0x00037608
	public void SetAppIndex(int index)
	{
		if (this.selectedAppIndex != index)
		{
			this.selectedAppIndex = index;
			FBSettings.DirtyEditor();
		}
	}

	// Token: 0x170001FF RID: 511
	// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x00039424 File Offset: 0x00037624
	public int SelectedAppIndex
	{
		get
		{
			return this.selectedAppIndex;
		}
	}

	// Token: 0x06000DC3 RID: 3523 RVA: 0x0003942C File Offset: 0x0003762C
	public void SetAppId(int index, string value)
	{
		if (this.appIds[index] != value)
		{
			this.appIds[index] = value;
			FBSettings.DirtyEditor();
		}
	}

	// Token: 0x17000200 RID: 512
	// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x00039450 File Offset: 0x00037650
	// (set) Token: 0x06000DC5 RID: 3525 RVA: 0x00039458 File Offset: 0x00037658
	public string[] AppIds
	{
		get
		{
			return this.appIds;
		}
		set
		{
			if (this.appIds != value)
			{
				this.appIds = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x06000DC6 RID: 3526 RVA: 0x00039474 File Offset: 0x00037674
	public void SetAppLabel(int index, string value)
	{
		if (this.appLabels[index] != value)
		{
			this.AppLabels[index] = value;
			FBSettings.DirtyEditor();
		}
	}

	// Token: 0x17000201 RID: 513
	// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x00039498 File Offset: 0x00037698
	// (set) Token: 0x06000DC8 RID: 3528 RVA: 0x000394A0 File Offset: 0x000376A0
	public string[] AppLabels
	{
		get
		{
			return this.appLabels;
		}
		set
		{
			if (this.appLabels != value)
			{
				this.appLabels = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000202 RID: 514
	// (get) Token: 0x06000DC9 RID: 3529 RVA: 0x000394BC File Offset: 0x000376BC
	public static string AppId
	{
		get
		{
			return "352930141483598";
		}
	}

	// Token: 0x17000203 RID: 515
	// (get) Token: 0x06000DCA RID: 3530 RVA: 0x000394C4 File Offset: 0x000376C4
	public static bool IsValidAppId
	{
		get
		{
			return FBSettings.AppId != null && FBSettings.AppId.Length > 0 && !FBSettings.AppId.Equals("0");
		}
	}

	// Token: 0x17000204 RID: 516
	// (get) Token: 0x06000DCB RID: 3531 RVA: 0x00039500 File Offset: 0x00037700
	// (set) Token: 0x06000DCC RID: 3532 RVA: 0x0003950C File Offset: 0x0003770C
	public static bool Cookie
	{
		get
		{
			return FBSettings.Instance.cookie;
		}
		set
		{
			if (FBSettings.Instance.cookie != value)
			{
				FBSettings.Instance.cookie = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000205 RID: 517
	// (get) Token: 0x06000DCD RID: 3533 RVA: 0x0003953C File Offset: 0x0003773C
	// (set) Token: 0x06000DCE RID: 3534 RVA: 0x00039548 File Offset: 0x00037748
	public static bool Logging
	{
		get
		{
			return FBSettings.Instance.logging;
		}
		set
		{
			if (FBSettings.Instance.logging != value)
			{
				FBSettings.Instance.logging = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000206 RID: 518
	// (get) Token: 0x06000DCF RID: 3535 RVA: 0x00039578 File Offset: 0x00037778
	// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x00039584 File Offset: 0x00037784
	public static bool Status
	{
		get
		{
			return FBSettings.Instance.status;
		}
		set
		{
			if (FBSettings.Instance.status != value)
			{
				FBSettings.Instance.status = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000207 RID: 519
	// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x000395B4 File Offset: 0x000377B4
	// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x000395C0 File Offset: 0x000377C0
	public static bool Xfbml
	{
		get
		{
			return FBSettings.Instance.xfbml;
		}
		set
		{
			if (FBSettings.Instance.xfbml != value)
			{
				FBSettings.Instance.xfbml = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000208 RID: 520
	// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x000395F0 File Offset: 0x000377F0
	// (set) Token: 0x06000DD4 RID: 3540 RVA: 0x000395FC File Offset: 0x000377FC
	public static string IosURLSuffix
	{
		get
		{
			return FBSettings.Instance.iosURLSuffix;
		}
		set
		{
			if (FBSettings.Instance.iosURLSuffix != value)
			{
				FBSettings.Instance.iosURLSuffix = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x17000209 RID: 521
	// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x00039624 File Offset: 0x00037824
	public static string ChannelUrl
	{
		get
		{
			return "/channel.html";
		}
	}

	// Token: 0x1700020A RID: 522
	// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x0003962C File Offset: 0x0003782C
	// (set) Token: 0x06000DD7 RID: 3543 RVA: 0x00039638 File Offset: 0x00037838
	public static bool FrictionlessRequests
	{
		get
		{
			return FBSettings.Instance.frictionlessRequests;
		}
		set
		{
			if (FBSettings.Instance.frictionlessRequests != value)
			{
				FBSettings.Instance.frictionlessRequests = value;
				FBSettings.DirtyEditor();
			}
		}
	}

	// Token: 0x06000DD8 RID: 3544 RVA: 0x00039668 File Offset: 0x00037868
	private static void DirtyEditor()
	{
	}

	// Token: 0x0400078D RID: 1933
	private const string facebookSettingsAssetName = "FacebookSettings";

	// Token: 0x0400078E RID: 1934
	private const string facebookSettingsPath = "Facebook/Resources";

	// Token: 0x0400078F RID: 1935
	private const string facebookSettingsAssetExtension = ".asset";

	// Token: 0x04000790 RID: 1936
	private static FBSettings instance;

	// Token: 0x04000791 RID: 1937
	[SerializeField]
	private int selectedAppIndex;

	// Token: 0x04000792 RID: 1938
	[SerializeField]
	private string[] appIds = new string[] { "0" };

	// Token: 0x04000793 RID: 1939
	[SerializeField]
	private string[] appLabels = new string[] { "App Name" };

	// Token: 0x04000794 RID: 1940
	[SerializeField]
	private bool cookie = true;

	// Token: 0x04000795 RID: 1941
	[SerializeField]
	private bool logging = true;

	// Token: 0x04000796 RID: 1942
	[SerializeField]
	private bool status = true;

	// Token: 0x04000797 RID: 1943
	[SerializeField]
	private bool xfbml;

	// Token: 0x04000798 RID: 1944
	[SerializeField]
	private bool frictionlessRequests = true;

	// Token: 0x04000799 RID: 1945
	[SerializeField]
	private string iosURLSuffix = string.Empty;
}
