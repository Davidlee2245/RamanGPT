using System;

namespace System.Windows
{
	// Token: 0x02000168 RID: 360
	public struct LocalValueEntry
	{
		// Token: 0x06000DC3 RID: 3523 RVA: 0x00052760 File Offset: 0x00050D60
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x00052774 File Offset: 0x00050D74
		public override bool Equals(object obj)
		{
			LocalValueEntry localValueEntry = (LocalValueEntry)obj;
			return this._dp == localValueEntry._dp && this._value == localValueEntry._value;
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x000527A6 File Offset: 0x00050DA6
		public static bool operator ==(LocalValueEntry obj1, LocalValueEntry obj2)
		{
			return obj1.Equals(obj2);
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x000527BB File Offset: 0x00050DBB
		public static bool operator !=(LocalValueEntry obj1, LocalValueEntry obj2)
		{
			return !(obj1 == obj2);
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000DC7 RID: 3527 RVA: 0x000527C7 File Offset: 0x00050DC7
		public DependencyProperty Property
		{
			get
			{
				return this._dp;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x000527CF File Offset: 0x00050DCF
		public object Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x000527D7 File Offset: 0x00050DD7
		internal LocalValueEntry(DependencyProperty dp, object value)
		{
			this._dp = dp;
			this._value = value;
		}

		// Token: 0x040011F9 RID: 4601
		internal DependencyProperty _dp;

		// Token: 0x040011FA RID: 4602
		internal object _value;
	}
}
