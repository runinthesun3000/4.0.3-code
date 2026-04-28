using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;

namespace EB.Perforce
{
	// Token: 0x020000DB RID: 219
	public class Perforce
	{
		// Token: 0x060006ED RID: 1773 RVA: 0x00022B54 File Offset: 0x00020D54
		public static Perforce.P4Result P4Command(string workingDirectory, string command, bool redirectOutput = true)
		{
			string text = "p4";
			if (File.Exists("/opt/perforce/p4") && (File.GetAttributes("/opt/perforce/p4") & FileAttributes.Normal) == FileAttributes.Normal)
			{
				text = "/opt/perforce/p4";
			}
			return Perforce.ShellCommand(workingDirectory, command, text, redirectOutput);
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00022BA0 File Offset: 0x00020DA0
		private static Perforce.P4Result ShellCommand(string workingDirectory, string command, string fileName, bool redirectOutput)
		{
			Perforce.P4Result p4Result = new Perforce.P4Result();
			string currentDirectory = Directory.GetCurrentDirectory();
			try
			{
				Directory.SetCurrentDirectory(workingDirectory);
				ProcessStartInfo processStartInfo = new ProcessStartInfo();
				processStartInfo.FileName = fileName;
				processStartInfo.Arguments = command;
				processStartInfo.RedirectStandardOutput = redirectOutput;
				processStartInfo.RedirectStandardError = redirectOutput;
				processStartInfo.UseShellExecute = false;
				processStartInfo.CreateNoWindow = true;
				if (!processStartInfo.EnvironmentVariables.ContainsKey("P4CONFIG"))
				{
					processStartInfo.EnvironmentVariables.Add("P4CONFIG", "P4CONFIG");
				}
				processStartInfo.WorkingDirectory = workingDirectory;
				Process process = Process.Start(processStartInfo);
				bool flag = redirectOutput;
				while (flag)
				{
					string text = process.StandardOutput.ReadLine();
					string text2 = process.StandardError.ReadLine();
					if (text != null && text != string.Empty)
					{
						Perforce.P4Result p4Result2 = p4Result;
						p4Result2.stdout = p4Result2.stdout + text + "\r";
					}
					if (text2 != null && text2 != string.Empty)
					{
						Perforce.P4Result p4Result3 = p4Result;
						p4Result3.stderr = p4Result3.stderr + text2 + "\r";
					}
					flag = text != null || text2 != null;
				}
				process.WaitForExit();
				p4Result.resultCode = process.ExitCode;
			}
			finally
			{
				Directory.SetCurrentDirectory(currentDirectory);
			}
			Debug.Log(fileName + " " + command, new object[0]);
			Debug.Log(p4Result.stdout + " " + p4Result.stderr, new object[0]);
			return p4Result;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00022D38 File Offset: 0x00020F38
		public static string P4GetDirectory(string workingDirectory, string p4Path)
		{
			string text = null;
			string text2 = "where " + p4Path;
			Perforce.P4Result p4Result = Perforce.P4Command(workingDirectory, text2, true);
			if (p4Result.resultCode == 0 && p4Result.stderr == string.Empty)
			{
				StringReader stringReader = new StringReader(p4Result.stdout);
				string text3 = stringReader.ReadLine();
				string[] array = text3.Split(new char[] { ' ' });
				if (array.Length == 3)
				{
					text = array[2];
					text = text.Trim(new char[] { ' ', '.' });
				}
			}
			return text;
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x00022DD0 File Offset: 0x00020FD0
		public static Perforce.P4Result P4Checkout(string workingDirectory, string filename, int changelist = -1)
		{
			if (changelist == -1)
			{
				return Perforce.P4Command(workingDirectory, "edit " + filename, true);
			}
			Perforce.P4Command(workingDirectory, string.Concat(new object[] { "edit -c ", changelist, " ", filename }), true);
			return Perforce.P4Command(workingDirectory, string.Concat(new object[] { "reopen -c ", changelist, " ", filename }), true);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00022E58 File Offset: 0x00021058
		public static void P4CheckoutDirectory(string dirPath, int changelist = -1)
		{
			string text = dirPath;
			if (!Directory.Exists(text))
			{
				return;
			}
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			if (changelist == -1)
			{
				Perforce.P4Command(text, "edit " + text + "...", true);
			}
			else
			{
				Perforce.P4Command(text, string.Concat(new object[] { "edit -c ", changelist, " ", text, "..." }), false);
				Perforce.P4Command(text, string.Concat(new object[] { "reopen -c ", changelist, " ", text, "..." }), false);
			}
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x00022F24 File Offset: 0x00021124
		public static Perforce.P4Result P4Checkout(string filePath, int changelist = -1)
		{
			if (Directory.Exists(filePath))
			{
				Perforce.P4CheckoutDirectory(filePath, changelist);
				return null;
			}
			char c = Path.DirectorySeparatorChar;
			if (!filePath.Contains(c.ToString()))
			{
				c = Path.AltDirectorySeparatorChar;
			}
			int num = filePath.LastIndexOf(c) + 1;
			string text = filePath.Substring(0, num);
			string text2 = filePath.Substring(num, filePath.Length - num);
			if (changelist == -1)
			{
				return Perforce.P4Command(text, "edit " + text2, true);
			}
			Perforce.P4Command(text, string.Concat(new object[] { "edit -c ", changelist, " ", text2 }), true);
			return Perforce.P4Command(text, string.Concat(new object[] { "reopen -c ", changelist, " ", text2 }), true);
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00023000 File Offset: 0x00021200
		public static void P4AddDirectory(string dirPath, int changelist = -1)
		{
			string text = dirPath;
			if (!Directory.Exists(text))
			{
				return;
			}
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			string text2;
			string text3;
			if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer)
			{
				text2 = "/bin/bash";
				if (changelist == -1)
				{
					text3 = "-c \"find . -type f -print | p4 -x - add\"";
				}
				else
				{
					text3 = "-c \"find . -type f -print | p4 -x - add -c " + changelist + "\"";
				}
			}
			else
			{
				text2 = "cmd.exe";
				if (changelist == -1)
				{
					text3 = "/C dir * /B /S | p4 -x - add";
				}
				else
				{
					text3 = "/C dir * /B /S | p4 -x - add -c " + changelist;
				}
			}
			Perforce.ShellCommand(text, text3, text2, false);
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x000230B4 File Offset: 0x000212B4
		public static Perforce.P4Result P4Add(string filePath, int changelist = -1)
		{
			char c = Path.DirectorySeparatorChar;
			if (!filePath.Contains(c.ToString()))
			{
				c = Path.AltDirectorySeparatorChar;
			}
			int num = filePath.LastIndexOf(c) + 1;
			string text = filePath.Substring(0, num);
			string text2 = filePath.Substring(num, filePath.Length - num);
			if (changelist == -1)
			{
				return Perforce.P4Command(text, "add -f " + text2, true);
			}
			return Perforce.P4Command(text, string.Concat(new object[] { "add -c ", changelist, " -f ", text2 }), true);
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0002314C File Offset: 0x0002134C
		public static Perforce.P4Result P4RevertUnchanged(int changelist = -1)
		{
			if (changelist == -1)
			{
				return Perforce.P4Command(Application.dataPath, "revert -a", false);
			}
			return Perforce.P4Command(Application.dataPath, "revert -a -c " + changelist, false);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0002318C File Offset: 0x0002138C
		public static List<string> GetAllFiles(string directoryPath)
		{
			List<string> list = new List<string>();
			if (Directory.Exists(directoryPath))
			{
				Perforce.GetAllNestedFiles(directoryPath, list);
			}
			else
			{
				list.Add(directoryPath);
			}
			return list;
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x000231C0 File Offset: 0x000213C0
		private static void GetAllNestedFiles(string directoryPath, List<string> fileNameList)
		{
			foreach (string text in Directory.GetDirectories(directoryPath))
			{
				Perforce.GetAllNestedFiles(text, fileNameList);
			}
			foreach (string text2 in Directory.GetFiles(directoryPath))
			{
				if (!Directory.Exists(text2))
				{
					fileNameList.Add(text2);
				}
			}
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0002322C File Offset: 0x0002142C
		public static int CreateChangelist(string description)
		{
			string currentDirectory = Directory.GetCurrentDirectory();
			string text;
			string text2;
			if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer)
			{
				text = "/bin/bash";
				text2 = "-c \"(p4 change -o | grep '^\\(Change\\|Client\\|User\\|Description\\)'; echo ' " + description + "') | p4 change -i\"";
			}
			else
			{
				text = "cmd.exe";
				text2 = "/C p4 change -o | findstr /R /B \"Change Client User Description\" > p4.txt & echo     " + description + " >> p4.txt & type p4.txt | p4 change -i";
			}
			Perforce.P4Result p4Result = Perforce.ShellCommand(currentDirectory, text2, text, true);
			return Convert.ToInt32(p4Result.stdout.Split(new char[] { ' ' })[1]);
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x000232B0 File Offset: 0x000214B0
		public static string GetCurrentClient()
		{
			string currentDirectory = Directory.GetCurrentDirectory();
			string text;
			string text2;
			if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer)
			{
				text = "/bin/bash";
				text2 = "-c \"p4 client -o | grep '^Client:'\"";
			}
			else
			{
				text = "cmd.exe";
				text2 = "/C p4 change -o | findstr /R /B \"Client\"";
			}
			Perforce.P4Result p4Result = Perforce.ShellCommand(currentDirectory, text2, text, true);
			return p4Result.stdout.Split(new char[] { '\t' })[1].Trim();
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0002331C File Offset: 0x0002151C
		public static int GetChangelist(string description)
		{
			string currentDirectory = Directory.GetCurrentDirectory();
			string currentClient = Perforce.GetCurrentClient();
			string text;
			string text2;
			if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer)
			{
				text = "/bin/bash";
				text2 = string.Concat(new string[] { "-c \"p4 changes -c ", currentClient, " -s pending | grep '", description, "'\"" });
			}
			else
			{
				text = "cmd.exe";
				text2 = string.Concat(new string[] { "/C p4 changes -c ", currentClient, " -s pending | findstr /R \"", description, "\"" });
			}
			Perforce.P4Result p4Result = Perforce.ShellCommand(currentDirectory, text2, text, true);
			string stdout = p4Result.stdout;
			if (stdout.Length == 0)
			{
				return -1;
			}
			return Convert.ToInt32(p4Result.stdout.Split(new char[] { ' ' })[1]);
		}

		// Token: 0x04000431 RID: 1073
		private const string globalP4cmd = "/opt/perforce/p4";

		// Token: 0x020000DC RID: 220
		public class P4Result
		{
			// Token: 0x04000432 RID: 1074
			public int resultCode = -1;

			// Token: 0x04000433 RID: 1075
			public string stdout = string.Empty;

			// Token: 0x04000434 RID: 1076
			public string stderr = string.Empty;
		}
	}
}
