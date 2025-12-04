using System;
using System.ComponentModel;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000463 RID: 1123
	[TypeConverter(typeof(KeySplineConverter))]
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public class KeySpline : Freezable, IFormattable
	{
		// Token: 0x06002F98 RID: 12184 RVA: 0x0012AE8C File Offset: 0x0012948C
		public KeySpline()
		{
			this._controlPoint1 = new Point(0.0, 0.0);
			this._controlPoint2 = new Point(1.0, 1.0);
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x0012AED9 File Offset: 0x001294D9
		public KeySpline(double x1, double y1, double x2, double y2) : this(new Point(x1, y1), new Point(x2, y2))
		{
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x0012AEF0 File Offset: 0x001294F0
		public KeySpline(Point controlPoint1, Point controlPoint2)
		{
			if (!this.IsValidControlPoint(controlPoint1))
			{
				throw new ArgumentException(SR.Get("Animation_KeySpline_InvalidValue", new object[]
				{
					"controlPoint1",
					controlPoint1
				}));
			}
			if (!this.IsValidControlPoint(controlPoint2))
			{
				throw new ArgumentException(SR.Get("Animation_KeySpline_InvalidValue", new object[]
				{
					"controlPoint2",
					controlPoint2
				}));
			}
			this._controlPoint1 = controlPoint1;
			this._controlPoint2 = controlPoint2;
			this._isDirty = true;
		}

		// Token: 0x06002F9B RID: 12187 RVA: 0x0012AF78 File Offset: 0x00129578
		protected override Freezable CreateInstanceCore()
		{
			return new KeySpline();
		}

		// Token: 0x06002F9C RID: 12188 RVA: 0x0012AF80 File Offset: 0x00129580
		protected override void CloneCore(Freezable sourceFreezable)
		{
			KeySpline sourceKeySpline = (KeySpline)sourceFreezable;
			base.CloneCore(sourceFreezable);
			this.CloneCommon(sourceKeySpline);
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x0012AFA4 File Offset: 0x001295A4
		protected override void CloneCurrentValueCore(Freezable sourceFreezable)
		{
			KeySpline sourceKeySpline = (KeySpline)sourceFreezable;
			base.CloneCurrentValueCore(sourceFreezable);
			this.CloneCommon(sourceKeySpline);
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x0012AFC8 File Offset: 0x001295C8
		protected override void GetAsFrozenCore(Freezable sourceFreezable)
		{
			KeySpline sourceKeySpline = (KeySpline)sourceFreezable;
			base.GetAsFrozenCore(sourceFreezable);
			this.CloneCommon(sourceKeySpline);
		}

		// Token: 0x06002F9F RID: 12191 RVA: 0x0012AFEC File Offset: 0x001295EC
		protected override void GetCurrentValueAsFrozenCore(Freezable sourceFreezable)
		{
			KeySpline sourceKeySpline = (KeySpline)sourceFreezable;
			base.GetCurrentValueAsFrozenCore(sourceFreezable);
			this.CloneCommon(sourceKeySpline);
		}

		// Token: 0x06002FA0 RID: 12192 RVA: 0x0012B00E File Offset: 0x0012960E
		protected override void OnChanged()
		{
			this._isDirty = true;
			base.OnChanged();
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06002FA1 RID: 12193 RVA: 0x0012B01D File Offset: 0x0012961D
		// (set) Token: 0x06002FA2 RID: 12194 RVA: 0x0012B02C File Offset: 0x0012962C
		public Point ControlPoint1
		{
			get
			{
				base.ReadPreamble();
				return this._controlPoint1;
			}
			set
			{
				base.WritePreamble();
				if (value != this._controlPoint1)
				{
					if (!this.IsValidControlPoint(value))
					{
						throw new ArgumentException(SR.Get("Animation_KeySpline_InvalidValue", new object[]
						{
							"ControlPoint1",
							value
						}));
					}
					this._controlPoint1 = value;
					base.WritePostscript();
				}
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06002FA3 RID: 12195 RVA: 0x0012B08A File Offset: 0x0012968A
		// (set) Token: 0x06002FA4 RID: 12196 RVA: 0x0012B098 File Offset: 0x00129698
		public Point ControlPoint2
		{
			get
			{
				base.ReadPreamble();
				return this._controlPoint2;
			}
			set
			{
				base.WritePreamble();
				if (value != this._controlPoint2)
				{
					if (!this.IsValidControlPoint(value))
					{
						throw new ArgumentException(SR.Get("Animation_KeySpline_InvalidValue", new object[]
						{
							"ControlPoint2",
							value
						}));
					}
					this._controlPoint2 = value;
					base.WritePostscript();
				}
			}
		}

		// Token: 0x06002FA5 RID: 12197 RVA: 0x0012B0F6 File Offset: 0x001296F6
		public double GetSplineProgress(double linearProgress)
		{
			base.ReadPreamble();
			if (this._isDirty)
			{
				this.Build();
			}
			if (!this._isSpecified)
			{
				return linearProgress;
			}
			this.SetParameterFromX(linearProgress);
			return KeySpline.GetBezierValue(this._By, this._Cy, this._parameter);
		}

		// Token: 0x06002FA6 RID: 12198 RVA: 0x0012B134 File Offset: 0x00129734
		private bool IsValidControlPoint(Point point)
		{
			return point.X >= 0.0 && point.X <= 1.0;
		}

		// Token: 0x06002FA7 RID: 12199 RVA: 0x0012B160 File Offset: 0x00129760
		private void Build()
		{
			if (this._controlPoint1 == new Point(0.0, 0.0) && this._controlPoint2 == new Point(1.0, 1.0))
			{
				this._isSpecified = false;
			}
			else
			{
				this._isSpecified = true;
				this._parameter = 0.0;
				this._Bx = 3.0 * this._controlPoint1.X;
				this._Cx = 3.0 * this._controlPoint2.X;
				this._Cx_Bx = 2.0 * (this._Cx - this._Bx);
				this._three_Cx = 3.0 - this._Cx;
				this._By = 3.0 * this._controlPoint1.Y;
				this._Cy = 3.0 * this._controlPoint2.Y;
			}
			this._isDirty = false;
		}

		// Token: 0x06002FA8 RID: 12200 RVA: 0x0012B280 File Offset: 0x00129880
		private static double GetBezierValue(double b, double c, double t)
		{
			double num = 1.0 - t;
			double num2 = t * t;
			return b * t * num * num + c * num2 * num + num2 * t;
		}

		// Token: 0x06002FA9 RID: 12201 RVA: 0x0012B2B0 File Offset: 0x001298B0
		private void GetXAndDx(double t, out double x, out double dx)
		{
			double num = 1.0 - t;
			double num2 = t * t;
			double num3 = num * num;
			x = this._Bx * t * num3 + this._Cx * num2 * num + num2 * t;
			dx = this._Bx * num3 + this._Cx_Bx * num * t + this._three_Cx * num2;
		}

		// Token: 0x06002FAA RID: 12202 RVA: 0x0012B30C File Offset: 0x0012990C
		private void SetParameterFromX(double time)
		{
			double num = 0.0;
			double num2 = 1.0;
			if (time == 0.0)
			{
				this._parameter = 0.0;
				return;
			}
			if (time == 1.0)
			{
				this._parameter = 1.0;
				return;
			}
			while (num2 - num > 1E-06)
			{
				double num3;
				double num4;
				this.GetXAndDx(this._parameter, out num3, out num4);
				double num5 = Math.Abs(num4);
				if (num3 > time)
				{
					num2 = this._parameter;
				}
				else
				{
					num = this._parameter;
				}
				if (Math.Abs(num3 - time) < 0.001 * num5)
				{
					break;
				}
				if (num5 > 1E-06)
				{
					double num6 = this._parameter - (num3 - time) / num4;
					if (num6 >= num2)
					{
						this._parameter = (this._parameter + num2) / 2.0;
					}
					else if (num6 <= num)
					{
						this._parameter = (this._parameter + num) / 2.0;
					}
					else
					{
						this._parameter = num6;
					}
				}
				else
				{
					this._parameter = (num + num2) / 2.0;
				}
			}
		}

		// Token: 0x06002FAB RID: 12203 RVA: 0x0012B434 File Offset: 0x00129A34
		private void CloneCommon(KeySpline sourceKeySpline)
		{
			this._controlPoint1 = sourceKeySpline._controlPoint1;
			this._controlPoint2 = sourceKeySpline._controlPoint2;
			this._isDirty = true;
		}

		// Token: 0x06002FAC RID: 12204 RVA: 0x0012B455 File Offset: 0x00129A55
		public override string ToString()
		{
			base.ReadPreamble();
			return this.InternalConvertToString(null, null);
		}

		// Token: 0x06002FAD RID: 12205 RVA: 0x0012B465 File Offset: 0x00129A65
		public string ToString(IFormatProvider formatProvider)
		{
			base.ReadPreamble();
			return this.InternalConvertToString(null, formatProvider);
		}

		// Token: 0x06002FAE RID: 12206 RVA: 0x0012B475 File Offset: 0x00129A75
		string IFormattable.ToString(string format, IFormatProvider formatProvider)
		{
			base.ReadPreamble();
			return this.InternalConvertToString(format, formatProvider);
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x0012B488 File Offset: 0x00129A88
		internal string InternalConvertToString(string format, IFormatProvider formatProvider)
		{
			char numericListSeparator = TokenizerHelper.GetNumericListSeparator(formatProvider);
			return string.Format(formatProvider, "{1}{0}{2}", numericListSeparator, this._controlPoint1, this._controlPoint2);
		}

		// Token: 0x04001F1C RID: 7964
		private Point _controlPoint1;

		// Token: 0x04001F1D RID: 7965
		private Point _controlPoint2;

		// Token: 0x04001F1E RID: 7966
		private bool _isSpecified;

		// Token: 0x04001F1F RID: 7967
		private bool _isDirty;

		// Token: 0x04001F20 RID: 7968
		private double _parameter;

		// Token: 0x04001F21 RID: 7969
		private double _Bx;

		// Token: 0x04001F22 RID: 7970
		private double _Cx;

		// Token: 0x04001F23 RID: 7971
		private double _Cx_Bx;

		// Token: 0x04001F24 RID: 7972
		private double _three_Cx;

		// Token: 0x04001F25 RID: 7973
		private double _By;

		// Token: 0x04001F26 RID: 7974
		private double _Cy;

		// Token: 0x04001F27 RID: 7975
		private const double accuracy = 0.001;

		// Token: 0x04001F28 RID: 7976
		private const double fuzz = 1E-06;
	}
}
