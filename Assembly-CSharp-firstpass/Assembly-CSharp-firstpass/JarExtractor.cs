using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using EB;
using ICSharpCode.SharpZipLib.Zip;
using UnityEngine;

// Token: 0x02000025 RID: 37
public class JarExtractor
{
	// Token: 0x17000019 RID: 25
	// (get) Token: 0x06000171 RID: 369 RVA: 0x000094B8 File Offset: 0x000076B8
	public static bool IsValid
	{
		get
		{
			if (JarExtractor.DetectAndroidJNI == null)
			{
				JarExtractor.DetectAndroidJNI = new AndroidJavaClass("android.os.Build");
			}
			return JarExtractor.DetectAndroidJNI.GetRawClass() != IntPtr.Zero;
		}
	}

	// Token: 0x06000172 RID: 370 RVA: 0x000094E8 File Offset: 0x000076E8
	private static int GenerateJarLoadID(string jarPath, string filePath)
	{
		return Hash.StringHash(jarPath + ":" + filePath);
	}

	// Token: 0x06000173 RID: 371 RVA: 0x000094FC File Offset: 0x000076FC
	private static string GetOutFilename(string filename)
	{
		return Path.Combine(JarExtractor._outDataPath, Path.GetFileName(filename));
	}

	// Token: 0x06000174 RID: 372 RVA: 0x00009510 File Offset: 0x00007710
	private static bool NeedsCopy(string filePath, int expectedHash, out FileInfo hashfileInfo)
	{
		string text = Path.Combine(JarExtractor._outDataPath, Path.GetFileName(filePath + ".hash"));
		hashfileInfo = new FileInfo(text);
		if (hashfileInfo.Exists)
		{
			int num = JarExtractor.ReadHashData(hashfileInfo);
			return num != expectedHash;
		}
		global::EB.Debug.Log("no hash information found", new object[0]);
		return true;
	}

	// Token: 0x06000175 RID: 373 RVA: 0x00009570 File Offset: 0x00007770
	public static IEnumerator SyncLoadFromJar(string jarPath, string filePath, long fileSize, string outputPath, int expectedHash, global::EB.Action<bool> callback)
	{
		bool success = false;
		if (JarExtractor.IsValid)
		{
			global::EB.Debug.Log(string.Format("SyncLoadFromJar JarSize:{0} filePath:{1}, outputPath:{2}", fileSize, filePath, outputPath), new object[0]);
			FileInfo hashfileInfo = null;
			if (JarExtractor.NeedsCopy(filePath, expectedHash, out hashfileInfo))
			{
				AndroidJavaObject jarExtractionJNI = new AndroidJavaObject("com.explodingbarrel.android.JarExtraction", new object[] { jarPath, filePath, outputPath });
				if (jarExtractionJNI != null)
				{
					success = jarExtractionJNI.Call<bool>("StartExtractFromJar", new object[0]);
					if (success)
					{
						bool complete = false;
						do
						{
							yield return 1;
							complete = jarExtractionJNI.Call<bool>("StepExtractFromJar", new object[] { 51200 });
						}
						while (!complete);
						jarExtractionJNI.Call("CompleteExtractFromJar", new object[0]);
						global::EB.Debug.Log("writing hash information for " + filePath + " => ", new object[0]);
						JarExtractor.WriteHashData(hashfileInfo, expectedHash);
					}
				}
			}
			else
			{
				success = true;
			}
		}
		callback(success);
		yield break;
	}

