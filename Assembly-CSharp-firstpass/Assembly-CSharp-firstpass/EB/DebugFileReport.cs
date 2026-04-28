using System;
using System.IO;
using System.Linq;
using UnityEngine;

namespace EB
{
	// Token: 0x02000061 RID: 97
	public class DebugFileReport
	{
		// Token: 0x060003BE RID: 958 RVA: 0x00011934 File Offset: 0x0000FB34
		private DebugFileReport()
		{
			try
			{
				string text = string.Empty;
				if (Application.platform == RuntimePlatform.OSXEditor)
				{
					text = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/Library/Logs/Unity/";
				}
				else if (Application.platform == RuntimePlatform.WindowsEditor)
				{
					text = "%LOCALAPPDATA%\\Unity\\Editor\\";
				}
				else
				{
					Debug.LogWarning("Could not get Logs folder. Log file will be saved in project folder.", new object[0]);
					text = Application.dataPath + "/../Logs/";
				}
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				string text2 = text + "EB-Editor.log";
				this.stream = new StreamWriter(text2);
				this.stream.WriteLine("\n*************************  EB.LOG " + DateTime.Now + "  *************************\n");
			}
			catch (Exception ex)
			{
				Debug.LogError("DebugFileReport > Something wrong: " + ex.ToString(), new object[0]);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00011A50 File Offset: 0x0000FC50
		public static DebugFileReport Instance
		{
			get
			{
				return DebugFileReport.singleton;
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00011A58 File Offset: 0x0000FC58
		public static void PushToLogFile(string log, DebugFileReport.Type logType)
		{
			if (logType > DebugFileReport.Type.Log)
			{
				string[] array = Environment.StackTrace.Split(DebugFileReport.splits);
				string text = string.Format("[{0}] - [{1}]\n{2}\n[StackTrace]", logType.ToString(), DateTime.Now, log);
				DebugFileReport.Instance.stream.WriteLine(text);
				for (int i = 3; i < array.Count<string>(); i++)
				{
					DebugFileReport.Instance.stream.WriteLine(array[i]);
				}
				DebugFileReport.Instance.stream.WriteLine("\n");
			}
			else
			{
				DebugFileReport.Instance.stream.WriteLine(log);
			}
			DebugFileReport.Instance.stream.Flush();
		}

		// Token: 0x040001FC RID: 508
		private const string Filename = "EB-Editor.log";

		// Token: 0x040001FD RID: 509
		private const string FilenamePrev = "EB-Editor-prev.log";

		// Token: 0x040001FE RID: 510
		private static DebugFileReport singleton = new DebugFileReport();

		// Token: 0x040001FF RID: 511
		private StreamWriter stream;

		// Token: 0x04000200 RID: 512
		private static char[] splits = Environment.NewLine.ToCharArray();

		// Token: 0x02000062 RID: 98
		public enum Type
		{
			// Token: 0x04000202 RID: 514
			Log,
			// Token: 0x04000203 RID: 515
			Warning,
			// Token: 0x04000204 RID: 516
			Error
		}
	}
}
