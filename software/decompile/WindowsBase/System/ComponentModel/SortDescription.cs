using System;
using MS.Internal.WindowsBase;

namespace System.ComponentModel
{
	// Token: 0x02000136 RID: 310
	public struct SortDescription
	{
		// Token: 0x06000ABE RID: 2750 RVA: 0x00049CF8 File Offset: 0x000482F8
		public SortDescription(string propertyName, ListSortDirection direction)
		{
			if (direction != ListSortDirection.Ascending && direction != ListSortDirection.Descending)
			{
				throw new InvalidEnumArgumentException("direction", (int)direction, typeof(ListSortDirection));
			}
			this._propertyName = propertyName;
			this._direction = direction;
			this._sealed = false;
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00049D2C File Offset: 0x0004832C
		// (set) Token: 0x06000AC0 RID: 2752 RVA: 0x00049D34 File Offset: 0x00048334
		public string PropertyName
		{
			get
			{
				return this._propertyName;
			}
			set
			{
				if (this._sealed)
				{
					throw new InvalidOperationException(SR.Get("CannotChangeAfterSealed", new object[]
					{
						"SortDescription"
					}));
				}
				this._propertyName = value;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x00049D63 File Offset: 0x00048363
		// (set) Token: 0x06000AC2 RID: 2754 RVA: 0x00049D6C File Offset: 0x0004836C
		public ListSortDirection Direction
		{
			get
			{
				return this._direction;
			}
			set
			{
				if (this._sealed)
				{
					throw new InvalidOperationException(SR.Get("CannotChangeAfterSealed", new object[]
					{
						"SortDescription"
					}));
				}
				if (value < ListSortDirection.Ascending || value > ListSortDirection.Descending)
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ListSortDirection));
				}
				this._direction = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x00049DC4 File Offset: 0x000483C4
		public bool IsSealed
		{
			get
			{
				return this._sealed;
			}
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00049DCC File Offset: 0x000483CC
		public override bool Equals(object obj)
		{
			return obj is SortDescription && this == (SortDescription)obj;
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00049DE9 File Offset: 0x000483E9
		public static bool operator ==(SortDescription sd1, SortDescription sd2)
		{
			return sd1.PropertyName == sd2.PropertyName && sd1.Direction == sd2.Direction;
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00049E12 File Offset: 0x00048412
		public static bool operator !=(SortDescription sd1, SortDescription sd2)
		{
			return !(sd1 == sd2);
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x00049E20 File Offset: 0x00048420
		public override int GetHashCode()
		{
			int num = this.Direction.GetHashCode();
			if (this.PropertyName != null)
			{
				num = this.PropertyName.GetHashCode() + num;
			}
			return num;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00049E59 File Offset: 0x00048459
		internal void Seal()
		{
			this._sealed = true;
		}

		// Token: 0x04001158 RID: 4440
		private string _propertyName;

		// Token: 0x04001159 RID: 4441
		private ListSortDirection _direction;

		// Token: 0x0400115A RID: 4442
		private bool _sealed;
	}
}
