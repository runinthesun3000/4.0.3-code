using System;
using System.Collections;
using System.IO;
using UnityEngine;

namespace EB.Sparx
{
	// Token: 0x02000171 RID: 369
	public class ObbManager
	{
		// Token: 0x06000AC5 RID: 2757 RVA: 0x00031260 File Offset: 0x0002F460
		public ObbManager(decimal expectedObbSize = 0)
		{
			this.ExpectedObbSize = expectedObbSize;
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x00031270 File Offset: 0x0002F470
		// (set) Token: 0x06000AC7 RID: 2759 RVA: 0x00031278 File Offset: 0x0002F478
		public string Error { get; private set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x00031284 File Offset: 0x0002F484
		// (set) Token: 0x06000AC9 RID: 2761 RVA: 0x0003128C File Offset: 0x0002F48C
		public Action<string> ProgessCallback { get; set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000ACA RID: 2762 RVA: 0x00031298 File Offset: 0x0002F498
		// (set) Token: 0x06000ACB RID: 2763 RVA: 0x000312A0 File Offset: 0x0002F4A0
		public Action<string, decimal> SpaceCallback { get; set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000ACC RID: 2764 RVA: 0x000312AC File Offset: 0x0002F4AC
		// (set) Token: 0x06000ACD RID: 2765 RVA: 0x000312B4 File Offset: 0x0002F4B4
		public bool IsMounted { get; private set; }

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000ACE RID: 2766 RVA: 0x000312C0 File Offset: 0x0002F4C0
		private string BasePath
		{
			get
			{
				return Path.Combine(Application.persistentDataPath, "Content");
			}
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x000312D4 File Offset: 0x0002F4D4
		public Coroutine Check()
		{
			return Coroutines.Run(this.DoCheck());
		}

		// Token: 0x06000AD0 RID: 2768 RVA: 0x000312E4 File Offset: 0x0002F4E4
		private IEnumerator DoCheck()
		{
			this.Error = string.Empty;
			this.IsMounted = false;
			this.Notify(Localizer.GetString("ID_SPARX_CONTENT_CHECKING"));
			yield return 1;
			if (!GooglePlayDownloader.RunningOnAndroid())
			{
				yield break;
			}
			string expPath = GooglePlayDownloader.GetExpansionFilePath();
			if (string.IsNullOrEmpty(expPath))
			{
				this.Error = "ID_SPARX_OBB_ERROR";
				yield break;
			}
			Debug.Log("Ext Folder: " + expPath, new object[0]);
			string mainPath = GooglePlayDownloader.GetMainOBBPath(expPath);
			if (string.IsNullOrEmpty(mainPath))
			{
				decimal size = FileSystem.GetAvailableSpaceInBytes(expPath);
				if (!(size > this.ExpectedObbSize))
				{
					Debug.LogError(string.Concat(new object[] { "ObbManager > Not Enough disk space: ", expPath, ", size: ", size, "/", this.ExpectedObbSize }), new object[0]);
					this.Error = "ID_SPARX_CONTENT_FAILED_EXTRACT";
					yield break;
				}
				Debug.Log(string.Concat(new object[] { "ObbManager > disk space availbity: ", expPath, ", size: ", size, "/", this.ExpectedObbSize }), new object[0]);
				Debug.Log("Fetching main OBB ");
				GooglePlayDownloader.FetchOBB();
				yield return new WaitForSeconds(3f);
			}
			mainPath = GooglePlayDownloader.GetMainOBBPath(expPath);
			Debug.Log("Main OBB Path: " + mainPath, new object[0]);
			if (string.IsNullOrEmpty(mainPath))
			{
				Debug.Log("Failed to download OBB");
				this.Error = "ID_SPARX_CONTENT_FAILED";
				yield break;
			}
			try
			{
				if (Directory.Exists(this.BasePath))
				{
					Directory.Delete(this.BasePath, true);
				}
			}
			catch
			{
			}
			this.IsMounted = true;
			Debug.Log("Main Path: " + mainPath);
			Loader.OverridePath("jar:file://" + mainPath + "!/");
			yield break;
		}

		// Token: 0x06000AD1 RID: 2769 RVA: 0x00031300 File Offset: 0x0002F500
		private void Notify(string txt)
		{
			if (this.ProgessCallback != null)
			{
				this.ProgessCallback(txt);
			}
		}

		// Token: 0x06000AD2 RID: 2770 RVA: 0x0003131C File Offset: 0x0002F51C
		private void NotifySpace(string path, decimal size)
		{
			if (this.SpaceCallback != null)
			{
				this.SpaceCallback(path, size);
			}
		}

		// Token: 0x04000652 RID: 1618
		private decimal ExpectedObbSize;
	}
}
