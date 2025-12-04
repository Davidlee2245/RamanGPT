using System;
using System.ComponentModel;
using System.Windows.Converters;
using System.Windows.Markup;
using System.Windows.Media;
using MS.Internal;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x0200015F RID: 351
	[ValueSerializer(typeof(RectValueSerializer))]
	[TypeConverter(typeof(RectConverter))]
	[Serializable]
	public struct Rect : IFormattable
	{
		// Token: 0x06000D28 RID: 3368 RVA: 0x00051118 File Offset: 0x0004F718
		public static bool operator ==(Rect rect1, Rect rect2)
		{
			return rect1.X == rect2.X && rect1.Y == rect2.Y && rect1.Width == rect2.Width && rect1.Height == rect2.Height;
		}

		// Token: 0x06000D29 RID: 3369 RVA: 0x00051167 File Offset: 0x0004F767
		public static bool operator !=(Rect rect1, Rect rect2)
		{
			return !(rect1 == rect2);
		}

		// Token: 0x06000D2A RID: 3370 RVA: 0x00051174 File Offset: 0x0004F774
		public static bool Equals(Rect rect1, Rect rect2)
		{
			if (rect1.IsEmpty)
			{
				return rect2.IsEmpty;
			}
			return rect1.X.Equals(rect2.X) && rect1.Y.Equals(rect2.Y) && rect1.Width.Equals(rect2.Width) && rect1.Height.Equals(rect2.Height);
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x000511F4 File Offset: 0x0004F7F4
		public override bool Equals(object o)
		{
			if (o == null || !(o is Rect))
			{
				return false;
			}
			Rect rect = (Rect)o;
			return Rect.Equals(this, rect);
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x00051221 File Offset: 0x0004F821
		public bool Equals(Rect value)
		{
			return Rect.Equals(this, value);
		}

		// Token: 0x06000D2D RID: 3373 RVA: 0x00051230 File Offset: 0x0004F830
		public override int GetHashCode()
		{
			if (this.IsEmpty)
			{
				return 0;
			}
			return this.X.GetHashCode() ^ this.Y.GetHashCode() ^ this.Width.GetHashCode() ^ this.Height.GetHashCode();
		}

		// Token: 0x06000D2E RID: 3374 RVA: 0x00051284 File Offset: 0x0004F884
		public static Rect Parse(string source)
		{
			IFormatProvider invariantEnglishUS = TypeConverterHelper.InvariantEnglishUS;
			TokenizerHelper tokenizerHelper = new TokenizerHelper(source, invariantEnglishUS);
			string text = tokenizerHelper.NextTokenRequired();
			Rect empty;
			if (text == "Empty")
			{
				empty = Rect.Empty;
			}
			else
			{
				empty = new Rect(Convert.ToDouble(text, invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS), Convert.ToDouble(tokenizerHelper.NextTokenRequired(), invariantEnglishUS));
			}
			tokenizerHelper.LastTokenRequired();
			return empty;
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x000512F4 File Offset: 0x0004F8F4
		public override string ToString()
		{
			return this.ConvertToString(null, null);
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x000512FE File Offset: 0x0004F8FE
		public string ToString(IFormatProvider provider)
		{
			return this.ConvertToString(null, provider);
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x00051308 File Offset: 0x0004F908
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			return this.ConvertToString(format, provider);
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00051314 File Offset: 0x0004F914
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
				"}"
			}), new object[]
			{
				numericListSeparator,
				this._x,
				this._y,
				this._width,
				this._height
			});
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x000513C8 File Offset: 0x0004F9C8
		public Rect(Point location, Size size)
		{
			if (size.IsEmpty)
			{
				this = Rect.s_empty;
				return;
			}
			this._x = location._x;
			this._y = location._y;
			this._width = size._width;
			this._height = size._height;
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x0005141C File Offset: 0x0004FA1C
		public Rect(double x, double y, double width, double height)
		{
			if (width < 0.0 || height < 0.0)
			{
				throw new ArgumentException(SR.Get("Size_WidthAndHeightCannotBeNegative"));
			}
			this._x = x;
			this._y = y;
			this._width = width;
			this._height = height;
		}

		// Token: 0x06000D35 RID: 3381 RVA: 0x00051470 File Offset: 0x0004FA70
		public Rect(Point point1, Point point2)
		{
			this._x = Math.Min(point1._x, point2._x);
			this._y = Math.Min(point1._y, point2._y);
			this._width = Math.Max(Math.Max(point1._x, point2._x) - this._x, 0.0);
			this._height = Math.Max(Math.Max(point1._y, point2._y) - this._y, 0.0);
		}

		// Token: 0x06000D36 RID: 3382 RVA: 0x00051503 File Offset: 0x0004FB03
		public Rect(Point point, Vector vector)
		{
			this = new Rect(point, point + vector);
		}

		// Token: 0x06000D37 RID: 3383 RVA: 0x00051514 File Offset: 0x0004FB14
		public Rect(Size size)
		{
			if (size.IsEmpty)
			{
				this = Rect.s_empty;
				return;
			}
			this._x = (this._y = 0.0);
			this._width = size.Width;
			this._height = size.Height;
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000D38 RID: 3384 RVA: 0x00051568 File Offset: 0x0004FB68
		public static Rect Empty
		{
			get
			{
				return Rect.s_empty;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x0005156F File Offset: 0x0004FB6F
		public bool IsEmpty
		{
			get
			{
				return this._width < 0.0;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000D3A RID: 3386 RVA: 0x00051582 File Offset: 0x0004FB82
		// (set) Token: 0x06000D3B RID: 3387 RVA: 0x00051595 File Offset: 0x0004FB95
		public Point Location
		{
			get
			{
				return new Point(this._x, this._y);
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Rect_CannotModifyEmptyRect"));
				}
				this._x = value._x;
				this._y = value._y;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000D3C RID: 3388 RVA: 0x000515C7 File Offset: 0x0004FBC7
		// (set) Token: 0x06000D3D RID: 3389 RVA: 0x000515E8 File Offset: 0x0004FBE8
		public Size Size
		{
			get
			{
				if (this.IsEmpty)
				{
					return Size.Empty;
				}
				return new Size(this._width, this._height);
			}
			set
			{
				if (value.IsEmpty)
				{
					this = Rect.s_empty;
					return;
				}
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Rect_CannotModifyEmptyRect"));
				}
				this._width = value._width;
				this._height = value._height;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000D3E RID: 3390 RVA: 0x0005163A File Offset: 0x0004FC3A
		// (set) Token: 0x06000D3F RID: 3391 RVA: 0x00051642 File Offset: 0x0004FC42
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
					throw new InvalidOperationException(SR.Get("Rect_CannotModifyEmptyRect"));
				}
				this._x = value;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x00051663 File Offset: 0x0004FC63
		// (set) Token: 0x06000D41 RID: 3393 RVA: 0x0005166B File Offset: 0x0004FC6B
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
					throw new InvalidOperationException(SR.Get("Rect_CannotModifyEmptyRect"));
				}
				this._y = value;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0005168C File Offset: 0x0004FC8C
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x00051694 File Offset: 0x0004FC94
		public double Width
		{
			get
			{
				return this._width;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Rect_CannotModifyEmptyRect"));
				}
				if (value < 0.0)
				{
					throw new ArgumentException(SR.Get("Size_WidthCannotBeNegative"));
				}
				this._width = value;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x000516D1 File Offset: 0x0004FCD1
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x000516D9 File Offset: 0x0004FCD9
		public double Height
		{
			get
			{
				return this._height;
			}
			set
			{
				if (this.IsEmpty)
				{
					throw new InvalidOperationException(SR.Get("Rect_CannotModifyEmptyRect"));
				}
				if (value < 0.0)
				{
					throw new ArgumentException(SR.Get("Size_HeightCannotBeNegative"));
				}
				this._height = value;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x0005163A File Offset: 0x0004FC3A
		public double Left
		{
			get
			{
				return this._x;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x00051663 File Offset: 0x0004FC63
		public double Top
		{
			get
			{
				return this._y;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00051716 File Offset: 0x0004FD16
		public double Right
		{
			get
			{
				if (this.IsEmpty)
				{
					return double.NegativeInfinity;
				}
				return this._x + this._width;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x00051737 File Offset: 0x0004FD37
		public double Bottom
		{
			get
			{
				if (this.IsEmpty)
				{
					return double.NegativeInfinity;
				}
				return this._y + this._height;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x00051758 File Offset: 0x0004FD58
		public Point TopLeft
		{
			get
			{
				return new Point(this.Left, this.Top);
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000D4B RID: 3403 RVA: 0x0005176B File Offset: 0x0004FD6B
		public Point TopRight
		{
			get
			{
				return new Point(this.Right, this.Top);
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0005177E File Offset: 0x0004FD7E
		public Point BottomLeft
		{
			get
			{
				return new Point(this.Left, this.Bottom);
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x00051791 File Offset: 0x0004FD91
		public Point BottomRight
		{
			get
			{
				return new Point(this.Right, this.Bottom);
			}
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x000517A4 File Offset: 0x0004FDA4
		public bool Contains(Point point)
		{
			return this.Contains(point._x, point._y);
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x000517B8 File Offset: 0x0004FDB8
		public bool Contains(double x, double y)
		{
			return !this.IsEmpty && this.ContainsInternal(x, y);
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x000517CC File Offset: 0x0004FDCC
		public bool Contains(Rect rect)
		{
			return !this.IsEmpty && !rect.IsEmpty && (this._x <= rect._x && this._y <= rect._y && this._x + this._width >= rect._x + rect._width) && this._y + this._height >= rect._y + rect._height;
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x00051848 File Offset: 0x0004FE48
		public bool IntersectsWith(Rect rect)
		{
			return !this.IsEmpty && !rect.IsEmpty && (rect.Left <= this.Right && rect.Right >= this.Left && rect.Top <= this.Bottom) && rect.Bottom >= this.Top;
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x000518AC File Offset: 0x0004FEAC
		public void Intersect(Rect rect)
		{
			if (!this.IntersectsWith(rect))
			{
				this = Rect.Empty;
				return;
			}
			double num = Math.Max(this.Left, rect.Left);
			double num2 = Math.Max(this.Top, rect.Top);
			this._width = Math.Max(Math.Min(this.Right, rect.Right) - num, 0.0);
			this._height = Math.Max(Math.Min(this.Bottom, rect.Bottom) - num2, 0.0);
			this._x = num;
			this._y = num2;
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x00051952 File Offset: 0x0004FF52
		public static Rect Intersect(Rect rect1, Rect rect2)
		{
			rect1.Intersect(rect2);
			return rect1;
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x00051960 File Offset: 0x0004FF60
		public void Union(Rect rect)
		{
			if (this.IsEmpty)
			{
				this = rect;
				return;
			}
			if (!rect.IsEmpty)
			{
				double num = Math.Min(this.Left, rect.Left);
				double num2 = Math.Min(this.Top, rect.Top);
				if (rect.Width == double.PositiveInfinity || this.Width == double.PositiveInfinity)
				{
					this._width = double.PositiveInfinity;
				}
				else
				{
					double num3 = Math.Max(this.Right, rect.Right);
					this._width = Math.Max(num3 - num, 0.0);
				}
				if (rect.Height == double.PositiveInfinity || this.Height == double.PositiveInfinity)
				{
					this._height = double.PositiveInfinity;
				}
				else
				{
					double num4 = Math.Max(this.Bottom, rect.Bottom);
					this._height = Math.Max(num4 - num2, 0.0);
				}
				this._x = num;
				this._y = num2;
			}
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x00051A79 File Offset: 0x00050079
		public static Rect Union(Rect rect1, Rect rect2)
		{
			rect1.Union(rect2);
			return rect1;
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x00051A84 File Offset: 0x00050084
		public void Union(Point point)
		{
			this.Union(new Rect(point, point));
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x00051A93 File Offset: 0x00050093
		public static Rect Union(Rect rect, Point point)
		{
			rect.Union(new Rect(point, point));
			return rect;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x00051AA4 File Offset: 0x000500A4
		public void Offset(Vector offsetVector)
		{
			if (this.IsEmpty)
			{
				throw new InvalidOperationException(SR.Get("Rect_CannotCallMethod"));
			}
			this._x += offsetVector._x;
			this._y += offsetVector._y;
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x00051AE4 File Offset: 0x000500E4
		public void Offset(double offsetX, double offsetY)
		{
			if (this.IsEmpty)
			{
				throw new InvalidOperationException(SR.Get("Rect_CannotCallMethod"));
			}
			this._x += offsetX;
			this._y += offsetY;
		}

		// Token: 0x06000D5A RID: 3418 RVA: 0x00051B1A File Offset: 0x0005011A
		public static Rect Offset(Rect rect, Vector offsetVector)
		{
			rect.Offset(offsetVector.X, offsetVector.Y);
			return rect;
		}

		// Token: 0x06000D5B RID: 3419 RVA: 0x00051B32 File Offset: 0x00050132
		public static Rect Offset(Rect rect, double offsetX, double offsetY)
		{
			rect.Offset(offsetX, offsetY);
			return rect;
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x00051B3E File Offset: 0x0005013E
		public void Inflate(Size size)
		{
			this.Inflate(size._width, size._height);
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x00051B54 File Offset: 0x00050154
		public void Inflate(double width, double height)
		{
			if (this.IsEmpty)
			{
				throw new InvalidOperationException(SR.Get("Rect_CannotCallMethod"));
			}
			this._x -= width;
			this._y -= height;
			this._width += width;
			this._width += width;
			this._height += height;
			this._height += height;
			if (this._width < 0.0 || this._height < 0.0)
			{
				this = Rect.s_empty;
			}
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x00051BFA File Offset: 0x000501FA
		public static Rect Inflate(Rect rect, Size size)
		{
			rect.Inflate(size._width, size._height);
			return rect;
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x00051C10 File Offset: 0x00050210
		public static Rect Inflate(Rect rect, double width, double height)
		{
			rect.Inflate(width, height);
			return rect;
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x00051C1C File Offset: 0x0005021C
		public static Rect Transform(Rect rect, Matrix matrix)
		{
			MatrixUtil.TransformRect(ref rect, ref matrix);
			return rect;
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00051C28 File Offset: 0x00050228
		public void Transform(Matrix matrix)
		{
			MatrixUtil.TransformRect(ref this, ref matrix);
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x00051C34 File Offset: 0x00050234
		public void Scale(double scaleX, double scaleY)
		{
			if (this.IsEmpty)
			{
				return;
			}
			this._x *= scaleX;
			this._y *= scaleY;
			this._width *= scaleX;
			this._height *= scaleY;
			if (scaleX < 0.0)
			{
				this._x += this._width;
				this._width *= -1.0;
			}
			if (scaleY < 0.0)
			{
				this._y += this._height;
				this._height *= -1.0;
			}
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00051CEC File Offset: 0x000502EC
		private bool ContainsInternal(double x, double y)
		{
			return x >= this._x && x - this._width <= this._x && y >= this._y && y - this._height <= this._y;
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x00051D28 File Offset: 0x00050328
		private static Rect CreateEmptyRect()
		{
			return new Rect
			{
				_x = double.PositiveInfinity,
				_y = double.PositiveInfinity,
				_width = double.NegativeInfinity,
				_height = double.NegativeInfinity
			};
		}

		// Token: 0x040011EC RID: 4588
		internal double _x;

		// Token: 0x040011ED RID: 4589
		internal double _y;

		// Token: 0x040011EE RID: 4590
		internal double _width;

		// Token: 0x040011EF RID: 4591
		internal double _height;

		// Token: 0x040011F0 RID: 4592
		private static readonly Rect s_empty = Rect.CreateEmptyRect();
	}
}
