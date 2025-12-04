using System;
using System.Diagnostics;
using dnlib.DotNet.MD;

namespace dnlib.DotNet
{
	// Token: 0x020000DC RID: 220
	[DebuggerDisplay("{Table} {Rid}")]
	public readonly struct MDToken : IEquatable<MDToken>, IComparable<MDToken>
	{
		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600095A RID: 2394 RVA: 0x000189E4 File Offset: 0x00016BE4
		public Table Table
		{
			get
			{
				return MDToken.ToTable(this.token);
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x000189F1 File Offset: 0x00016BF1
		public uint Rid
		{
			get
			{
				return MDToken.ToRID(this.token);
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x0600095C RID: 2396 RVA: 0x000189FE File Offset: 0x00016BFE
		public uint Raw
		{
			get
			{
				return this.token;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x00018A06 File Offset: 0x00016C06
		public bool IsNull
		{
			get
			{
				return this.Rid == 0U;
			}
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x00018A11 File Offset: 0x00016C11
		public MDToken(uint token)
		{
			this.token = token;
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x00018A1A File Offset: 0x00016C1A
		public MDToken(int token)
		{
			this = new MDToken((uint)token);
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x00018A23 File Offset: 0x00016C23
		public MDToken(Table table, uint rid)
		{
			this = new MDToken((uint)((uint)table << 24) | rid);
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x00018A31 File Offset: 0x00016C31
		public MDToken(Table table, int rid)
		{
			this = new MDToken((uint)((int)((int)table << 24) | rid));
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x00018A3F File Offset: 0x00016C3F
		public static uint ToRID(uint token)
		{
			return token & 16777215U;
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x00018A48 File Offset: 0x00016C48
		public static uint ToRID(int token)
		{
			return MDToken.ToRID((uint)token);
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00018A50 File Offset: 0x00016C50
		public static Table ToTable(uint token)
		{
			return (Table)(token >> 24);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x00018A57 File Offset: 0x00016C57
		public static Table ToTable(int token)
		{
			return MDToken.ToTable((uint)token);
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x00018A5F File Offset: 0x00016C5F
		public int ToInt32()
		{
			return (int)this.token;
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x00018A67 File Offset: 0x00016C67
		public uint ToUInt32()
		{
			return this.token;
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x00018A6F File Offset: 0x00016C6F
		public static bool operator ==(MDToken left, MDToken right)
		{
			return left.CompareTo(right) == 0;
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x00018A7C File Offset: 0x00016C7C
		public static bool operator !=(MDToken left, MDToken right)
		{
			return left.CompareTo(right) != 0;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x00018A89 File Offset: 0x00016C89
		public static bool operator <(MDToken left, MDToken right)
		{
			return left.CompareTo(right) < 0;
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x00018A96 File Offset: 0x00016C96
		public static bool operator >(MDToken left, MDToken right)
		{
			return left.CompareTo(right) > 0;
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x00018AA3 File Offset: 0x00016CA3
		public static bool operator <=(MDToken left, MDToken right)
		{
			return left.CompareTo(right) <= 0;
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x00018AB3 File Offset: 0x00016CB3
		public static bool operator >=(MDToken left, MDToken right)
		{
			return left.CompareTo(right) >= 0;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x00018AC4 File Offset: 0x00016CC4
		public int CompareTo(MDToken other)
		{
			return this.token.CompareTo(other.token);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00018AE5 File Offset: 0x00016CE5
		public bool Equals(MDToken other)
		{
			return this.CompareTo(other) == 0;
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00018AF1 File Offset: 0x00016CF1
		public override bool Equals(object obj)
		{
			return obj is MDToken && this.Equals((MDToken)obj);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00018B09 File Offset: 0x00016D09
		public override int GetHashCode()
		{
			return (int)this.token;
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x00018B14 File Offset: 0x00016D14
		public override string ToString()
		{
			return this.token.ToString("X8");
		}

		// Token: 0x040002EB RID: 747
		public const uint RID_MASK = 16777215U;

		// Token: 0x040002EC RID: 748
		public const uint RID_MAX = 16777215U;

		// Token: 0x040002ED RID: 749
		public const int TABLE_SHIFT = 24;

		// Token: 0x040002EE RID: 750
		private readonly uint token;
	}
}
