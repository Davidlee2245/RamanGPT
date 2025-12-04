using System;
using System.ComponentModel;
using MS.Internal.WindowsBase;

namespace System.Windows.Threading
{
	// Token: 0x0200017B RID: 379
	internal struct PriorityRange
	{
		// Token: 0x06000EB6 RID: 3766 RVA: 0x00054B85 File Offset: 0x00053185
		public PriorityRange(DispatcherPriority min, DispatcherPriority max)
		{
			this = default(PriorityRange);
			this.Initialize(min, true, max, true);
		}

		// Token: 0x06000EB7 RID: 3767 RVA: 0x00054B98 File Offset: 0x00053198
		public PriorityRange(DispatcherPriority min, bool isMinInclusive, DispatcherPriority max, bool isMaxInclusive)
		{
			this = default(PriorityRange);
			this.Initialize(min, isMinInclusive, max, isMaxInclusive);
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x00054BAC File Offset: 0x000531AC
		public DispatcherPriority Min
		{
			get
			{
				return this._min;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x00054BB4 File Offset: 0x000531B4
		public DispatcherPriority Max
		{
			get
			{
				return this._max;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x00054BBC File Offset: 0x000531BC
		public bool IsMinInclusive
		{
			get
			{
				return this._isMinInclusive;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000EBB RID: 3771 RVA: 0x00054BC4 File Offset: 0x000531C4
		public bool IsMaxInclusive
		{
			get
			{
				return this._isMaxInclusive;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000EBC RID: 3772 RVA: 0x00054BCC File Offset: 0x000531CC
		public bool IsValid
		{
			get
			{
				return this._min > DispatcherPriority.Invalid && this._min <= DispatcherPriority.Send && this._max > DispatcherPriority.Invalid && this._max <= DispatcherPriority.Send;
			}
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x00054BFC File Offset: 0x000531FC
		public bool Contains(DispatcherPriority priority)
		{
			if (priority <= DispatcherPriority.Invalid || priority > DispatcherPriority.Send)
			{
				return false;
			}
			if (!this.IsValid)
			{
				return false;
			}
			bool flag;
			if (this._isMinInclusive)
			{
				flag = (priority >= this._min);
			}
			else
			{
				flag = (priority > this._min);
			}
			if (flag)
			{
				if (this._isMaxInclusive)
				{
					flag = (priority <= this._max);
				}
				else
				{
					flag = (priority < this._max);
				}
			}
			return flag;
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x00054C68 File Offset: 0x00053268
		public bool Contains(PriorityRange priorityRange)
		{
			if (!priorityRange.IsValid)
			{
				return false;
			}
			if (!this.IsValid)
			{
				return false;
			}
			bool flag = false;
			if (priorityRange._isMinInclusive)
			{
				flag = this.Contains(priorityRange.Min);
			}
			else if (priorityRange.Min >= this._min && priorityRange.Min < this._max)
			{
				flag = true;
			}
			if (flag)
			{
				if (priorityRange._isMaxInclusive)
				{
					flag = this.Contains(priorityRange.Max);
				}
				else if (priorityRange.Max > this._min && priorityRange.Max <= this._max)
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x00054D00 File Offset: 0x00053300
		public override bool Equals(object o)
		{
			return o is PriorityRange && this.Equals((PriorityRange)o);
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x00054D18 File Offset: 0x00053318
		public bool Equals(PriorityRange priorityRange)
		{
			return priorityRange._min == this._min && priorityRange._isMinInclusive == this._isMinInclusive && priorityRange._max == this._max && priorityRange._isMaxInclusive == this._isMaxInclusive;
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x00054D54 File Offset: 0x00053354
		public static bool operator ==(PriorityRange priorityRange1, PriorityRange priorityRange2)
		{
			return priorityRange1.Equals(priorityRange2);
		}

		// Token: 0x06000EC2 RID: 3778 RVA: 0x00054D5E File Offset: 0x0005335E
		public static bool operator !=(PriorityRange priorityRange1, PriorityRange priorityRange2)
		{
			return !(priorityRange1 == priorityRange2);
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x00054D6A File Offset: 0x0005336A
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x00054D7C File Offset: 0x0005337C
		private void Initialize(DispatcherPriority min, bool isMinInclusive, DispatcherPriority max, bool isMaxInclusive)
		{
			if (min < DispatcherPriority.Invalid || min > DispatcherPriority.Send)
			{
				throw new InvalidEnumArgumentException("min", (int)min, typeof(DispatcherPriority));
			}
			if (min == DispatcherPriority.Inactive)
			{
				throw new ArgumentException(SR.Get("InvalidPriority"), "min");
			}
			if (max < DispatcherPriority.Invalid || max > DispatcherPriority.Send)
			{
				throw new InvalidEnumArgumentException("max", (int)max, typeof(DispatcherPriority));
			}
			if (max == DispatcherPriority.Inactive)
			{
				throw new ArgumentException(SR.Get("InvalidPriority"), "max");
			}
			if (max < min)
			{
				throw new ArgumentException(SR.Get("InvalidPriorityRangeOrder"));
			}
			this._min = min;
			this._isMinInclusive = isMinInclusive;
			this._max = max;
			this._isMaxInclusive = isMaxInclusive;
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x00054E28 File Offset: 0x00053428
		private PriorityRange(DispatcherPriority min, DispatcherPriority max, bool ignored)
		{
			this._min = min;
			this._isMinInclusive = true;
			this._max = max;
			this._isMaxInclusive = true;
		}

		// Token: 0x0400123A RID: 4666
		public static readonly PriorityRange All = new PriorityRange(DispatcherPriority.Inactive, DispatcherPriority.Send, true);

		// Token: 0x0400123B RID: 4667
		public static readonly PriorityRange None = new PriorityRange(DispatcherPriority.Invalid, DispatcherPriority.Invalid, true);

		// Token: 0x0400123C RID: 4668
		private DispatcherPriority _min;

		// Token: 0x0400123D RID: 4669
		private bool _isMinInclusive;

		// Token: 0x0400123E RID: 4670
		private DispatcherPriority _max;

		// Token: 0x0400123F RID: 4671
		private bool _isMaxInclusive;
	}
}
