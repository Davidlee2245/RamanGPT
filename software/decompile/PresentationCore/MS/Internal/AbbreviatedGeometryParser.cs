using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x02000122 RID: 290
	internal sealed class AbbreviatedGeometryParser
	{
		// Token: 0x06000EC5 RID: 3781 RVA: 0x000AB178 File Offset: 0x000A9778
		private void ThrowBadToken()
		{
			throw new FormatException(SR.Get("Parser_UnexpectedToken", new object[]
			{
				this._pathString,
				this._curIndex - 1
			}));
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x000AB1A8 File Offset: 0x000A97A8
		private bool More()
		{
			return this._curIndex < this._pathLength;
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x000AB1B8 File Offset: 0x000A97B8
		private bool SkipWhiteSpace(bool allowComma)
		{
			bool result = false;
			while (this.More())
			{
				char c = this._pathString[this._curIndex];
				switch (c)
				{
				case '\t':
				case '\n':
				case '\r':
					break;
				case '\v':
				case '\f':
					goto IL_4F;
				default:
					if (c != ' ')
					{
						if (c != ',')
						{
							goto IL_4F;
						}
						if (allowComma)
						{
							result = true;
							allowComma = false;
						}
						else
						{
							this.ThrowBadToken();
						}
					}
					break;
				}
				IL_63:
				this._curIndex++;
				continue;
				IL_4F:
				if ((c > ' ' && c <= 'z') || !char.IsWhiteSpace(c))
				{
					return result;
				}
				goto IL_63;
			}
			return result;
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x000AB240 File Offset: 0x000A9840
		private bool ReadToken()
		{
			this.SkipWhiteSpace(false);
			if (this.More())
			{
				string pathString = this._pathString;
				int curIndex = this._curIndex;
				this._curIndex = curIndex + 1;
				this._token = pathString[curIndex];
				return true;
			}
			return false;
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x000AB284 File Offset: 0x000A9884
		private bool IsNumber(bool allowComma)
		{
			bool flag = this.SkipWhiteSpace(allowComma);
			if (this.More())
			{
				this._token = this._pathString[this._curIndex];
				if (this._token == '.' || this._token == '-' || this._token == '+' || (this._token >= '0' && this._token <= '9') || this._token == 'I' || this._token == 'N')
				{
					return true;
				}
			}
			if (flag)
			{
				this.ThrowBadToken();
			}
			return false;
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x000AB30C File Offset: 0x000A990C
		private void SkipDigits(bool signAllowed)
		{
			if (signAllowed && this.More() && (this._pathString[this._curIndex] == '-' || this._pathString[this._curIndex] == '+'))
			{
				this._curIndex++;
			}
			while (this.More() && this._pathString[this._curIndex] >= '0' && this._pathString[this._curIndex] <= '9')
			{
				this._curIndex++;
			}
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x000AB3A0 File Offset: 0x000A99A0
		private double ReadNumber(bool allowComma)
		{
			if (!this.IsNumber(allowComma))
			{
				this.ThrowBadToken();
			}
			bool flag = true;
			int i = this._curIndex;
			if (this.More() && (this._pathString[this._curIndex] == '-' || this._pathString[this._curIndex] == '+'))
			{
				this._curIndex++;
			}
			if (this.More() && this._pathString[this._curIndex] == 'I')
			{
				this._curIndex = Math.Min(this._curIndex + 8, this._pathLength);
				flag = false;
			}
			else if (this.More() && this._pathString[this._curIndex] == 'N')
			{
				this._curIndex = Math.Min(this._curIndex + 3, this._pathLength);
				flag = false;
			}
			else
			{
				this.SkipDigits(false);
				if (this.More() && this._pathString[this._curIndex] == '.')
				{
					flag = false;
					this._curIndex++;
					this.SkipDigits(false);
				}
				if (this.More() && (this._pathString[this._curIndex] == 'E' || this._pathString[this._curIndex] == 'e'))
				{
					flag = false;
					this._curIndex++;
					this.SkipDigits(true);
				}
			}
			if (flag && this._curIndex <= i + 8)
			{
				int num = 1;
				if (this._pathString[i] == '+')
				{
					i++;
				}
				else if (this._pathString[i] == '-')
				{
					i++;
					num = -1;
				}
				int num2 = 0;
				while (i < this._curIndex)
				{
					num2 = num2 * 10 + (int)(this._pathString[i] - '0');
					i++;
				}
				return (double)(num2 * num);
			}
			string value = this._pathString.Substring(i, this._curIndex - i);
			double result;
			try
			{
				result = Convert.ToDouble(value, this._formatProvider);
			}
			catch (FormatException innerException)
			{
				throw new FormatException(SR.Get("Parser_UnexpectedToken", new object[]
				{
					this._pathString,
					i
				}), innerException);
			}
			return result;
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x000AB5D0 File Offset: 0x000A9BD0
		private bool ReadBool()
		{
			this.SkipWhiteSpace(true);
			if (this.More())
			{
				string pathString = this._pathString;
				int curIndex = this._curIndex;
				this._curIndex = curIndex + 1;
				this._token = pathString[curIndex];
				if (this._token == '0')
				{
					return false;
				}
				if (this._token == '1')
				{
					return true;
				}
			}
			this.ThrowBadToken();
			return false;
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x000AB630 File Offset: 0x000A9C30
		private Point ReadPoint(char cmd, bool allowcomma)
		{
			double num = this.ReadNumber(allowcomma);
			double num2 = this.ReadNumber(true);
			if (cmd >= 'a')
			{
				num += this._lastPoint.X;
				num2 += this._lastPoint.Y;
			}
			return new Point(num, num2);
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x000AB678 File Offset: 0x000A9C78
		private Point Reflect()
		{
			return new Point(2.0 * this._lastPoint.X - this._secondLastPoint.X, 2.0 * this._lastPoint.Y - this._secondLastPoint.Y);
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x000AB6CC File Offset: 0x000A9CCC
		private void EnsureFigure()
		{
			if (!this._figureStarted)
			{
				this._context.BeginFigure(this._lastStart, true, false);
				this._figureStarted = true;
			}
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x000AB6F0 File Offset: 0x000A9CF0
		internal void ParseToGeometryContext(StreamGeometryContext context, string pathString, int startIndex)
		{
			this._formatProvider = CultureInfo.InvariantCulture;
			this._context = context;
			this._pathString = pathString;
			this._pathLength = pathString.Length;
			this._curIndex = startIndex;
			this._secondLastPoint = new Point(0.0, 0.0);
			this._lastPoint = new Point(0.0, 0.0);
			this._lastStart = new Point(0.0, 0.0);
			this._figureStarted = false;
			bool flag = true;
			char c = ' ';
			while (this.ReadToken())
			{
				char token = this._token;
				if (flag)
				{
					if (token != 'M' && token != 'm')
					{
						this.ThrowBadToken();
					}
					flag = false;
				}
				if (token <= 'Z')
				{
					if (token <= 'C')
					{
						if (token == 'A')
						{
							goto IL_3AF;
						}
						if (token != 'C')
						{
							goto IL_444;
						}
						goto IL_2AF;
					}
					else
					{
						if (token == 'H')
						{
							goto IL_1DE;
						}
						switch (token)
						{
						case 'L':
						case 'V':
							goto IL_1DE;
						case 'M':
							break;
						case 'N':
						case 'O':
						case 'P':
						case 'R':
						case 'U':
							goto IL_444;
						case 'Q':
						case 'T':
							goto IL_32F;
						case 'S':
							goto IL_2AF;
						default:
							if (token != 'Z')
							{
								goto IL_444;
							}
							goto IL_41F;
						}
					}
				}
				else if (token <= 'c')
				{
					if (token == 'a')
					{
						goto IL_3AF;
					}
					if (token != 'c')
					{
						goto IL_444;
					}
					goto IL_2AF;
				}
				else
				{
					if (token == 'h')
					{
						goto IL_1DE;
					}
					switch (token)
					{
					case 'l':
					case 'v':
						goto IL_1DE;
					case 'm':
						break;
					case 'n':
					case 'o':
					case 'p':
					case 'r':
					case 'u':
						goto IL_444;
					case 'q':
					case 't':
						goto IL_32F;
					case 's':
						goto IL_2AF;
					default:
						if (token != 'z')
						{
							goto IL_444;
						}
						goto IL_41F;
					}
				}
				this._lastPoint = this.ReadPoint(token, false);
				context.BeginFigure(this._lastPoint, true, false);
				this._figureStarted = true;
				this._lastStart = this._lastPoint;
				c = 'M';
				while (this.IsNumber(true))
				{
					this._lastPoint = this.ReadPoint(token, false);
					context.LineTo(this._lastPoint, true, false);
					c = 'L';
				}
				continue;
				IL_1DE:
				this.EnsureFigure();
				do
				{
					if (token <= 'V')
					{
						if (token != 'H')
						{
							if (token != 'L')
							{
								if (token == 'V')
								{
									this._lastPoint.Y = this.ReadNumber(false);
								}
							}
							else
							{
								this._lastPoint = this.ReadPoint(token, false);
							}
						}
						else
						{
							this._lastPoint.X = this.ReadNumber(false);
						}
					}
					else if (token != 'h')
					{
						if (token != 'l')
						{
							if (token == 'v')
							{
								this._lastPoint.Y = this._lastPoint.Y + this.ReadNumber(false);
							}
						}
						else
						{
							this._lastPoint = this.ReadPoint(token, false);
						}
					}
					else
					{
						this._lastPoint.X = this._lastPoint.X + this.ReadNumber(false);
					}
					context.LineTo(this._lastPoint, true, false);
				}
				while (this.IsNumber(true));
				c = 'L';
				continue;
				IL_2AF:
				this.EnsureFigure();
				do
				{
					Point point;
					if (token == 's' || token == 'S')
					{
						if (c == 'C')
						{
							point = this.Reflect();
						}
						else
						{
							point = this._lastPoint;
						}
						this._secondLastPoint = this.ReadPoint(token, false);
					}
					else
					{
						point = this.ReadPoint(token, false);
						this._secondLastPoint = this.ReadPoint(token, true);
					}
					this._lastPoint = this.ReadPoint(token, true);
					context.BezierTo(point, this._secondLastPoint, this._lastPoint, true, false);
					c = 'C';
				}
				while (this.IsNumber(true));
				continue;
				IL_32F:
				this.EnsureFigure();
				do
				{
					if (token == 't' || token == 'T')
					{
						if (c == 'Q')
						{
							this._secondLastPoint = this.Reflect();
						}
						else
						{
							this._secondLastPoint = this._lastPoint;
						}
						this._lastPoint = this.ReadPoint(token, false);
					}
					else
					{
						this._secondLastPoint = this.ReadPoint(token, false);
						this._lastPoint = this.ReadPoint(token, true);
					}
					context.QuadraticBezierTo(this._secondLastPoint, this._lastPoint, true, false);
					c = 'Q';
				}
				while (this.IsNumber(true));
				continue;
				IL_3AF:
				this.EnsureFigure();
				do
				{
					double width = this.ReadNumber(false);
					double height = this.ReadNumber(true);
					double rotationAngle = this.ReadNumber(true);
					bool isLargeArc = this.ReadBool();
					bool flag2 = this.ReadBool();
					this._lastPoint = this.ReadPoint(token, true);
					context.ArcTo(this._lastPoint, new Size(width, height), rotationAngle, isLargeArc, flag2 ? SweepDirection.Clockwise : SweepDirection.Counterclockwise, true, false);
				}
				while (this.IsNumber(true));
				c = 'A';
				continue;
				IL_41F:
				this.EnsureFigure();
				context.SetClosedState(true);
				this._figureStarted = false;
				c = 'Z';
				this._lastPoint = this._lastStart;
				continue;
				IL_444:
				this.ThrowBadToken();
			}
		}

		// Token: 0x04000B16 RID: 2838
		private const bool AllowSign = true;

		// Token: 0x04000B17 RID: 2839
		private const bool AllowComma = true;

		// Token: 0x04000B18 RID: 2840
		private const bool IsFilled = true;

		// Token: 0x04000B19 RID: 2841
		private const bool IsClosed = true;

		// Token: 0x04000B1A RID: 2842
		private const bool IsStroked = true;

		// Token: 0x04000B1B RID: 2843
		private const bool IsSmoothJoin = true;

		// Token: 0x04000B1C RID: 2844
		private IFormatProvider _formatProvider;

		// Token: 0x04000B1D RID: 2845
		private string _pathString;

		// Token: 0x04000B1E RID: 2846
		private int _pathLength;

		// Token: 0x04000B1F RID: 2847
		private int _curIndex;

		// Token: 0x04000B20 RID: 2848
		private bool _figureStarted;

		// Token: 0x04000B21 RID: 2849
		private Point _lastStart;

		// Token: 0x04000B22 RID: 2850
		private Point _lastPoint;

		// Token: 0x04000B23 RID: 2851
		private Point _secondLastPoint;

		// Token: 0x04000B24 RID: 2852
		private char _token;

		// Token: 0x04000B25 RID: 2853
		private StreamGeometryContext _context;
	}
}
