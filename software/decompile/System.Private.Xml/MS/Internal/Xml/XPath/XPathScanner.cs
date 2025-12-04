using System;
using System.Globalization;
using System.Xml;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x02000054 RID: 84
	internal sealed class XPathScanner
	{
		// Token: 0x0600024C RID: 588 RVA: 0x00076F3C File Offset: 0x00075B3C
		public XPathScanner(string xpathExpr)
		{
			if (xpathExpr == null)
			{
				throw XPathException.Create(SR.Xp_ExprExpected, string.Empty);
			}
			this._xpathExpr = xpathExpr;
			this.NextChar();
			this.NextLex();
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00076F91 File Offset: 0x00075B91
		public string SourceText
		{
			get
			{
				return this._xpathExpr;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00076F99 File Offset: 0x00075B99
		private char CurrentChar
		{
			get
			{
				return this._currentChar;
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00076FA4 File Offset: 0x00075BA4
		private bool NextChar()
		{
			if (this._xpathExprIndex < this._xpathExpr.Length)
			{
				string xpathExpr = this._xpathExpr;
				int xpathExprIndex = this._xpathExprIndex;
				this._xpathExprIndex = xpathExprIndex + 1;
				this._currentChar = xpathExpr[xpathExprIndex];
				return true;
			}
			this._currentChar = '\0';
			return false;
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000250 RID: 592 RVA: 0x00076FF0 File Offset: 0x00075BF0
		public XPathScanner.LexKind Kind
		{
			get
			{
				return this._kind;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000251 RID: 593 RVA: 0x00076FF8 File Offset: 0x00075BF8
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000252 RID: 594 RVA: 0x00077000 File Offset: 0x00075C00
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000253 RID: 595 RVA: 0x00077008 File Offset: 0x00075C08
		public string StringValue
		{
			get
			{
				return this._stringValue;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000254 RID: 596 RVA: 0x00077010 File Offset: 0x00075C10
		public double NumberValue
		{
			get
			{
				return this._numberValue;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00077018 File Offset: 0x00075C18
		public bool CanBeFunction
		{
			get
			{
				return this._canBeFunction;
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00077020 File Offset: 0x00075C20
		private void SkipSpace()
		{
			while (this._xmlCharType.IsWhiteSpace(this.CurrentChar) && this.NextChar())
			{
			}
		}

		// Token: 0x06000257 RID: 599 RVA: 0x00077040 File Offset: 0x00075C40
		public bool NextLex()
		{
			this.SkipSpace();
			char currentChar = this.CurrentChar;
			if (currentChar <= '@')
			{
				if (currentChar == '\0')
				{
					this._kind = XPathScanner.LexKind.Eof;
					return false;
				}
				switch (currentChar)
				{
				case '!':
					this._kind = XPathScanner.LexKind.Bang;
					this.NextChar();
					if (this.CurrentChar == '=')
					{
						this._kind = XPathScanner.LexKind.Ne;
						this.NextChar();
						return true;
					}
					return true;
				case '"':
				case '\'':
					this._kind = XPathScanner.LexKind.String;
					this._stringValue = this.ScanString();
					return true;
				case '#':
				case '$':
				case '(':
				case ')':
				case '*':
				case '+':
				case ',':
				case '-':
				case '=':
				case '@':
					break;
				case '%':
				case '&':
				case '0':
				case '1':
				case '2':
				case '3':
				case '4':
				case '5':
				case '6':
				case '7':
				case '8':
				case '9':
				case ':':
				case ';':
				case '?':
					goto IL_21D;
				case '.':
					this._kind = XPathScanner.LexKind.Dot;
					this.NextChar();
					if (this.CurrentChar == '.')
					{
						this._kind = XPathScanner.LexKind.DotDot;
						this.NextChar();
						return true;
					}
					if (XmlCharType.IsDigit(this.CurrentChar))
					{
						this._kind = XPathScanner.LexKind.Number;
						this._numberValue = this.ScanFraction();
						return true;
					}
					return true;
				case '/':
					this._kind = XPathScanner.LexKind.Slash;
					this.NextChar();
					if (this.CurrentChar == '/')
					{
						this._kind = XPathScanner.LexKind.SlashSlash;
						this.NextChar();
						return true;
					}
					return true;
				case '<':
					this._kind = XPathScanner.LexKind.Lt;
					this.NextChar();
					if (this.CurrentChar == '=')
					{
						this._kind = XPathScanner.LexKind.Le;
						this.NextChar();
						return true;
					}
					return true;
				case '>':
					this._kind = XPathScanner.LexKind.Gt;
					this.NextChar();
					if (this.CurrentChar == '=')
					{
						this._kind = XPathScanner.LexKind.Ge;
						this.NextChar();
						return true;
					}
					return true;
				default:
					goto IL_21D;
				}
			}
			else if (currentChar != '[' && currentChar != ']' && currentChar != '|')
			{
				goto IL_21D;
			}
			this._kind = (XPathScanner.LexKind)Convert.ToInt32(this.CurrentChar, CultureInfo.InvariantCulture);
			this.NextChar();
			return true;
			IL_21D:
			if (XmlCharType.IsDigit(this.CurrentChar))
			{
				this._kind = XPathScanner.LexKind.Number;
				this._numberValue = this.ScanNumber();
			}
			else
			{
				if (!this._xmlCharType.IsStartNCNameSingleChar(this.CurrentChar))
				{
					throw XPathException.Create(SR.Xp_InvalidToken, this.SourceText);
				}
				this._kind = XPathScanner.LexKind.Name;
				this._name = this.ScanName();
				this._prefix = string.Empty;
				if (this.CurrentChar == ':')
				{
					this.NextChar();
					if (this.CurrentChar == ':')
					{
						this.NextChar();
						this._kind = XPathScanner.LexKind.Axe;
					}
					else
					{
						this._prefix = this._name;
						if (this.CurrentChar == '*')
						{
							this.NextChar();
							this._name = "*";
						}
						else
						{
							if (!this._xmlCharType.IsStartNCNameSingleChar(this.CurrentChar))
							{
								throw XPathException.Create(SR.Xp_InvalidName, this.SourceText);
							}
							this._name = this.ScanName();
						}
					}
				}
				else
				{
					this.SkipSpace();
					if (this.CurrentChar == ':')
					{
						this.NextChar();
						if (this.CurrentChar != ':')
						{
							throw XPathException.Create(SR.Xp_InvalidName, this.SourceText);
						}
						this.NextChar();
						this._kind = XPathScanner.LexKind.Axe;
					}
				}
				this.SkipSpace();
				this._canBeFunction = (this.CurrentChar == '(');
			}
			return true;
		}

		// Token: 0x06000258 RID: 600 RVA: 0x000773C0 File Offset: 0x00075FC0
		private double ScanNumber()
		{
			int startIndex = this._xpathExprIndex - 1;
			int num = 0;
			while (XmlCharType.IsDigit(this.CurrentChar))
			{
				this.NextChar();
				num++;
			}
			if (this.CurrentChar == '.')
			{
				this.NextChar();
				num++;
				while (XmlCharType.IsDigit(this.CurrentChar))
				{
					this.NextChar();
					num++;
				}
			}
			return XmlConvert.ToXPathDouble(this._xpathExpr.Substring(startIndex, num));
		}

		// Token: 0x06000259 RID: 601 RVA: 0x00077434 File Offset: 0x00076034
		private double ScanFraction()
		{
			int startIndex = this._xpathExprIndex - 2;
			int num = 1;
			while (XmlCharType.IsDigit(this.CurrentChar))
			{
				this.NextChar();
				num++;
			}
			return XmlConvert.ToXPathDouble(this._xpathExpr.Substring(startIndex, num));
		}

		// Token: 0x0600025A RID: 602 RVA: 0x00077478 File Offset: 0x00076078
		private string ScanString()
		{
			char currentChar = this.CurrentChar;
			this.NextChar();
			int startIndex = this._xpathExprIndex - 1;
			int num = 0;
			while (this.CurrentChar != currentChar)
			{
				if (!this.NextChar())
				{
					throw XPathException.Create(SR.Xp_UnclosedString);
				}
				num++;
			}
			this.NextChar();
			return this._xpathExpr.Substring(startIndex, num);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x000774D4 File Offset: 0x000760D4
		private string ScanName()
		{
			int startIndex = this._xpathExprIndex - 1;
			int num = 0;
			while (this._xmlCharType.IsNCNameSingleChar(this.CurrentChar))
			{
				this.NextChar();
				num++;
			}
			return this._xpathExpr.Substring(startIndex, num);
		}

		// Token: 0x040000F5 RID: 245
		private readonly string _xpathExpr;

		// Token: 0x040000F6 RID: 246
		private int _xpathExprIndex;

		// Token: 0x040000F7 RID: 247
		private XPathScanner.LexKind _kind;

		// Token: 0x040000F8 RID: 248
		private char _currentChar;

		// Token: 0x040000F9 RID: 249
		private string _name;

		// Token: 0x040000FA RID: 250
		private string _prefix;

		// Token: 0x040000FB RID: 251
		private string _stringValue;

		// Token: 0x040000FC RID: 252
		private double _numberValue = double.NaN;

		// Token: 0x040000FD RID: 253
		private bool _canBeFunction;

		// Token: 0x040000FE RID: 254
		private XmlCharType _xmlCharType = XmlCharType.Instance;

		// Token: 0x02000055 RID: 85
		public enum LexKind
		{
			// Token: 0x04000100 RID: 256
			Comma = 44,
			// Token: 0x04000101 RID: 257
			Slash = 47,
			// Token: 0x04000102 RID: 258
			At = 64,
			// Token: 0x04000103 RID: 259
			Dot = 46,
			// Token: 0x04000104 RID: 260
			LParens = 40,
			// Token: 0x04000105 RID: 261
			RParens,
			// Token: 0x04000106 RID: 262
			LBracket = 91,
			// Token: 0x04000107 RID: 263
			RBracket = 93,
			// Token: 0x04000108 RID: 264
			Star = 42,
			// Token: 0x04000109 RID: 265
			Plus,
			// Token: 0x0400010A RID: 266
			Minus = 45,
			// Token: 0x0400010B RID: 267
			Eq = 61,
			// Token: 0x0400010C RID: 268
			Lt = 60,
			// Token: 0x0400010D RID: 269
			Gt = 62,
			// Token: 0x0400010E RID: 270
			Bang = 33,
			// Token: 0x0400010F RID: 271
			Dollar = 36,
			// Token: 0x04000110 RID: 272
			Apos = 39,
			// Token: 0x04000111 RID: 273
			Quote = 34,
			// Token: 0x04000112 RID: 274
			Union = 124,
			// Token: 0x04000113 RID: 275
			Ne = 78,
			// Token: 0x04000114 RID: 276
			Le = 76,
			// Token: 0x04000115 RID: 277
			Ge = 71,
			// Token: 0x04000116 RID: 278
			And = 65,
			// Token: 0x04000117 RID: 279
			Or = 79,
			// Token: 0x04000118 RID: 280
			DotDot = 68,
			// Token: 0x04000119 RID: 281
			SlashSlash = 83,
			// Token: 0x0400011A RID: 282
			Name = 110,
			// Token: 0x0400011B RID: 283
			String = 115,
			// Token: 0x0400011C RID: 284
			Number = 100,
			// Token: 0x0400011D RID: 285
			Axe = 97,
			// Token: 0x0400011E RID: 286
			Eof = 69
		}
	}
}
