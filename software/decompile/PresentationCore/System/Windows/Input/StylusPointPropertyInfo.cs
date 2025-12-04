using System;
using System.ComponentModel;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x02000376 RID: 886
	public class StylusPointPropertyInfo : StylusPointProperty
	{
		// Token: 0x060024EE RID: 9454 RVA: 0x001059C0 File Offset: 0x00103FC0
		public StylusPointPropertyInfo(StylusPointProperty stylusPointProperty) : base(stylusPointProperty)
		{
			StylusPointPropertyInfo stylusPointPropertyInfoDefault = StylusPointPropertyInfoDefaults.GetStylusPointPropertyInfoDefault(stylusPointProperty);
			this._min = stylusPointPropertyInfoDefault.Minimum;
			this._max = stylusPointPropertyInfoDefault.Maximum;
			this._resolution = stylusPointPropertyInfoDefault.Resolution;
			this._unit = stylusPointPropertyInfoDefault.Unit;
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x00105A0C File Offset: 0x0010400C
		public StylusPointPropertyInfo(StylusPointProperty stylusPointProperty, int minimum, int maximum, StylusPointPropertyUnit unit, float resolution) : base(stylusPointProperty)
		{
			if (!StylusPointPropertyUnitHelper.IsDefined(unit))
			{
				throw new InvalidEnumArgumentException("unit", (int)unit, typeof(StylusPointPropertyUnit));
			}
			if (maximum < minimum)
			{
				throw new ArgumentException(SR.Get("Stylus_InvalidMax"), "maximum");
			}
			if (resolution < 0f)
			{
				throw new ArgumentException(SR.Get("InvalidStylusPointPropertyInfoResolution"), "resolution");
			}
			this._min = minimum;
			this._max = maximum;
			this._resolution = resolution;
			this._unit = unit;
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x060024F0 RID: 9456 RVA: 0x00105A95 File Offset: 0x00104095
		public int Minimum
		{
			get
			{
				return this._min;
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x060024F1 RID: 9457 RVA: 0x00105A9D File Offset: 0x0010409D
		public int Maximum
		{
			get
			{
				return this._max;
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x060024F2 RID: 9458 RVA: 0x00105AA5 File Offset: 0x001040A5
		// (set) Token: 0x060024F3 RID: 9459 RVA: 0x00105AAD File Offset: 0x001040AD
		public float Resolution
		{
			get
			{
				return this._resolution;
			}
			internal set
			{
				this._resolution = value;
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x060024F4 RID: 9460 RVA: 0x00105AB6 File Offset: 0x001040B6
		public StylusPointPropertyUnit Unit
		{
			get
			{
				return this._unit;
			}
		}

		// Token: 0x060024F5 RID: 9461 RVA: 0x00105ABE File Offset: 0x001040BE
		internal static bool AreCompatible(StylusPointPropertyInfo stylusPointPropertyInfo1, StylusPointPropertyInfo stylusPointPropertyInfo2)
		{
			if (stylusPointPropertyInfo1 == null || stylusPointPropertyInfo2 == null)
			{
				throw new ArgumentNullException("stylusPointPropertyInfo");
			}
			return stylusPointPropertyInfo1.Id == stylusPointPropertyInfo2.Id && stylusPointPropertyInfo1.IsButton == stylusPointPropertyInfo2.IsButton;
		}

		// Token: 0x0400179D RID: 6045
		private int _min;

		// Token: 0x0400179E RID: 6046
		private int _max;

		// Token: 0x0400179F RID: 6047
		private float _resolution;

		// Token: 0x040017A0 RID: 6048
		private StylusPointPropertyUnit _unit;
	}
}
