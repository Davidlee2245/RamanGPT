using System;
using System.ComponentModel;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Animation
{
	// Token: 0x02000465 RID: 1125
	[TypeConverter(typeof(KeyTimeConverter))]
	public struct KeyTime : IEquatable<KeyTime>
	{
		// Token: 0x06002FB6 RID: 12214 RVA: 0x0012B7C4 File Offset: 0x00129DC4
		public static KeyTime FromPercent(double percent)
		{
			if (percent < 0.0 || percent > 1.0)
			{
				throw new ArgumentOutOfRangeException("percent", SR.Get("Animation_KeyTime_InvalidPercentValue", new object[]
				{
					percent
				}));
			}
			return new KeyTime
			{
				_value = percent,
				_type = KeyTimeType.Percent
			};
		}

		// Token: 0x06002FB7 RID: 12215 RVA: 0x0012B82C File Offset: 0x00129E2C
		public static KeyTime FromTimeSpan(TimeSpan timeSpan)
		{
			if (timeSpan < TimeSpan.Zero)
			{
				throw new ArgumentOutOfRangeException("timeSpan", SR.Get("Animation_KeyTime_LessThanZero", new object[]
				{
					timeSpan
				}));
			}
			return new KeyTime
			{
				_value = timeSpan,
				_type = KeyTimeType.TimeSpan
			};
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06002FB8 RID: 12216 RVA: 0x0012B888 File Offset: 0x00129E88
		public static KeyTime Uniform
		{
			get
			{
				return new KeyTime
				{
					_type = KeyTimeType.Uniform
				};
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06002FB9 RID: 12217 RVA: 0x0012B8A8 File Offset: 0x00129EA8
		public static KeyTime Paced
		{
			get
			{
				return new KeyTime
				{
					_type = KeyTimeType.Paced
				};
			}
		}

		// Token: 0x06002FBA RID: 12218 RVA: 0x0012B8C8 File Offset: 0x00129EC8
		public static bool Equals(KeyTime keyTime1, KeyTime keyTime2)
		{
			if (keyTime1._type == keyTime2._type)
			{
				switch (keyTime1._type)
				{
				case KeyTimeType.Percent:
					if ((double)keyTime1._value != (double)keyTime2._value)
					{
						return false;
					}
					break;
				case KeyTimeType.TimeSpan:
					if ((TimeSpan)keyTime1._value != (TimeSpan)keyTime2._value)
					{
						return false;
					}
					break;
				}
				return true;
			}
			return false;
		}

		// Token: 0x06002FBB RID: 12219 RVA: 0x0012B93E File Offset: 0x00129F3E
		public static bool operator ==(KeyTime keyTime1, KeyTime keyTime2)
		{
			return KeyTime.Equals(keyTime1, keyTime2);
		}

		// Token: 0x06002FBC RID: 12220 RVA: 0x0012B947 File Offset: 0x00129F47
		public static bool operator !=(KeyTime keyTime1, KeyTime keyTime2)
		{
			return !KeyTime.Equals(keyTime1, keyTime2);
		}

		// Token: 0x06002FBD RID: 12221 RVA: 0x0012B953 File Offset: 0x00129F53
		public bool Equals(KeyTime value)
		{
			return KeyTime.Equals(this, value);
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x0012B961 File Offset: 0x00129F61
		public override bool Equals(object value)
		{
			return value != null && value is KeyTime && this == (KeyTime)value;
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x0012B981 File Offset: 0x00129F81
		public override int GetHashCode()
		{
			if (this._value != null)
			{
				return this._value.GetHashCode();
			}
			return this._type.GetHashCode();
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x0012B9A8 File Offset: 0x00129FA8
		public override string ToString()
		{
			return new KeyTimeConverter().ConvertToString(this);
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x0012B9BF File Offset: 0x00129FBF
		public static implicit operator KeyTime(TimeSpan timeSpan)
		{
			return KeyTime.FromTimeSpan(timeSpan);
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06002FC2 RID: 12226 RVA: 0x0012B9C7 File Offset: 0x00129FC7
		public TimeSpan TimeSpan
		{
			get
			{
				if (this._type == KeyTimeType.TimeSpan)
				{
					return (TimeSpan)this._value;
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06002FC3 RID: 12227 RVA: 0x0012B9E3 File Offset: 0x00129FE3
		public double Percent
		{
			get
			{
				if (this._type == KeyTimeType.Percent)
				{
					return (double)this._value;
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06002FC4 RID: 12228 RVA: 0x0012B9FF File Offset: 0x00129FFF
		public KeyTimeType Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x04001F2A RID: 7978
		private object _value;

		// Token: 0x04001F2B RID: 7979
		private KeyTimeType _type;
	}
}
