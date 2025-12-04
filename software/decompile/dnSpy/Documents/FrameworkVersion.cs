using System;

namespace dnSpy.Documents
{
	// Token: 0x0200050C RID: 1292
	internal readonly struct FrameworkVersion : IComparable<FrameworkVersion>, IEquatable<FrameworkVersion>
	{
		// Token: 0x060029BD RID: 10685 RVA: 0x000AD378 File Offset: 0x000AB578
		public FrameworkVersion(int major, int minor, int patch, string extra)
		{
			this.Major = major;
			this.Minor = minor;
			this.Patch = patch;
			this.Extra = extra;
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x000AD398 File Offset: 0x000AB598
		public override string ToString()
		{
			if (this.Extra.Length == 0)
			{
				return string.Format("{0}.{1}.{2}", this.Major, this.Minor, this.Patch);
			}
			return string.Format("{0}.{1}.{2}-{3}", new object[]
			{
				this.Major,
				this.Minor,
				this.Patch,
				this.Extra
			});
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x000AD424 File Offset: 0x000AB624
		public int CompareTo(FrameworkVersion other)
		{
			int c = this.Major.CompareTo(other.Major);
			if (c != 0)
			{
				return c;
			}
			c = this.Minor.CompareTo(other.Minor);
			if (c != 0)
			{
				return c;
			}
			c = this.Patch.CompareTo(other.Patch);
			if (c != 0)
			{
				return c;
			}
			return FrameworkVersion.CompareExtra(this.Extra, other.Extra);
		}

		// Token: 0x060029C0 RID: 10688 RVA: 0x000AD487 File Offset: 0x000AB687
		private static int CompareExtra(string a, string b)
		{
			if (a.Length == 0 && b.Length == 0)
			{
				return 0;
			}
			if (a.Length == 0)
			{
				return 1;
			}
			if (b.Length == 0)
			{
				return -1;
			}
			return StringComparer.Ordinal.Compare(a, b);
		}

		// Token: 0x060029C1 RID: 10689 RVA: 0x000AD4BC File Offset: 0x000AB6BC
		public bool Equals(FrameworkVersion other)
		{
			return this.Major == other.Major && this.Minor == other.Minor && this.Patch == other.Patch && StringComparer.Ordinal.Equals(this.Extra, other.Extra);
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x000AD50C File Offset: 0x000AB70C
		public override bool Equals(object obj)
		{
			if (obj is FrameworkVersion)
			{
				FrameworkVersion other = (FrameworkVersion)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x060029C3 RID: 10691 RVA: 0x000AD531 File Offset: 0x000AB731
		public override int GetHashCode()
		{
			return this.Major ^ this.Minor ^ this.Patch ^ StringComparer.Ordinal.GetHashCode(this.Extra ?? string.Empty);
		}

		// Token: 0x0400101D RID: 4125
		public readonly int Major;

		// Token: 0x0400101E RID: 4126
		public readonly int Minor;

		// Token: 0x0400101F RID: 4127
		public readonly int Patch;

		// Token: 0x04001020 RID: 4128
		public readonly string Extra;
	}
}
