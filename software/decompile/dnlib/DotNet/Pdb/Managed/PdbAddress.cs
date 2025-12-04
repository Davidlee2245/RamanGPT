using System;
using System.Diagnostics;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Managed
{
	// Token: 0x02000228 RID: 552
	[DebuggerDisplay("{Section}:{Offset}")]
	internal readonly struct PdbAddress : IEquatable<PdbAddress>, IComparable<PdbAddress>
	{
		// Token: 0x06001B07 RID: 6919 RVA: 0x000560FA File Offset: 0x000542FA
		public PdbAddress(ushort section, int offset)
		{
			this.Section = section;
			this.Offset = (uint)offset;
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x0005610A File Offset: 0x0005430A
		public PdbAddress(ushort section, uint offset)
		{
			this.Section = section;
			this.Offset = offset;
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x0005611A File Offset: 0x0005431A
		public static bool operator <=(PdbAddress a, PdbAddress b)
		{
			return a.CompareTo(b) <= 0;
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x0005612A File Offset: 0x0005432A
		public static bool operator <(PdbAddress a, PdbAddress b)
		{
			return a.CompareTo(b) < 0;
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x00056137 File Offset: 0x00054337
		public static bool operator >=(PdbAddress a, PdbAddress b)
		{
			return a.CompareTo(b) >= 0;
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x00056147 File Offset: 0x00054347
		public static bool operator >(PdbAddress a, PdbAddress b)
		{
			return a.CompareTo(b) > 0;
		}

		// Token: 0x06001B0D RID: 6925 RVA: 0x00056154 File Offset: 0x00054354
		public static bool operator ==(PdbAddress a, PdbAddress b)
		{
			return a.Equals(b);
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x0005615E File Offset: 0x0005435E
		public static bool operator !=(PdbAddress a, PdbAddress b)
		{
			return !a.Equals(b);
		}

		// Token: 0x06001B0F RID: 6927 RVA: 0x0005616C File Offset: 0x0005436C
		public int CompareTo(PdbAddress other)
		{
			if (this.Section != other.Section)
			{
				return this.Section.CompareTo(other.Section);
			}
			return this.Offset.CompareTo(other.Offset);
		}

		// Token: 0x06001B10 RID: 6928 RVA: 0x000561B0 File Offset: 0x000543B0
		public bool Equals(PdbAddress other)
		{
			return this.Section == other.Section && this.Offset == other.Offset;
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x000561D0 File Offset: 0x000543D0
		public override bool Equals(object obj)
		{
			return obj is PdbAddress && this.Equals((PdbAddress)obj);
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x000561E8 File Offset: 0x000543E8
		public override int GetHashCode()
		{
			return (int)this.Section << 16 ^ (int)this.Offset;
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x000561FA File Offset: 0x000543FA
		public override string ToString()
		{
			return string.Format("{0:X4}:{1:X8}", this.Section, this.Offset);
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x0005621C File Offset: 0x0005441C
		public static PdbAddress ReadAddress(ref DataReader reader)
		{
			uint offset = reader.ReadUInt32();
			return new PdbAddress(reader.ReadUInt16(), offset);
		}

		// Token: 0x04000A12 RID: 2578
		public readonly ushort Section;

		// Token: 0x04000A13 RID: 2579
		public readonly uint Offset;
	}
}
