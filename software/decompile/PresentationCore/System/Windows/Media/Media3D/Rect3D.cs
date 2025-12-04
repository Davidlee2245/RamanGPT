using System;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Media.Media3D.Converters;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020001C4 RID: 452
	[TypeConverter(typeof(Rect3DConverter))]
	[ValueSerializer(typeof(Rect3DValueSerializer))]
	[Serializable]
	public struct Rect3D : IFormattable
	{
		// Token: 0x06001527 RID: 5415 RVA: 0x000C1324 File Offset: 0x000BF924
		public Rect3D(Point3D location, Size3D size)
		{
			if (size.IsEmpty)
			{
				this = Rect3D.s_empty;
				return;
			}
			this._x = location._x;
			this._y = location._y;
			this._z = location._z;
			this._sizeX = size._x;
			this._sizeY = size._y;
			this._sizeZ = size._z;
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x000C1390 File Offset: 0x000BF990
		public Rect3D(double x, double y, double z, double sizeX, double sizeY, double sizeZ)
		{
			if (sizeX < 0.0 || sizeY < 0.0 || sizeZ < 0.0)
			{
				throw new ArgumentException(SR.Get("Size3D_DimensionCannotBeNegative"));
			}
			this._x = x;
			this._y = y;
			this._z = z;
			this._sizeX = sizeX;
			this._sizeY = sizeY;
			this._sizeZ = sizeZ;
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x000C1404 File Offset: 0x000BFA04
		internal Rect3D(Point3D point1, Point3D point2)
		{
			this._x = Math.Min(point1._x, point2._x);
			this._y = Math.Min(point1._y, point2._y);
			this._z = Math.Min(point1._z, point2._z);
			this._sizeX = Math.Max(point1._x, point2._x) - this._x;
			this._sizeY = Math.Max(point1._y, point2._y) - this._y;
			this._sizeZ = Math.Max(point1._z, point2._z) - this._z;
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x000C14B0 File Offset: 0x000BFAB0
		internal Rect3D(Point3D point, Vector3D vector)
		{
			this = new Rect3D(point, point + vector);
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x0600152B RID: 5419 RVA: 0x000C14C0 File Offset: 0x000BFAC0
		public static Rect3D Empty
		{
			get
			{
				return Rect3D.s_empty;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600152C RID: 5420 RVA: 0x000C14C7 File Offset: 0x000BFAC7
		public bool IsEmpty
		{
			get
			{
				return this._sizeX < 0.0;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600152D RID: 5421 RVA: 0x000C14DA File Offset: 0x000BFADA
		// (set) Token: 0x0600152E RID: 5422 RVA: 0x000C14F3 File Offset: 0x000BFAF3
		public Point3D Location
		{
			get
			{
				return new Point3D(this._x, this._y, this._z);
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Rect3D_CannotModifyEmptyRect"));
				}
				this._x = value._x;
				this._y = value._y;
				this._z = value._z;
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x0600152F RID: 5423 RVA: 0x000C1531 File Offset: 0x000BFB31
		// (set) Token: 0x06001530 RID: 5424 RVA: 0x000C1558 File Offset: 0x000BFB58
		public Size3D Size
		{
			get
			{
				if (this.IsEmpty)
				{
					return Size3D.Empty;
				}
				return new Size3D(this._sizeX, this._sizeY, this._sizeZ);
			}
			set
			{
				if (value.IsEmpty)
				{
					this = Rect3D.s_empty;
					return;
				}
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Rect3D_CannotModifyEmptyRect"));
				}
				this._sizeX = value._x;
				this._sizeY = value._y;
				this._sizeZ = value._z;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06001531 RID: 5425 RVA: 0x000C15B6 File Offset: 0x000BFBB6
		// (set) Token: 0x06001532 RID: 5426 RVA: 0x000C15BE File Offset: 0x000BFBBE
		public double SizeX
		{
			get
			{
				return this._sizeX;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Rect3D_CannotModifyEmptyRect"));
				}
				if (value < 0.0)
				{
					throw new ArgumentException(SR.Get("Size3D_DimensionCannotBeNegative"));
				}
				this._sizeX = value;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06001533 RID: 5427 RVA: 0x000C15FB File Offset: 0x000BFBFB
		// (set) Token: 0x06001534 RID: 5428 RVA: 0x000C1603 File Offset: 0x000BFC03
		public double SizeY
		{
			get
			{
				return this._sizeY;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Rect3D_CannotModifyEmptyRect"));
				}
				if (value < 0.0)
				{
					throw new ArgumentException(SR.Get("Size3D_DimensionCannotBeNegative"));
				}
				this._sizeY = value;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06001535 RID: 5429 RVA: 0x000C1640 File Offset: 0x000BFC40
		// (set) Token: 0x06001536 RID: 5430 RVA: 0x000C1648 File Offset: 0x000BFC48
		public double SizeZ
		{
			get
			{
				return this._sizeZ;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Rect3D_CannotModifyEmptyRect"));
				}
				if (value < 0.0)
				{
					throw new ArgumentException(SR.Get("Size3D_DimensionCannotBeNegative"));
				}
				this._sizeZ = value;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06001537 RID: 5431 RVA: 0x000C1685 File Offset: 0x000BFC85
		// (set) Token: 0x06001538 RID: 5432 RVA: 0x000C168D File Offset: 0x000BFC8D
		public double X
		{
			get
			{
				return this._x;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Rect3D_CannotModifyEmptyRect"));
				}
				this._x = value;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06001539 RID: 5433 RVA: 0x000C16AE File Offset: 0x000BFCAE
		// (set) Token: 0x0600153A RID: 5434 RVA: 0x000C16B6 File Offset: 0x000BFCB6
		public double Y
		{
			get
			{
				return this._y;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Rect3D_CannotModifyEmptyRect"));
				}
				this._y = value;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x0600153B RID: 5435 RVA: 0x000C16D7 File Offset: 0x000BFCD7
		// (set) Token: 0x0600153C RID: 5436 RVA: 0x000C16DF File Offset: 0x000BFCDF
		public double Z
		{
			get
			{
				return this._z;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Rect3D_CannotModifyEmptyRect"));
				}
				this._z = value;
			}
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x000C1700 File Offset: 0x000BFD00
		public bool Contains(Point3D point)
		{
			return this.Contains(point._x, point._y, point._z);
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x000C171A File Offset: 0x000BFD1A
		public bool Contains(double x, double y, double z)
		{
			return !this.IsEmpty && this.ContainsInternal(x, y, z);
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x000C1730 File Offset: 0x000BFD30
		public bool Contains(Rect3D rect)
		{
			return !this.IsEmpty && !rect.IsEmpty && (this._x <= rect._x && this._y <= rect._y && this._z <= rect._z && this._x + this._sizeX >= rect._x + rect._sizeX && this._y + this._sizeY >= rect._y + rect._sizeY) && this._z + this._sizeZ >= rect._z + rect._sizeZ;
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x000C17D4 File Offset: 0x000BFDD4
		public bool IntersectsWith(Rect3D rect)
		{
			return !this.IsEmpty && !rect.IsEmpty && (rect._x <= this._x + this._sizeX && rect._x + rect._sizeX >= this._x && rect._y <= this._y + this._sizeY && rect._y + rect._sizeY >= this._y && rect._z <= this._z + this._sizeZ) && rect._z + rect._sizeZ >= this._z;
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x000C1878 File Offset: 0x000BFE78
		public void Intersect(Rect3D rect)
		{
			if (this.IsEmpty || rect.IsEmpty || !this.IntersectsWith(rect))
			{
				this = Rect3D.Empty;
				return;
			}
			double num = Math.Max(this._x, rect._x);
			double num2 = Math.Max(this._y, rect._y);
			double num3 = Math.Max(this._z, rect._z);
			this._sizeX = Math.Min(this._x + this._sizeX, rect._x + rect._sizeX) - num;
			this._sizeY = Math.Min(this._y + this._sizeY, rect._y + rect._sizeY) - num2;
			this._sizeZ = Math.Min(this._z + this._sizeZ, rect._z + rect._sizeZ) - num3;
			this._x = num;
			this._y = num2;
			this._z = num3;
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x000C196B File Offset: 0x000BFF6B
		public static Rect3D Intersect(Rect3D rect1, Rect3D rect2)
		{
			rect1.Intersect(rect2);
			return rect1;
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x000C1978 File Offset: 0x000BFF78
		public void Union(Rect3D rect)
		{
			if (this.IsEmpty)
			{
				this = rect;
				return;
			}
			if (!rect.IsEmpty)
			{
				double num = Math.Min(this._x, rect._x);
				double num2 = Math.Min(this._y, rect._y);
				double num3 = Math.Min(this._z, rect._z);
				this._sizeX = Math.Max(this._x + this._sizeX, rect._x + rect._sizeX) - num;
				this._sizeY = Math.Max(this._y + this._sizeY, rect._y + rect._sizeY) - num2;
				this._sizeZ = Math.Max(this._z + this._sizeZ, rect._z + rect._sizeZ) - num3;
				this._x = num;
				this._y = num2;
				this._z = num3;
			}
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x000C1A61 File Offset: 0x000C0061
		public static Rect3D Union(Rect3D rect1, Rect3D rect2)
		{
			rect1.Union(rect2);
			return rect1;
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x000C1A6C File Offset: 0x000C006C
		public void Union(Point3D point)
		{
			this.Union(new Rect3D(point, point));
		}

		// Token: 0x06001546 RID: 5446 RVA: 0x000C1A7B File Offset: 0x000C007B
		public static Rect3D Union(Rect3D rect, Point3D point)
		{
			rect.Union(new Rect3D(point, point));
			return rect;
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x000C1A8C File Offset: 0x000C008C
		public void Offset(Vector3D offsetVector)
		{
			this.Offset(offsetVector._x, offsetVector._y, offsetVector._z);
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x000C1AA8 File Offset: 0x000C00A8
		public void Offset(double offsetX, double offsetY, double offsetZ)
		{
			if (this.IsEmpty)
			{
				throw new InvalidOperationException(SR.Get("Rect3D_CannotCallMethod"));
			}
			this._x += offsetX;
			this._y += offsetY;
			this._z += offsetZ;
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x000C1AF7 File Offset: 0x000C00F7
		public static Rect3D Offset(Rect3D rect, Vector3D offsetVector)
		{
			rect.Offset(offsetVector._x, offsetVector._y, offsetVector._z);
			return rect;
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x000C1B13 File Offset: 0x000C0113
		public static Rect3D Offset(Rect3D rect, double offsetX, double offsetY, double offsetZ)
		{
			rect.Offset(offsetX, offsetY, offsetZ);
			return rect;
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x000C1B20 File Offset: 0x000C0120
		private bool ContainsInternal(double x, double y, double z)
		{
			return x >= this._x && x <= this._x + this._sizeX && y >= this._y && y <= this._y + this._sizeY && z >= this._z && z <= this._z + this._sizeZ;
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x000C1B80 File Offset: 0x000C0180
		private static Rect3D CreateEmptyRect3D()
		{
			return new Rect3D
			{
				_x = double.PositiveInfinity,
				_y = double.PositiveInfinity,
				_z = double.PositiveInfinity,
				_sizeX = double.NegativeInfinity,
				_sizeY = double.NegativeInfinity,
				_sizeZ = double.NegativeInfinity
			};
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x000C1BF8 File Offset: 0x000C01F8
		private static Rect3D CreateInfiniteRect3D()
		{
			return new Rect3D
			{
				_x = -3.4028234663852886E+38,
				_y = -3.4028234663852886E+38,
				_z = -3.4028234663852886E+38,
				_sizeX = 6.805646932770577E+38,
				_sizeY = 6.805646932770577E+38,
				_sizeZ = 6.805646932770577E+38
			};
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x000C1C70 File Offset: 0x000C0270
		public static bool operator ==(Rect3D rect1, Rect3D rect2)
		{
			return rect1.X == rect2.X && rect1.Y == rect2.Y && rect1.Z == rect2.Z && rect1.SizeX == rect2.SizeX && rect1.SizeY == rect2.SizeY && rect1.SizeZ == rect2.SizeZ;
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x000C1CDF File Offset: 0x000C02DF
		public static bool operator !=(Rect3D rect1, Rect3D rect2)
		{
			return !(rect1 == rect2);
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x000C1CEC File Offset: 0x000C02EC
		public static bool Equals(Rect3D rect1, Rect3D rect2)
		{
			if (rect1.IsEmpty)
			{
				return rect2.IsEmpty;
			}
			return rect1.X.Equals(rect2.X) && rect1.Y.Equals(rect2.Y) && rect1.Z.Equals(rect2.Z) && rect1.SizeX.Equals(rect2.SizeX) && rect1.SizeY.Equals(rect2.SizeY) && rect1.SizeZ.Equals(rect2.SizeZ);
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x000C1D9C File Offset: 0x000C039C
		public override bool Equals(object o)
		{
			if (o == null || !(o is Rect3D))
			{
				return false;
			}
			Rect3D rect = (Rect3D)o;
			return Rect3D.Equals(this, rect);
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x000C1DC9 File Offset: 0x000C03C9
		public bool Equals(Rect3D value)
		{
			return Rect3D.Equals(this, value);
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x000C1DD8 File Offset: 0x000C03D8
		public override int GetHashCode()
		{
			if (this.IsEmpty)
			{
				return 0;
			}
			return this.X.GetHashCode() ^ this.Y.GetHashCode() ^ this.Z.GetHashCode() ^ this.SizeX.GetHashCode() ^ this.SizeY.GetHashCode() ^ this.SizeZ.GetHashCode();
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x000C1E48 File Offset: 0x000C0448
		public static Rect3D Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string text = tokenizerHelper.NextTokenRequired();
			Rect3D empty;
			if (text == "Empty")
			{
				empty = Rect3D.Empty;
			}
			else
			{
				empty = new Rect3D(Convert.ToDouble(text, invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			}
			tokenizerHelper.LastTokenRequired();
			return empty;
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x000C1ED0 File Offset: 0x000C04D0
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x000C1EDA File Offset: 0x000C04DA
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x000C1EE4 File Offset: 0x000C04E4
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x000C1EF0 File Offset: 0x000C04F0
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			if (this.IsEmpty)
			{
				return "Empty";
			}
			char numericListSeparator = TokenizerHelper.GetNumericListSeparator(provider);
			return string.Format(provider, string.Concat(new string[]
			{
				"{1:",
				format,
				"}{0}{2:",
				format,
				"}{0}{3:",
				format,
				"}{0}{4:",
				format,
				"}{0}{5:",
				format,
				"}{0}{6:",
				format,
				"}"
			}), new object[]
			{
				numericListSeparator,
				this._x,
				this._y,
				this._z,
				this._sizeX,
				this._sizeY,
				this._sizeZ
			});
		}

		// Token: 0x04000E12 RID: 3602
		internal static readonly Rect3D Infinite = Rect3D.CreateInfiniteRect3D();

		// Token: 0x04000E13 RID: 3603
		private static readonly Rect3D s_empty = Rect3D.CreateEmptyRect3D();

		// Token: 0x04000E14 RID: 3604
		internal double _x;

		// Token: 0x04000E15 RID: 3605
		internal double _y;

		// Token: 0x04000E16 RID: 3606
		internal double _z;

		// Token: 0x04000E17 RID: 3607
		internal double _sizeX;

		// Token: 0x04000E18 RID: 3608
		internal double _sizeY;

		// Token: 0x04000E19 RID: 3609
		internal double _sizeZ;
	}
}
