using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace dnSpy.Documents
{
	// Token: 0x02000501 RID: 1281
	internal sealed class DotNetPathProvider
	{
		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x06002966 RID: 10598 RVA: 0x000ABAE1 File Offset: 0x000A9CE1
		public bool HasDotNet
		{
			get
			{
				return this.netPaths.Length != 0;
			}
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x000ABAF0 File Offset: 0x000A9CF0
		public DotNetPathProvider()
		{
			List<FrameworkPath> list = new List<FrameworkPath>();
			foreach (DotNetPathProvider.DotNetPathInfo info in DotNetPathProvider.GetDotNetBaseDirs())
			{
				list.AddRange(DotNetPathProvider.GetDotNetPaths(info.Directory, info.Bitness));
			}
			FrameworkPaths[] array = (from p in list
			group p by new
			{
				Path = (Path.GetDirectoryName(Path.GetDirectoryName(p.Path)) ?? string.Empty).ToUpperInvariant(),
				Bitness = p.Bitness,
				Version = new DotNetPathProvider.FrameworkVersionIgnoreExtra(p.Version)
			} into g
			where !string.IsNullOrEmpty(g.Key.Path)
			select new FrameworkPaths(g.ToArray<FrameworkPath>())).ToArray<FrameworkPaths>();
			Array.Sort<FrameworkPaths>(array);
			this.netPaths = array;
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x000ABBD8 File Offset: 0x000A9DD8
		public string[] TryGetDotNetPaths(Version version, int bitness)
		{
			int bitness2 = bitness ^ 96;
			FrameworkPaths info = this.TryGetDotNetPathsCore(version.Major, version.Minor, bitness) ?? this.TryGetDotNetPathsCore(version.Major, version.Minor, bitness2);
			if (info != null)
			{
				return info.Paths;
			}
			info = (this.TryGetDotNetPathsCore(version.Major, bitness) ?? this.TryGetDotNetPathsCore(version.Major, bitness2));
			if (info != null)
			{
				return info.Paths;
			}
			info = (this.TryGetDotNetPathsCore(bitness) ?? this.TryGetDotNetPathsCore(bitness2));
			if (info != null)
			{
				return info.Paths;
			}
			return null;
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x000ABC68 File Offset: 0x000A9E68
		private FrameworkPaths TryGetDotNetPathsCore(int major, int minor, int bitness)
		{
			FrameworkPaths fpMajor = null;
			FrameworkPaths fpMajorMinor = null;
			for (int i = this.netPaths.Length - 1; i >= 0; i--)
			{
				FrameworkPaths info = this.netPaths[i];
				if (info.Bitness == bitness && info.Version.Major == major)
				{
					if (fpMajor == null)
					{
						fpMajor = info;
					}
					else
					{
						fpMajor = DotNetPathProvider.BestMinorVersion(minor, fpMajor, info);
					}
					if (info.Version.Minor == minor)
					{
						if (info.HasDotNetAppPath)
						{
							return info;
						}
						if (fpMajorMinor == null)
						{
							fpMajorMinor = info;
						}
					}
				}
			}
			return fpMajorMinor ?? fpMajor;
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x000ABCE4 File Offset: 0x000A9EE4
		private static FrameworkPaths BestMinorVersion(int minor, FrameworkPaths a, FrameworkPaths b)
		{
			uint da = DotNetPathProvider.VerDist(minor, a.Version.Minor);
			uint db = DotNetPathProvider.VerDist(minor, b.Version.Minor);
			if (da < db)
			{
				return a;
			}
			if (db < da)
			{
				return b;
			}
			if (!string.IsNullOrEmpty(b.Version.Extra))
			{
				return a;
			}
			if (!string.IsNullOrEmpty(a.Version.Extra))
			{
				return b;
			}
			return a;
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x000ABD4A File Offset: 0x000A9F4A
		private static uint VerDist(int minVer, int ver)
		{
			if (ver >= minVer)
			{
				return (uint)(ver - minVer);
			}
			return (uint)(int.MinValue + minVer - ver - 1);
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x000ABD60 File Offset: 0x000A9F60
		private FrameworkPaths TryGetDotNetPathsCore(int major, int bitness)
		{
			FrameworkPaths fpMajor = null;
			for (int i = this.netPaths.Length - 1; i >= 0; i--)
			{
				FrameworkPaths info = this.netPaths[i];
				if (info.Bitness == bitness && info.Version.Major == major)
				{
					if (info.HasDotNetAppPath)
					{
						return info;
					}
					if (fpMajor == null)
					{
						fpMajor = info;
					}
				}
			}
			return fpMajor;
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x000ABDB4 File Offset: 0x000A9FB4
		private FrameworkPaths TryGetDotNetPathsCore(int bitness)
		{
			FrameworkPaths best = null;
			for (int i = this.netPaths.Length - 1; i >= 0; i--)
			{
				FrameworkPaths info = this.netPaths[i];
				if (info.Bitness == bitness)
				{
					if (info.HasDotNetAppPath)
					{
						return info;
					}
					if (best == null)
					{
						best = info;
					}
				}
			}
			return best;
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x000ABDFA File Offset: 0x000A9FFA
		private static IEnumerable<DotNetPathProvider.DotNetPathInfo> GetDotNetBaseDirs()
		{
			HashSet<string> hash = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			foreach (string text in DotNetPathProvider.GetDotNetBaseDirCandidates())
			{
				string path = text.Trim();
				if (Directory.Exists(path))
				{
					try
					{
						path = Path.Combine(Path.GetDirectoryName(path), Path.GetFileName(path));
					}
					catch (ArgumentException)
					{
						continue;
					}
					catch (PathTooLongException)
					{
						continue;
					}
					if (hash.Add(path))
					{
						string file;
						try
						{
							file = Path.Combine(path, "dotnet.exe");
						}
						catch
						{
							continue;
						}
						if (File.Exists(file))
						{
							int bitness;
							try
							{
								bitness = DotNetPathProvider.GetPeFileBitness(file);
							}
							catch
							{
								continue;
							}
							if (bitness != -1)
							{
								yield return new DotNetPathProvider.DotNetPathInfo(path, bitness);
							}
						}
					}
				}
			}
			IEnumerator<string> enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x000ABE03 File Offset: 0x000AA003
		private static IEnumerable<string> GetDotNetBaseDirCandidates()
		{
			string[] envVars = new string[]
			{
				"PATH",
				"DOTNET_ROOT(x86)",
				"DOTNET_ROOT"
			};
			string[] array = envVars;
			for (int i = 0; i < array.Length; i++)
			{
				string pathEnvVar = Environment.GetEnvironmentVariable(array[i]) ?? string.Empty;
				foreach (string path in pathEnvVar.Split(new char[]
				{
					Path.PathSeparator
				}, StringSplitOptions.RemoveEmptyEntries))
				{
					yield return path;
				}
				string[] array2 = null;
			}
			array = null;
			string regPathFormat = (IntPtr.Size == 4) ? "SOFTWARE\\dotnet\\Setup\\InstalledVersions\\{0}" : "SOFTWARE\\WOW6432Node\\dotnet\\Setup\\InstalledVersions\\{0}";
			string[] archs = new string[]
			{
				"x86",
				"x64"
			};
			foreach (string arch in archs)
			{
				string installLocation;
				if (DotNetPathProvider.TryGetInstallLocationFromRegistry(string.Format(regPathFormat, arch), out installLocation))
				{
					yield return installLocation;
				}
			}
			array = null;
			string progDirX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
			string progDir = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
			if (!string.IsNullOrEmpty(progDirX86) && StringComparer.OrdinalIgnoreCase.Equals(progDirX86, progDir))
			{
				string baseDir = Path.GetDirectoryName(progDir);
				if (baseDir != null)
				{
					progDir = Path.Combine(baseDir, "Program Files");
				}
			}
			if (!string.IsNullOrEmpty(progDir))
			{
				yield return Path.Combine(progDir, "dotnet");
			}
			if (!string.IsNullOrEmpty(progDirX86))
			{
				yield return Path.Combine(progDirX86, "dotnet");
			}
			yield break;
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x000ABE0C File Offset: 0x000AA00C
		private static bool TryGetInstallLocationFromRegistry(string regPath, [NotNullWhen(true)] out string installLocation)
		{
			bool result;
			using (RegistryKey key = Registry.LocalMachine.OpenSubKey(regPath))
			{
				installLocation = (((key != null) ? key.GetValue("InstallLocation") : null) as string);
				result = (installLocation != null);
			}
			return result;
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x000ABE60 File Offset: 0x000AA060
		private static IEnumerable<FrameworkPath> GetDotNetPaths(string basePath, int bitness)
		{
			if (!Directory.Exists(basePath))
			{
				yield break;
			}
			string sharedDir = Path.Combine(basePath, "shared");
			if (!Directory.Exists(sharedDir))
			{
				yield break;
			}
			foreach (string versionsDir in DotNetPathProvider.GetDirectories(sharedDir))
			{
				foreach (string dir in DotNetPathProvider.GetDirectories(versionsDir))
				{
					string name = Path.GetFileName(dir);
					Match i = Regex.Match(name, "^(\\d+)\\.(\\d+)\\.(\\d+)$");
					if (i.Groups.Count == 4)
					{
						GroupCollection g = i.Groups;
						yield return new FrameworkPath(dir, bitness, DotNetPathProvider.ToFrameworkVersion(g[1].Value, g[2].Value, g[3].Value, string.Empty));
					}
					else
					{
						i = Regex.Match(name, "^(\\d+)\\.(\\d+)\\.(\\d+)-(.*)$");
						if (i.Groups.Count == 5)
						{
							GroupCollection g2 = i.Groups;
							yield return new FrameworkPath(dir, bitness, DotNetPathProvider.ToFrameworkVersion(g2[1].Value, g2[2].Value, g2[3].Value, g2[4].Value));
						}
					}
				}
				string[] array2 = null;
			}
			string[] array = null;
			yield break;
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x000ABE78 File Offset: 0x000AA078
		private static int ParseInt32(string s)
		{
			int res;
			if (!int.TryParse(s, out res))
			{
				return 0;
			}
			return res;
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x000ABE92 File Offset: 0x000AA092
		private static FrameworkVersion ToFrameworkVersion(string a, string b, string c, string d)
		{
			return new FrameworkVersion(DotNetPathProvider.ParseInt32(a), DotNetPathProvider.ParseInt32(b), DotNetPathProvider.ParseInt32(c), d);
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x000ABEAC File Offset: 0x000AA0AC
		private static string[] GetDirectories(string dir)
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

		// Token: 0x06002975 RID: 10613 RVA: 0x000ABEDC File Offset: 0x000AA0DC
		private static int GetPeFileBitness(string file)
		{
			int result;
			using (FileStream f = File.OpenRead(file))
			{
				BinaryReader r = new BinaryReader(f);
				if (r.ReadUInt16() != 23117)
				{
					result = -1;
				}
				else
				{
					f.Position = 60L;
					f.Position = (long)((ulong)r.ReadUInt32());
					if (r.ReadUInt32() != 17744U)
					{
						result = -1;
					}
					else
					{
						f.Position += 20L;
						ushort magic = r.ReadUInt16();
						if (magic == 267)
						{
							result = 32;
						}
						else if (magic == 523)
						{
							result = 64;
						}
						else
						{
							result = -1;
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x000ABF80 File Offset: 0x000AA180
		public Version TryGetDotNetVersion(string filename)
		{
			foreach (FrameworkPaths info in this.netPaths)
			{
				string[] paths = info.Paths;
				for (int j = 0; j < paths.Length; j++)
				{
					if (FileUtils.IsFileInDir(paths[j], filename))
					{
						return info.SystemVersion;
					}
				}
			}
			return null;
		}

		// Token: 0x04000FF8 RID: 4088
		private readonly FrameworkPaths[] netPaths;

		// Token: 0x04000FF9 RID: 4089
		private const string DotNetExeName = "dotnet.exe";

		// Token: 0x02000AEB RID: 2795
		private readonly struct DotNetPathInfo
		{
			// Token: 0x06004567 RID: 17767 RVA: 0x00101AAF File Offset: 0x000FFCAF
			public DotNetPathInfo(string directory, int bitness)
			{
				if (directory == null)
				{
					throw new ArgumentNullException("directory");
				}
				this.Directory = directory;
				this.Bitness = bitness;
			}

			// Token: 0x04001F20 RID: 7968
			public readonly string Directory;

			// Token: 0x04001F21 RID: 7969
			public readonly int Bitness;
		}

		// Token: 0x02000AEC RID: 2796
		private readonly struct FrameworkVersionIgnoreExtra : IEquatable<DotNetPathProvider.FrameworkVersionIgnoreExtra>
		{
			// Token: 0x06004568 RID: 17768 RVA: 0x00101ACE File Offset: 0x000FFCCE
			public FrameworkVersionIgnoreExtra(FrameworkVersion version)
			{
				this.version = version;
			}

			// Token: 0x06004569 RID: 17769 RVA: 0x00101AD8 File Offset: 0x000FFCD8
			public bool Equals(DotNetPathProvider.FrameworkVersionIgnoreExtra other)
			{
				return this.version.Major == other.version.Major && this.version.Minor == other.version.Minor && this.version.Patch == other.version.Patch && this.version.Extra.Length == 0 == (other.version.Extra.Length == 0);
			}

			// Token: 0x0600456A RID: 17770 RVA: 0x00101B58 File Offset: 0x000FFD58
			public override bool Equals(object obj)
			{
				if (obj is DotNetPathProvider.FrameworkVersionIgnoreExtra)
				{
					DotNetPathProvider.FrameworkVersionIgnoreExtra other = (DotNetPathProvider.FrameworkVersionIgnoreExtra)obj;
					return this.Equals(other);
				}
				return false;
			}

			// Token: 0x0600456B RID: 17771 RVA: 0x00101B7D File Offset: 0x000FFD7D
			public override int GetHashCode()
			{
				return this.version.Major ^ this.version.Minor ^ this.version.Patch ^ ((this.version.Extra.Length == 0) ? 0 : -1);
			}

			// Token: 0x04001F22 RID: 7970
			private readonly FrameworkVersion version;
		}
	}
}
