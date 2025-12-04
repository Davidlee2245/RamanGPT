using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;

namespace dnSpy.Documents
{
	// Token: 0x0200050A RID: 1290
	[DebuggerDisplay("{Bitness,d}-bit {Version,nq} {DebuggerPaths,nq}")]
	internal sealed class FrameworkPaths : IComparable<FrameworkPaths>
	{
		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x060029B5 RID: 10677 RVA: 0x000AD15B File Offset: 0x000AB35B
		private string DebuggerPaths
		{
			get
			{
				return string.Join(Path.PathSeparator.ToString(), this.Paths);
			}
		}

		// Token: 0x060029B6 RID: 10678 RVA: 0x000AD174 File Offset: 0x000AB374
		public FrameworkPaths(FrameworkPath[] paths)
		{
			FrameworkPath firstPath = paths[0];
			string[] allPaths = (from a in paths
			select a.Path).ToArray<string>();
			Array.Sort<string>(allPaths, new Comparison<string>(FrameworkPaths.SortPaths));
			this.Paths = allPaths;
			this.Bitness = firstPath.Bitness;
			this.Version = firstPath.Version;
			this.SystemVersion = new Version(firstPath.Version.Major, firstPath.Version.Minor, firstPath.Version.Patch, 0);
			foreach (string p in this.Paths)
			{
				if (StringComparer.OrdinalIgnoreCase.Equals(Path.GetFileName(Path.GetDirectoryName(p)), "Microsoft.NETCore.App"))
				{
					this.HasDotNetAppPath = 1;
					return;
				}
			}
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x000AD254 File Offset: 0x000AB454
		private static int SortPaths(string x, string y)
		{
			int c = FrameworkPaths.GetPathGroupOrder(x) - FrameworkPaths.GetPathGroupOrder(y);
			if (c != 0)
			{
				return c;
			}
			return StringComparer.OrdinalIgnoreCase.Compare(x, y);
		}

		// Token: 0x060029B8 RID: 10680 RVA: 0x000AD280 File Offset: 0x000AB480
		private static int GetPathGroupOrder(string path)
		{
			if (StringComparer.OrdinalIgnoreCase.Equals(Path.GetFileName(Path.GetDirectoryName(path)), "Microsoft.NETCore.App"))
			{
				return int.MaxValue;
			}
			return 0;
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x000AD2A8 File Offset: 0x000AB4A8
		public int CompareTo([AllowNull] FrameworkPaths other)
		{
			if (other == null)
			{
				return 1;
			}
			int c = this.Version.CompareTo(other.Version);
			if (c != 0)
			{
				return c;
			}
			c = this.Bitness - other.Bitness;
			if (c != 0)
			{
				return c;
			}
			return FrameworkPaths.CompareTo(this.Paths, other.Paths);
		}

		// Token: 0x060029BA RID: 10682 RVA: 0x000AD2F8 File Offset: 0x000AB4F8
		private static int CompareTo(string[] a, string[] b)
		{
			if (a.Length != b.Length)
			{
				return a.Length - b.Length;
			}
			for (int i = 0; i < a.Length; i++)
			{
				int c = StringComparer.OrdinalIgnoreCase.Compare(Path.GetDirectoryName(a[i]), Path.GetDirectoryName(b[i]));
				if (c != 0)
				{
					return c;
				}
			}
			return 0;
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x060029BB RID: 10683 RVA: 0x000AD344 File Offset: 0x000AB544
		internal bool HasDotNetAppPath { get; }

		// Token: 0x04001014 RID: 4116
		public readonly string[] Paths;

		// Token: 0x04001015 RID: 4117
		public readonly int Bitness;

		// Token: 0x04001016 RID: 4118
		public readonly FrameworkVersion Version;

		// Token: 0x04001017 RID: 4119
		public readonly Version SystemVersion;

		// Token: 0x04001018 RID: 4120
		private const string DotNetAppDir = "Microsoft.NETCore.App";
	}
}
