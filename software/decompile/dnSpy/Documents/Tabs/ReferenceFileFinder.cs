using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Xml.Linq;
using dnSpy.Contracts.Documents;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x02000580 RID: 1408
	internal sealed class ReferenceFileFinder
	{
		// Token: 0x06002C8A RID: 11402 RVA: 0x000B54E2 File Offset: 0x000B36E2
		public ReferenceFileFinder(CancellationToken cancellationToken)
		{
			this.cancellationToken = cancellationToken;
			this.allFiles = new List<ReferenceFileFinder.RefFileList>();
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06002C8B RID: 11403 RVA: 0x000B54FC File Offset: 0x000B36FC
		public IEnumerable<DefaultDocumentList> AllFiles
		{
			get
			{
				return from a in this.allFiles
				where a.Files.Count > 0 && a.Name != null
				select new DefaultDocumentList(a.Name, from b in a.Files
				select b.ToDsDocumentInfo()) into a
				where a.Documents.Length != 0
				select a;
			}
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x000B557C File Offset: 0x000B377C
		public void Find()
		{
			this.cancellationToken.ThrowIfCancellationRequested();
			string windir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
			if (Directory.Exists(windir))
			{
				string path = Path.Combine(windir, "Microsoft.NET\\Framework\\v2.0.50727\\RedistList");
				if (!Directory.Exists(path))
				{
					path = Path.Combine(windir, "Microsoft.NET\\Framework64\\v2.0.50727\\RedistList");
				}
				if (Directory.Exists(path))
				{
					this.AddRedistList(path);
				}
			}
			string pfd = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
			if (string.IsNullOrEmpty(pfd))
			{
				pfd = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
			}
			this.Find(pfd);
		}

		// Token: 0x06002C8D RID: 11405 RVA: 0x000B55F2 File Offset: 0x000B37F2
		private static bool IsDNF20Path(string s)
		{
			return s.EndsWith("\\Microsoft.NET\\Framework\\v2.0.50727\\RedistList\\FrameworkList.xml", StringComparison.OrdinalIgnoreCase) || s.EndsWith("\\Microsoft.NET\\Framework64\\v2.0.50727\\RedistList\\FrameworkList.xml", StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x06002C8E RID: 11406 RVA: 0x000B5610 File Offset: 0x000B3810
		private void Find(string path)
		{
			if (!Directory.Exists(path))
			{
				return;
			}
			path = Path.Combine(path, "Reference Assemblies\\Microsoft\\Framework");
			if (!Directory.Exists(path))
			{
				return;
			}
			string[] dirs = ReferenceFileFinder.GetDirs(path);
			for (int i = 0; i < dirs.Length; i++)
			{
				string d1 = dirs[i];
				this.cancellationToken.ThrowIfCancellationRequested();
				string redistDir = ReferenceFileFinder.GetDirs(d1).FirstOrDefault((string a) => StringComparer.OrdinalIgnoreCase.Equals(a, Path.Combine(d1, "RedistList")));
				if (redistDir != null)
				{
					this.AddRedistList(redistDir);
				}
				string[] dirs2 = ReferenceFileFinder.GetDirs(d1);
				for (int j = 0; j < dirs2.Length; j++)
				{
					string d2 = dirs2[j];
					this.cancellationToken.ThrowIfCancellationRequested();
					string[] dirs3 = ReferenceFileFinder.GetDirs(d2);
					redistDir = dirs3.FirstOrDefault((string a) => StringComparer.OrdinalIgnoreCase.Equals(a, Path.Combine(d2, "RedistList")));
					if (redistDir != null)
					{
						this.AddRedistList(redistDir);
					}
					string profileDir = dirs3.FirstOrDefault((string a) => StringComparer.OrdinalIgnoreCase.Equals(a, Path.Combine(d2, "Profile")));
					if (profileDir != null)
					{
						string[] dirs4 = ReferenceFileFinder.GetDirs(profileDir);
						for (int k = 0; k < dirs4.Length; k++)
						{
							string d3 = dirs4[k];
							this.cancellationToken.ThrowIfCancellationRequested();
							redistDir = ReferenceFileFinder.GetDirs(d3).FirstOrDefault((string a) => StringComparer.OrdinalIgnoreCase.Equals(a, Path.Combine(d3, "RedistList")));
							if (redistDir != null)
							{
								this.AddRedistList(redistDir);
							}
						}
					}
				}
			}
			ReferenceFileFinder.RefFileList net20 = this.allFiles.FirstOrDefault((ReferenceFileFinder.RefFileList a) => ReferenceFileFinder.IsDNF20Path(a.Filename));
			ReferenceFileFinder.RefFileList net21 = this.allFiles.FirstOrDefault((ReferenceFileFinder.RefFileList a) => a.Filename.EndsWith("\\Reference Assemblies\\Microsoft\\Framework\\v3.0\\RedistList\\FrameworkList.xml", StringComparison.OrdinalIgnoreCase));
			ReferenceFileFinder.RefFileList net22 = this.allFiles.FirstOrDefault((ReferenceFileFinder.RefFileList a) => a.Filename.EndsWith("\\Reference Assemblies\\Microsoft\\Framework\\v3.5\\RedistList\\FrameworkList.xml", StringComparison.OrdinalIgnoreCase));
			ReferenceFileFinder.RefFileList net35C = this.allFiles.FirstOrDefault((ReferenceFileFinder.RefFileList a) => a.Filename.EndsWith("\\Reference Assemblies\\Microsoft\\Framework\\.NETFramework\\v3.5\\Profile\\Client\\RedistList\\FrameworkList.xml", StringComparison.OrdinalIgnoreCase));
			ReferenceFileFinder.RefFileList wpa81 = this.allFiles.FirstOrDefault((ReferenceFileFinder.RefFileList a) => a.Filename.EndsWith("\\Reference Assemblies\\Microsoft\\Framework\\WindowsPhoneApp\\v8.1\\RedistList\\FrameworkList.xml", StringComparison.OrdinalIgnoreCase));
			if (wpa81 != null)
			{
				wpa81.Name = "Windows Phone App 8.1";
			}
			if (net21 != null && net20 != null)
			{
				net21.AddFilesFrom(net20);
			}
			if (net22 != null && net21 != null)
			{
				net22.AddFilesFrom(net21);
			}
			if (net35C != null && net21 != null)
			{
				net35C.AddFilesFrom(net21);
			}
			if (net20 != null)
			{
				net20.Name = ".NET Framework 2.0";
			}
			if (net21 != null)
			{
				net21.Name = ".NET Framework 3.0";
			}
			if (net22 != null)
			{
				net22.Name = ".NET Framework 3.5";
			}
		}

		// Token: 0x06002C8F RID: 11407 RVA: 0x000B58D0 File Offset: 0x000B3AD0
		private void AddRedistList(string dir)
		{
			this.cancellationToken.ThrowIfCancellationRequested();
			string file = Path.Combine(dir, "FrameworkList.xml");
			if (!File.Exists(file))
			{
				return;
			}
			try
			{
				this.allFiles.Add(new ReferenceFileFinder.RefFileList(file));
			}
			catch (InvalidOperationException)
			{
			}
		}

		// Token: 0x06002C90 RID: 11408 RVA: 0x000B5924 File Offset: 0x000B3B24
		private static string[] GetDirs(string dir)
		{
			try
			{
				return Directory.GetDirectories(dir);
			}
			catch
			{
			}
			return Array.Empty<string>();
		}

		// Token: 0x04001121 RID: 4385
		private readonly CancellationToken cancellationToken;

		// Token: 0x04001122 RID: 4386
		private readonly List<ReferenceFileFinder.RefFileList> allFiles;

		// Token: 0x02000B45 RID: 2885
		private sealed class RefFileList
		{
			// Token: 0x1700125E RID: 4702
			// (get) Token: 0x06004760 RID: 18272 RVA: 0x00107670 File Offset: 0x00105870
			public string Filename { get; }

			// Token: 0x1700125F RID: 4703
			// (get) Token: 0x06004761 RID: 18273 RVA: 0x00107678 File Offset: 0x00105878
			public string Redist { get; }

			// Token: 0x17001260 RID: 4704
			// (get) Token: 0x06004762 RID: 18274 RVA: 0x00107680 File Offset: 0x00105880
			// (set) Token: 0x06004763 RID: 18275 RVA: 0x00107688 File Offset: 0x00105888
			public string Name { get; set; }

			// Token: 0x17001261 RID: 4705
			// (get) Token: 0x06004764 RID: 18276 RVA: 0x00107691 File Offset: 0x00105891
			public string RuntimeVersion { get; }

			// Token: 0x17001262 RID: 4706
			// (get) Token: 0x06004765 RID: 18277 RVA: 0x00107699 File Offset: 0x00105899
			public string ToolsVersion { get; }

			// Token: 0x17001263 RID: 4707
			// (get) Token: 0x06004766 RID: 18278 RVA: 0x001076A1 File Offset: 0x001058A1
			public string ShortName { get; }

			// Token: 0x17001264 RID: 4708
			// (get) Token: 0x06004767 RID: 18279 RVA: 0x001076A9 File Offset: 0x001058A9
			public string IncludeFramework { get; }

			// Token: 0x17001265 RID: 4709
			// (get) Token: 0x06004768 RID: 18280 RVA: 0x001076B1 File Offset: 0x001058B1
			public string TargetFrameworkDirectory { get; }

			// Token: 0x17001266 RID: 4710
			// (get) Token: 0x06004769 RID: 18281 RVA: 0x001076B9 File Offset: 0x001058B9
			// (set) Token: 0x0600476A RID: 18282 RVA: 0x001076C1 File Offset: 0x001058C1
			public string TargetFilename { get; set; }

			// Token: 0x17001267 RID: 4711
			// (get) Token: 0x0600476B RID: 18283 RVA: 0x001076CA File Offset: 0x001058CA
			public List<ReferenceFileFinder.RefFile> Files { get; } = new List<ReferenceFileFinder.RefFile>();

			// Token: 0x0600476C RID: 18284 RVA: 0x001076D4 File Offset: 0x001058D4
			public RefFileList(string filename)
			{
				this.Filename = filename;
				string refFilePath = Path.GetDirectoryName(Path.GetDirectoryName(filename));
				XElement root = XDocument.Load(filename, LoadOptions.None).Root;
				if (((root != null) ? root.Name : null) != "FileList")
				{
					throw new InvalidOperationException();
				}
				foreach (XAttribute attr in root.Attributes())
				{
					string text = attr.Name.ToString();
					uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
					if (num <= 1032299059U)
					{
						if (num != 266367750U)
						{
							if (num != 569767030U)
							{
								if (num == 1032299059U)
								{
									if (text == "TargetFrameworkDirectory")
									{
										this.TargetFrameworkDirectory = attr.Value;
									}
								}
							}
							else if (text == "ShortName")
							{
								this.ShortName = attr.Value;
							}
						}
						else if (text == "Name")
						{
							this.Name = attr.Value;
						}
					}
					else if (num <= 2161389477U)
					{
						if (num != 2110396112U)
						{
							if (num == 2161389477U)
							{
								if (text == "RuntimeVersion")
								{
									this.RuntimeVersion = attr.Value;
								}
							}
						}
						else if (text == "ToolsVersion")
						{
							this.ToolsVersion = attr.Value;
						}
					}
					else if (num != 3086937792U)
					{
						if (num == 3612426169U)
						{
							if (text == "IncludeFramework")
							{
								this.IncludeFramework = attr.Value;
							}
						}
					}
					else if (text == "Redist")
					{
						this.Redist = attr.Value;
					}
				}
				foreach (XElement sect in root.Elements())
				{
					if (sect.Name == "File")
					{
						ReferenceFileFinder.RefFile file = new ReferenceFileFinder.RefFile(sect, refFilePath);
						if (!string.IsNullOrEmpty(file.Filename))
						{
							this.Files.Add(file);
						}
					}
				}
				string desc = this.CreateDescription();
				if (string.IsNullOrWhiteSpace(this.Name))
				{
					string d = desc;
					if (d.StartsWith(".NET", StringComparison.OrdinalIgnoreCase))
					{
						d = d.Substring(0, 4) + " " + d.Substring(4);
					}
					this.Name = d;
				}
				this.TargetFilename = this.CreateTargetFilename(desc);
			}

			// Token: 0x0600476D RID: 18285 RVA: 0x001079C0 File Offset: 0x00105BC0
			private string CreateDescription()
			{
				string f = this.Filename;
				if (ReferenceFileFinder.IsDNF20Path(f))
				{
					f = "\\Reference Assemblies\\Microsoft\\Framework\\.NETFramework\\v2.0\\RedistList\\FrameworkList.xml";
				}
				else if (f.EndsWith("\\Reference Assemblies\\Microsoft\\Framework\\v3.0\\RedistList\\FrameworkList.xml", StringComparison.OrdinalIgnoreCase))
				{
					f = "\\Reference Assemblies\\Microsoft\\Framework\\.NETFramework\\v3.0\\RedistList\\FrameworkList.xml";
				}
				else if (f.EndsWith("\\Reference Assemblies\\Microsoft\\Framework\\v3.5\\RedistList\\FrameworkList.xml", StringComparison.OrdinalIgnoreCase))
				{
					f = "\\Reference Assemblies\\Microsoft\\Framework\\.NETFramework\\v3.5\\RedistList\\FrameworkList.xml";
				}
				int index = f.IndexOf("\\Reference Assemblies\\Microsoft\\Framework\\");
				if (index < 0)
				{
					throw new InvalidOperationException();
				}
				f = f.Substring(index + "\\Reference Assemblies\\Microsoft\\Framework\\".Length);
				string[] array = f.Split(new char[]
				{
					Path.DirectorySeparatorChar
				});
				string name = string.Empty;
				foreach (string dir in array)
				{
					if (!StringComparer.OrdinalIgnoreCase.Equals(dir, "Profile"))
					{
						if (StringComparer.OrdinalIgnoreCase.Equals(dir, "RedistList"))
						{
							break;
						}
						if (name.Length != 0)
						{
							name += " ";
						}
						name += dir;
					}
				}
				return name;
			}

			// Token: 0x0600476E RID: 18286 RVA: 0x00107AAE File Offset: 0x00105CAE
			private string CreateTargetFilename(string desc)
			{
				if (desc.StartsWith(".NET", StringComparison.OrdinalIgnoreCase))
				{
					desc = "DOTNET " + desc.Substring(4);
				}
				return desc + ".FileList.xml";
			}

			// Token: 0x0600476F RID: 18287 RVA: 0x00107ADC File Offset: 0x00105CDC
			public override string ToString()
			{
				return string.Concat(new string[]
				{
					this.Filename,
					" - ",
					this.Redist,
					" - ",
					this.Name
				});
			}

			// Token: 0x06004770 RID: 18288 RVA: 0x00107B14 File Offset: 0x00105D14
			public void AddFilesFrom(ReferenceFileFinder.RefFileList olderList)
			{
				if (olderList == null)
				{
					return;
				}
				HashSet<string> existing = new HashSet<string>(from a in this.Files
				select a.AssemblyName, StringComparer.OrdinalIgnoreCase);
				this.Files.AddRange(from a in olderList.Files
				where !existing.Contains(a.AssemblyName)
				select a);
			}
		}

		// Token: 0x02000B46 RID: 2886
		private sealed class RefFile
		{
			// Token: 0x17001268 RID: 4712
			// (get) Token: 0x06004771 RID: 18289 RVA: 0x00107B87 File Offset: 0x00105D87
			public string AssemblyName { get; }

			// Token: 0x17001269 RID: 4713
			// (get) Token: 0x06004772 RID: 18290 RVA: 0x00107B8F File Offset: 0x00105D8F
			public Version Version { get; }

			// Token: 0x1700126A RID: 4714
			// (get) Token: 0x06004773 RID: 18291 RVA: 0x00107B97 File Offset: 0x00105D97
			public string PublicKeyToken { get; }

			// Token: 0x1700126B RID: 4715
			// (get) Token: 0x06004774 RID: 18292 RVA: 0x00107B9F File Offset: 0x00105D9F
			public string Culture { get; }

			// Token: 0x1700126C RID: 4716
			// (get) Token: 0x06004775 RID: 18293 RVA: 0x00107BA7 File Offset: 0x00105DA7
			public string ProcessorArchitecture { get; }

			// Token: 0x1700126D RID: 4717
			// (get) Token: 0x06004776 RID: 18294 RVA: 0x00107BAF File Offset: 0x00105DAF
			public bool InGac { get; }

			// Token: 0x1700126E RID: 4718
			// (get) Token: 0x06004777 RID: 18295 RVA: 0x00107BB7 File Offset: 0x00105DB7
			public bool IsRedistRoot { get; }

			// Token: 0x1700126F RID: 4719
			// (get) Token: 0x06004778 RID: 18296 RVA: 0x00107BBF File Offset: 0x00105DBF
			public string FileVersion { get; }

			// Token: 0x17001270 RID: 4720
			// (get) Token: 0x06004779 RID: 18297 RVA: 0x00107BC7 File Offset: 0x00105DC7
			public string Filename { get; }

			// Token: 0x0600477A RID: 18298 RVA: 0x00107BD0 File Offset: 0x00105DD0
			public RefFile(XElement sect, string refFilePath)
			{
				foreach (XAttribute attr in sect.Attributes())
				{
					string text = attr.Name.ToString();
					uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
					if (num <= 1629252038U)
					{
						if (num <= 1383439124U)
						{
							if (num != 951059580U)
							{
								if (num == 1383439124U)
								{
									if (text == "PublicKeyToken")
									{
										this.PublicKeyToken = attr.Value;
									}
								}
							}
							else if (text == "ProcessorArchitecture")
							{
								this.ProcessorArchitecture = attr.Value;
							}
						}
						else if (num != 1573770551U)
						{
							if (num == 1629252038U)
							{
								if (text == "AssemblyName")
								{
									this.AssemblyName = attr.Value;
								}
							}
						}
						else if (text == "Version")
						{
							this.Version = new Version(attr.Value);
						}
					}
					else if (num <= 2594704733U)
					{
						if (num != 2568731944U)
						{
							if (num == 2594704733U)
							{
								if (text == "FileVersion")
								{
									this.FileVersion = attr.Value;
								}
							}
						}
						else if (text == "IsRedistRoot")
						{
							this.IsRedistRoot = bool.Parse(attr.Value);
						}
					}
					else if (num != 2673490801U)
					{
						if (num != 3201138935U)
						{
							if (num != 3732799863U)
							{
								continue;
							}
							if (!(text == "InGac"))
							{
								continue;
							}
						}
						else if (!(text == "InGAC"))
						{
							continue;
						}
						this.InGac = bool.Parse(attr.Value);
					}
					else if (text == "Culture")
					{
						this.Culture = attr.Value;
					}
				}
				string fn;
				try
				{
					string f = Path.Combine(refFilePath, this.AssemblyName);
					fn = f + ".dll";
					if (!File.Exists(fn))
					{
						fn = f + ".exe";
					}
					if (!File.Exists(fn))
					{
						fn = string.Empty;
					}
				}
				catch (ArgumentException)
				{
					fn = string.Empty;
				}
				this.Filename = fn;
			}

			// Token: 0x0600477B RID: 18299 RVA: 0x00107E68 File Offset: 0x00106068
			public DsDocumentInfo ToDsDocumentInfo()
			{
				if (string.IsNullOrEmpty(this.Filename))
				{
					return DsDocumentInfo.CreateGacDocument(this.AssemblyFullName);
				}
				return DsDocumentInfo.CreateReferenceAssembly(this.AssemblyFullName, this.Filename);
			}

			// Token: 0x17001271 RID: 4721
			// (get) Token: 0x0600477C RID: 18300 RVA: 0x00107E94 File Offset: 0x00106094
			public string AssemblyFullName
			{
				get
				{
					return string.Format("{0}, Version={1}, Culture={2}, PublicKeyToken={3}", new object[]
					{
						this.AssemblyName,
						this.Version,
						string.IsNullOrEmpty(this.Culture) ? "null" : this.Culture,
						string.IsNullOrEmpty(this.PublicKeyToken) ? "null" : this.PublicKeyToken
					});
				}
			}

			// Token: 0x0600477D RID: 18301 RVA: 0x00107EFD File Offset: 0x001060FD
			public override string ToString()
			{
				return this.AssemblyFullName;
			}

			// Token: 0x0600477E RID: 18302 RVA: 0x00107F05 File Offset: 0x00106105
			public void Write(XElement elem)
			{
				elem.SetAttributeValue("name", this.AssemblyFullName);
			}
		}
	}
}