	// Token: 0x06000176 RID: 374 RVA: 0x000095DC File Offset: 0x000077DC
	public static void ExtractAssetBundles(string jarfile, Dictionary<string, int> hashes, global::EB.Action<bool> callback)
	{
		global::System.Threading.ThreadPool.QueueUserWorkItem(delegate(object state)
		{
			try
			{
				byte[] array = new byte[1232896];
				global::EB.Debug.Log("Loading jar file: " + jarfile, new object[0]);
				using (ZipFile zipFile = new ZipFile(jarfile))
				{
					foreach (object obj in zipFile)
					{
						ZipEntry zipEntry = (ZipEntry)obj;
						if (zipEntry.IsFile && zipEntry.Name.EndsWith(".assetbundle"))
						{
							global::EB.Debug.Log(string.Concat(new object[] { "Got entry ", zipEntry.Name, " ", zipEntry.Size }), new object[0]);
							string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(zipEntry.Name);
							string outFilename = JarExtractor.GetOutFilename(Path.GetFileName(zipEntry.Name));
							string directoryName = Path.GetDirectoryName(outFilename);
							if (!Directory.Exists(directoryName))
							{
								Directory.CreateDirectory(directoryName);
							}
							if (!hashes.ContainsKey(fileNameWithoutExtension))
							{
								global::EB.Debug.Log("Skipping " + zipEntry.Name, new object[0]);
							}
							else
							{
								int num = hashes[fileNameWithoutExtension];
								FileInfo fileInfo = null;
								if (JarExtractor.NeedsCopy(outFilename, num, out fileInfo))
								{
									global::EB.Debug.Log("Writing file " + outFilename, new object[0]);
									using (Stream inputStream = zipFile.GetInputStream(zipEntry))
									{
										using (FileStream fileStream = File.Create(outFilename))
										{
											int num2 = 0;
											int num3;
											while ((num3 = inputStream.Read(array, 0, array.Length)) > 0)
											{
												fileStream.Write(array, 0, num3);
												num2 += num3;
											}
											global::EB.Debug.Log(string.Concat(new object[] { "Wrote: ", num2, " ", zipEntry.Size }), new object[0]);
										}
									}
									JarExtractor.WriteHashData(fileInfo, num);
								}
							}
						}
					}
				}
				callback(true);
			}
			catch (Exception ex)
			{
				global::EB.Debug.LogError("Failed to extract bundles!" + ex, new object[0]);
				callback(false);
			}
		});
	}

	// Token: 0x06000177 RID: 375 RVA: 0x00009618 File Offset: 0x00007818
	private static ZipFile GetZipFile(string jarFile)
	{
		ZipFile zipFile = null;
		if (!JarExtractor._zipFiles.TryGetValue(jarFile, out zipFile))
		{
			try
			{
				zipFile = new ZipFile(jarFile);
				JarExtractor._zipFiles[jarFile] = zipFile;
			}
			catch (Exception ex)
			{
				global::EB.Debug.LogError("Failed to create zip file " + ex.ToString(), new object[0]);
			}
		}
		return null;
	}

	// Token: 0x06000178 RID: 376 RVA: 0x00009690 File Offset: 0x00007890
	private static void WriteHashData(FileInfo fi, int hash)
	{
		try
		{
			fi.Delete();
			StreamWriter streamWriter = new StreamWriter(fi.Create());
			streamWriter.Write(hash);
			streamWriter.Close();
		}
		catch (Exception ex)
		{
			global::EB.Debug.LogError("WriteHashData caught an exception, skipping write: " + ex.Message, new object[0]);
		}
	}

	// Token: 0x06000179 RID: 377 RVA: 0x00009700 File Offset: 0x00007900
	private static int ReadHashData(FileInfo fi)
	{
		int num = 0;
		try
		{
			StreamReader streamReader = new StreamReader(fi.OpenRead());
			string text = streamReader.ReadToEnd();
			int.TryParse(text, out num);
		}
		catch (Exception ex)
		{
			global::EB.Debug.LogError("ReadHashData caught an exception, skipping read: " + ex.Message, new object[0]);
		}
		return num;
	}

	// Token: 0x040000FA RID: 250
	private static AndroidJavaClass DetectAndroidJNI;

	// Token: 0x040000FB RID: 251
	private static string _outDataPath = Application.persistentDataPath;

	// Token: 0x040000FC RID: 252
	private static Dictionary<string, ZipFile> _zipFiles = new Dictionary<string, ZipFile>();
}
