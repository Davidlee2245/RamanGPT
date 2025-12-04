using System;
using System.Collections.ObjectModel;
using MS.Internal.PresentationCore;

namespace System.Windows.Input
{
	// Token: 0x0200032B RID: 811
	public struct StylusPoint : IEquatable<StylusPoint>
	{
		// Token: 0x060021FD RID: 8701 RVA: 0x000F0185 File Offset: 0x000EE785
		public StylusPoint(double x, double y)
		{
			this = new StylusPoint(x, y, StylusPoint.DefaultPressure, null, null, false, false);
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x000F0198 File Offset: 0x000EE798
		public StylusPoint(double x, double y, float pressureFactor)
		{
			this = new StylusPoint(x, y, pressureFactor, null, null, false, true);
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x000F01A7 File Offset: 0x000EE7A7
		public StylusPoint(double x, double y, float pressureFactor, StylusPointDescription stylusPointDescription, int[] additionalValues)
		{
			this = new StylusPoint(x, y, pressureFactor, stylusPointDescription, additionalValues, true, true);
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x000F01B8 File Offset: 0x000EE7B8
		internal StylusPoint(double x, double y, float pressureFactor, StylusPointDescription stylusPointDescription, int[] additionalValues, bool validateAdditionalData, bool validatePressureFactor)
		{
			if (double.IsNaN(x))
			{
				throw new ArgumentOutOfRangeException("x", SR.Get("InvalidStylusPointXYNaN"));
			}
			if (double.IsNaN(y))
			{
				throw new ArgumentOutOfRangeException("y", SR.Get("InvalidStylusPointXYNaN"));
			}
			if (validatePressureFactor && (pressureFactor == float.NaN || pressureFactor < 0f || pressureFactor > 1f))
			{
				throw new ArgumentOutOfRangeException("pressureFactor", SR.Get("InvalidPressureValue"));
			}
			this._x = StylusPoint.GetClampedXYValue(x);
			this._y = StylusPoint.GetClampedXYValue(y);
			this._stylusPointDescription = stylusPointDescription;
			this._additionalValues = additionalValues;
			this._pressureFactor = pressureFactor;
			if (validateAdditionalData)
			{
				if (stylusPointDescription == null)
				{
					throw new ArgumentNullException("stylusPointDescription");
				}
				if (stylusPointDescription.PropertyCount > StylusPointDescription.RequiredCountOfProperties && additionalValues == null)
				{
					throw new ArgumentNullException("additionalValues");
				}
				if (additionalValues != null)
				{
					ReadOnlyCollection<StylusPointPropertyInfo> stylusPointProperties = stylusPointDescription.GetStylusPointProperties();
					int num = stylusPointProperties.Count - StylusPointDescription.RequiredCountOfProperties;
					if (additionalValues.Length != num)
					{
						throw new ArgumentException(SR.Get("InvalidAdditionalDataForStylusPoint"), "additionalValues");
					}
					int[] additionalValues2 = new int[stylusPointDescription.GetExpectedAdditionalDataCount()];
					this._additionalValues = additionalValues2;
					int i = StylusPointDescription.RequiredCountOfProperties;
					int num2 = 0;
					while (i < stylusPointProperties.Count)
					{
						this.SetPropertyValue(stylusPointProperties[i], additionalValues[num2], false);
						i++;
						num2++;
					}
				}
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06002201 RID: 8705 RVA: 0x000F030C File Offset: 0x000EE90C
		// (set) Token: 0x06002202 RID: 8706 RVA: 0x000F0314 File Offset: 0x000EE914
		public double X
		{
			get
			{
				return this._x;
			}
			set
			{
				if (double.IsNaN(value))
				{
					throw new ArgumentOutOfRangeException("X", SR.Get("InvalidStylusPointXYNaN"));
				}
				this._x = StylusPoint.GetClampedXYValue(value);
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06002203 RID: 8707 RVA: 0x000F033F File Offset: 0x000EE93F
		// (set) Token: 0x06002204 RID: 8708 RVA: 0x000F0347 File Offset: 0x000EE947
		public double Y
		{
			get
			{
				return this._y;
			}
			set
			{
				if (double.IsNaN(value))
				{
					throw new ArgumentOutOfRangeException("Y", SR.Get("InvalidStylusPointXYNaN"));
				}
				this._y = StylusPoint.GetClampedXYValue(value);
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06002205 RID: 8709 RVA: 0x000F0372 File Offset: 0x000EE972
		// (set) Token: 0x06002206 RID: 8710 RVA: 0x000F03A0 File Offset: 0x000EE9A0
		public float PressureFactor
		{
			get
			{
				if (this._pressureFactor > 1f)
				{
					return 1f;
				}
				if (this._pressureFactor < 0f)
				{
					return 0f;
				}
				return this._pressureFactor;
			}
			set
			{
				if (value < 0f || value > 1f)
				{
					throw new ArgumentOutOfRangeException("PressureFactor", SR.Get("InvalidPressureValue"));
				}
				this._pressureFactor = value;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06002207 RID: 8711 RVA: 0x000F03CE File Offset: 0x000EE9CE
		// (set) Token: 0x06002208 RID: 8712 RVA: 0x000F03E9 File Offset: 0x000EE9E9
		public StylusPointDescription Description
		{
			get
			{
				if (this._stylusPointDescription == null)
				{
					this._stylusPointDescription = new StylusPointDescription();
				}
				return this._stylusPointDescription;
			}
			internal set
			{
				this._stylusPointDescription = value;
			}
		}

		// Token: 0x06002209 RID: 8713 RVA: 0x000F03F2 File Offset: 0x000EE9F2
		public bool HasProperty(StylusPointProperty stylusPointProperty)
		{
			return this.Description.HasProperty(stylusPointProperty);
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x000F0400 File Offset: 0x000EEA00
		public int GetPropertyValue(StylusPointProperty stylusPointProperty)
		{
			if (stylusPointProperty == null)
			{
				throw new ArgumentNullException("stylusPointProperty");
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.X)
			{
				return (int)this._x;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.Y)
			{
				return (int)this._y;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.NormalPressure)
			{
				int maximum = this.Description.GetPropertyInfo(StylusPointProperties.NormalPressure).Maximum;
				return (int)(this._pressureFactor * (float)maximum);
			}
			int propertyIndex = this.Description.GetPropertyIndex(stylusPointProperty.Id);
			if (-1 == propertyIndex)
			{
				throw new ArgumentException(SR.Get("InvalidStylusPointProperty"), "stylusPointProperty");
			}
			if (!stylusPointProperty.IsButton)
			{
				return this._additionalValues[propertyIndex - 3];
			}
			bool flag = this._additionalValues[this._additionalValues.Length - 1] != 0;
			int buttonBitPosition = this.Description.GetButtonBitPosition(stylusPointProperty);
			int num = 1 << buttonBitPosition;
			if (((flag ? 1 : 0) & num) != 0)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x0600220B RID: 8715 RVA: 0x000F04EC File Offset: 0x000EEAEC
		public void SetPropertyValue(StylusPointProperty stylusPointProperty, int value)
		{
			this.SetPropertyValue(stylusPointProperty, value, true);
		}

		// Token: 0x0600220C RID: 8716 RVA: 0x000F04F8 File Offset: 0x000EEAF8
		internal void SetPropertyValue(StylusPointProperty stylusPointProperty, int value, bool copyBeforeWrite)
		{
			if (stylusPointProperty == null)
			{
				throw new ArgumentNullException("stylusPointProperty");
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.X)
			{
				double xyValue = (double)value;
				this._x = StylusPoint.GetClampedXYValue(xyValue);
				return;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.Y)
			{
				double xyValue2 = (double)value;
				this._y = StylusPoint.GetClampedXYValue(xyValue2);
				return;
			}
			if (stylusPointProperty.Id == StylusPointPropertyIds.NormalPressure)
			{
				StylusPointPropertyInfo propertyInfo = this.Description.GetPropertyInfo(StylusPointProperties.NormalPressure);
				int minimum = propertyInfo.Minimum;
				int maximum = propertyInfo.Maximum;
				if (maximum == 0)
				{
					this._pressureFactor = 0f;
					return;
				}
				this._pressureFactor = Convert.ToSingle(minimum + value) / Convert.ToSingle(maximum);
				return;
			}
			else
			{
				int propertyIndex = this.Description.GetPropertyIndex(stylusPointProperty.Id);
				if (-1 == propertyIndex)
				{
					throw new ArgumentException(SR.Get("InvalidStylusPointProperty"), "propertyId");
				}
				if (!stylusPointProperty.IsButton)
				{
					if (copyBeforeWrite)
					{
						this.CopyAdditionalData();
					}
					this._additionalValues[propertyIndex - 3] = value;
					return;
				}
				if (value < 0 || value > 1)
				{
					throw new ArgumentOutOfRangeException("value", SR.Get("InvalidMinMaxForButton"));
				}
				if (copyBeforeWrite)
				{
					this.CopyAdditionalData();
				}
				int num = this._additionalValues[this._additionalValues.Length - 1];
				int buttonBitPosition = this.Description.GetButtonBitPosition(stylusPointProperty);
				int num2 = 1 << buttonBitPosition;
				if (value == 0)
				{
					num &= ~num2;
				}
				else
				{
					num |= num2;
				}
				this._additionalValues[this._additionalValues.Length - 1] = num;
				return;
			}
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x000F066E File Offset: 0x000EEC6E
		public static explicit operator Point(StylusPoint stylusPoint)
		{
			return new Point(stylusPoint.X, stylusPoint.Y);
		}

		// Token: 0x0600220E RID: 8718 RVA: 0x000F0683 File Offset: 0x000EEC83
		public Point ToPoint()
		{
			return new Point(this.X, this.Y);
		}

		// Token: 0x0600220F RID: 8719 RVA: 0x000F0696 File Offset: 0x000EEC96
		public static bool operator ==(StylusPoint stylusPoint1, StylusPoint stylusPoint2)
		{
			return StylusPoint.Equals(stylusPoint1, stylusPoint2);
		}

		// Token: 0x06002210 RID: 8720 RVA: 0x000F069F File Offset: 0x000EEC9F
		public static bool operator !=(StylusPoint stylusPoint1, StylusPoint stylusPoint2)
		{
			return !StylusPoint.Equals(stylusPoint1, stylusPoint2);
		}

		// Token: 0x06002211 RID: 8721 RVA: 0x000F06AC File Offset: 0x000EECAC
		public static bool Equals(StylusPoint stylusPoint1, StylusPoint stylusPoint2)
		{
			if (stylusPoint1._x != stylusPoint2._x || stylusPoint1._y != stylusPoint2._y || stylusPoint1._pressureFactor != stylusPoint2._pressureFactor)
			{
				return false;
			}
			if (stylusPoint1._additionalValues == null && stylusPoint2._additionalValues == null)
			{
				return true;
			}
			if (stylusPoint1.Description == stylusPoint2.Description || StylusPointDescription.AreCompatible(stylusPoint1.Description, stylusPoint2.Description))
			{
				for (int i = 0; i < stylusPoint1._additionalValues.Length; i++)
				{
					if (stylusPoint1._additionalValues[i] != stylusPoint2._additionalValues[i])
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002212 RID: 8722 RVA: 0x000F074C File Offset: 0x000EED4C
		public override bool Equals(object o)
		{
			if (o == null || !(o is StylusPoint))
			{
				return false;
			}
			StylusPoint stylusPoint = (StylusPoint)o;
			return StylusPoint.Equals(this, stylusPoint);
		}

		// Token: 0x06002213 RID: 8723 RVA: 0x000F0779 File Offset: 0x000EED79
		public bool Equals(StylusPoint value)
		{
			return StylusPoint.Equals(this, value);
		}

		// Token: 0x06002214 RID: 8724 RVA: 0x000F0788 File Offset: 0x000EED88
		public override int GetHashCode()
		{
			int num = this._x.GetHashCode() ^ this._y.GetHashCode() ^ this._pressureFactor.GetHashCode();
			if (this._stylusPointDescription != null)
			{
				num ^= this._stylusPointDescription.GetHashCode();
			}
			if (this._additionalValues != null)
			{
				for (int i = 0; i < this._additionalValues.Length; i++)
				{
					num ^= this._additionalValues[i];
				}
			}
			return num;
		}

		// Token: 0x06002215 RID: 8725 RVA: 0x000F07F6 File Offset: 0x000EEDF6
		internal int[] GetAdditionalData()
		{
			return this._additionalValues;
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x000F07FE File Offset: 0x000EEDFE
		internal float GetUntruncatedPressureFactor()
		{
			return this._pressureFactor;
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x000F0808 File Offset: 0x000EEE08
		internal int[] GetPacketData()
		{
			int num = 2;
			if (this._additionalValues != null)
			{
				num += this._additionalValues.Length;
			}
			if (this.Description.ContainsTruePressure)
			{
				num++;
			}
			int[] array = new int[num];
			array[0] = (int)this._x;
			array[1] = (int)this._y;
			int num2 = 2;
			if (this.Description.ContainsTruePressure)
			{
				num2 = 3;
				array[2] = this.GetPropertyValue(StylusPointProperties.NormalPressure);
			}
			if (this._additionalValues != null)
			{
				for (int i = 0; i < this._additionalValues.Length; i++)
				{
					array[i + num2] = this._additionalValues[i];
				}
			}
			return array;
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x000F089E File Offset: 0x000EEE9E
		internal bool HasDefaultPressure
		{
			get
			{
				return this._pressureFactor == StylusPoint.DefaultPressure;
			}
		}

		// Token: 0x06002219 RID: 8729 RVA: 0x000F08B0 File Offset: 0x000EEEB0
		private void CopyAdditionalData()
		{
			if (this._additionalValues != null)
			{
				int[] array = new int[this._additionalValues.Length];
				for (int i = 0; i < this._additionalValues.Length; i++)
				{
					array[i] = this._additionalValues[i];
				}
				this._additionalValues = array;
			}
		}

		// Token: 0x0600221A RID: 8730 RVA: 0x000F08F8 File Offset: 0x000EEEF8
		private static double GetClampedXYValue(double xyValue)
		{
			if (xyValue > StylusPoint.MaxXY)
			{
				return StylusPoint.MaxXY;
			}
			if (xyValue < StylusPoint.MinXY)
			{
				return StylusPoint.MinXY;
			}
			return xyValue;
		}

		// Token: 0x0400161C RID: 5660
		internal static readonly float DefaultPressure = 0.5f;

		// Token: 0x0400161D RID: 5661
		private double _x;

		// Token: 0x0400161E RID: 5662
		private double _y;

		// Token: 0x0400161F RID: 5663
		private float _pressureFactor;

		// Token: 0x04001620 RID: 5664
		private int[] _additionalValues;

		// Token: 0x04001621 RID: 5665
		private StylusPointDescription _stylusPointDescription;

		// Token: 0x04001622 RID: 5666
		public static readonly double MaxXY = 81164736.2834643;

		// Token: 0x04001623 RID: 5667
		public static readonly double MinXY = -81164736.3212596;
	}
}
