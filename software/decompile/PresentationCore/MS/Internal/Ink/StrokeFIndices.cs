using System;
using System.Globalization;

namespace MS.Internal.Ink
{
	// Token: 0x02000336 RID: 822
	internal struct StrokeFIndices : IEquatable<StrokeFIndices>
	{
		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060022A5 RID: 8869 RVA: 0x000F6AAD File Offset: 0x000F50AD
		internal static double BeforeFirst
		{
			get
			{
				return double.MinValue;
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060022A6 RID: 8870 RVA: 0x000F6AB8 File Offset: 0x000F50B8
		internal static double AfterLast
		{
			get
			{
				return double.MaxValue;
			}
		}

		// Token: 0x060022A7 RID: 8871 RVA: 0x000F6AC3 File Offset: 0x000F50C3
		internal StrokeFIndices(double beginFIndex, double endFIndex)
		{
			this._beginFIndex = beginFIndex;
			this._endFIndex = endFIndex;
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060022A8 RID: 8872 RVA: 0x000F6AD3 File Offset: 0x000F50D3
		// (set) Token: 0x060022A9 RID: 8873 RVA: 0x000F6ADB File Offset: 0x000F50DB
		internal double BeginFIndex
		{
			get
			{
				return this._beginFIndex;
			}
			set
			{
				this._beginFIndex = value;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060022AA RID: 8874 RVA: 0x000F6AE4 File Offset: 0x000F50E4
		// (set) Token: 0x060022AB RID: 8875 RVA: 0x000F6AEC File Offset: 0x000F50EC
		internal double EndFIndex
		{
			get
			{
				return this._endFIndex;
			}
			set
			{
				this._endFIndex = value;
			}
		}

		// Token: 0x060022AC RID: 8876 RVA: 0x000F6AF8 File Offset: 0x000F50F8
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"{",
				StrokeFIndices.GetStringRepresentation(this._beginFIndex),
				",",
				StrokeFIndices.GetStringRepresentation(this._endFIndex),
				"}"
			});
		}

		// Token: 0x060022AD RID: 8877 RVA: 0x000F6B44 File Offset: 0x000F5144
		public bool Equals(StrokeFIndices strokeFIndices)
		{
			return strokeFIndices == this;
		}

		// Token: 0x060022AE RID: 8878 RVA: 0x000F6B52 File Offset: 0x000F5152
		public override bool Equals(object obj)
		{
			return obj != null && !(base.GetType() != obj.GetType()) && (StrokeFIndices)obj == this;
		}

		// Token: 0x060022AF RID: 8879 RVA: 0x000F6B87 File Offset: 0x000F5187
		public override int GetHashCode()
		{
			return this._beginFIndex.GetHashCode() ^ this._endFIndex.GetHashCode();
		}

		// Token: 0x060022B0 RID: 8880 RVA: 0x000F6BA0 File Offset: 0x000F51A0
		public static bool operator ==(StrokeFIndices sfiLeft, StrokeFIndices sfiRight)
		{
			return DoubleUtil.AreClose(sfiLeft._beginFIndex, sfiRight._beginFIndex) && DoubleUtil.AreClose(sfiLeft._endFIndex, sfiRight._endFIndex);
		}

		// Token: 0x060022B1 RID: 8881 RVA: 0x000F6BC8 File Offset: 0x000F51C8
		public static bool operator !=(StrokeFIndices sfiLeft, StrokeFIndices sfiRight)
		{
			return !(sfiLeft == sfiRight);
		}

		// Token: 0x060022B2 RID: 8882 RVA: 0x000F6BD4 File Offset: 0x000F51D4
		internal static string GetStringRepresentation(double fIndex)
		{
			if (DoubleUtil.AreClose(fIndex, StrokeFIndices.BeforeFirst))
			{
				return "BeforeFirst";
			}
			if (DoubleUtil.AreClose(fIndex, StrokeFIndices.AfterLast))
			{
				return "AfterLast";
			}
			return fIndex.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060022B3 RID: 8883 RVA: 0x000F6C08 File Offset: 0x000F5208
		internal static StrokeFIndices Empty
		{
			get
			{
				return StrokeFIndices.s_empty;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x060022B4 RID: 8884 RVA: 0x000F6C0F File Offset: 0x000F520F
		internal static StrokeFIndices Full
		{
			get
			{
				return StrokeFIndices.s_full;
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x060022B5 RID: 8885 RVA: 0x000F6C16 File Offset: 0x000F5216
		internal bool IsEmpty
		{
			get
			{
				return DoubleUtil.GreaterThanOrClose(this._beginFIndex, this._endFIndex);
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x060022B6 RID: 8886 RVA: 0x000F6C29 File Offset: 0x000F5229
		internal bool IsFull
		{
			get
			{
				return DoubleUtil.AreClose(this._beginFIndex, StrokeFIndices.BeforeFirst) && DoubleUtil.AreClose(this._endFIndex, StrokeFIndices.AfterLast);
			}
		}

		// Token: 0x060022B7 RID: 8887 RVA: 0x000F6C4F File Offset: 0x000F524F
		internal int CompareTo(StrokeFIndices fIndices)
		{
			if (DoubleUtil.AreClose(this.BeginFIndex, fIndices.BeginFIndex))
			{
				return 0;
			}
			if (DoubleUtil.GreaterThan(this.BeginFIndex, fIndices.BeginFIndex))
			{
				return 1;
			}
			return -1;
		}

		// Token: 0x0400165D RID: 5725
		private static StrokeFIndices s_empty = new StrokeFIndices(StrokeFIndices.AfterLast, StrokeFIndices.BeforeFirst);

		// Token: 0x0400165E RID: 5726
		private static StrokeFIndices s_full = new StrokeFIndices(StrokeFIndices.BeforeFirst, StrokeFIndices.AfterLast);

		// Token: 0x0400165F RID: 5727
		private double _beginFIndex;

		// Token: 0x04001660 RID: 5728
		private double _endFIndex;
	}
}
