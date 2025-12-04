using System;

namespace System.Xml.Xsl.XPath
{
	// Token: 0x020004C7 RID: 1223
	internal sealed class XPathScanner
	{
		// Token: 0x0600313A RID: 12602 RVA: 0x0016C81E File Offset: 0x0016B41E
		public XPathScanner(string xpathExpr) : this(xpathExpr, 0)
		{
		}

		// Token: 0x0600313B RID: 12603 RVA: 0x0016C828 File Offset: 0x0016B428
		public XPathScanner(string xpathExpr, int startFrom)
		{
			this._xpathExpr = xpathExpr;
			this._kind = LexKind.Unknown;
			this.SetSourceIndex(startFrom);
			this.NextLex();
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x0600313C RID: 12604 RVA: 0x0016C856 File Offset: 0x0016B456
		public string Source
		{
			get
			{
				return this._xpathExpr;
			}
		}

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x0600313D RID: 12605 RVA: 0x0016C85E File Offset: 0x0016B45E
		public LexKind Kind
		{
			get
			{
				return this._kind;
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x0600313E RID: 12606 RVA: 0x0016C866 File Offset: 0x0016B466
		public int LexStart
		{
			get
			{
				return this._lexStart;
			}
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x0600313F RID: 12607 RVA: 0x0016C86E File Offset: 0x0016B46E
		public int LexSize
		{
			get
			{
				return this._curIndex - this._lexStart;
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x06003140 RID: 12608 RVA: 0x0016C87D File Offset: 0x0016B47D
		public int PrevLexEnd
		{
			get
			{
				return this._prevLexEnd;
			}
		}

		// Token: 0x06003141 RID: 12609 RVA: 0x0016C885 File Offset: 0x0016B485
		private void SetSourceIndex(int index)
		{
			this._curIndex = index - 1;
			this.NextChar();
		}

		// Token: 0x06003142 RID: 12610 RVA: 0x0016C898 File Offset: 0x0016B498
		private void NextChar()
		{
			this._curIndex++;
			if (this._curIndex < this._xpathExpr.Length)
			{
				this._curChar = this._xpathExpr[this._curIndex];
				return;
			}
			this._curChar = '\0';
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x06003143 RID: 12611 RVA: 0x0016C8E5 File Offset: 0x0016B4E5
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x06003144 RID: 12612 RVA: 0x0016C8ED File Offset: 0x0016B4ED
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x06003145 RID: 12613 RVA: 0x0016C8F5 File Offset: 0x0016B4F5
		public string RawValue
		{
			get
			{
				if (this._kind == LexKind.Eof)
				{
					return this.LexKindToString(this._kind);
				}
				return this._xpathExpr.Substring(this._lexStart, this._curIndex - this._lexStart);
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x06003146 RID: 12614 RVA: 0x0016C92C File Offset: 0x0016B52C
		public string StringValue
		{
			get
			{
				return this._stringValue;
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x06003147 RID: 12615 RVA: 0x0016C934 File Offset: 0x0016B534
		public bool CanBeFunction
		{
			get
			{
				return this._canBeFunction;
			}
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x06003148 RID: 12616 RVA: 0x0016C93C File Offset: 0x0016B53C
		public XPathAxis Axis
		{
			get
			{
				return this._axis;
			}
		}

		// Token: 0x06003149 RID: 12617 RVA: 0x0016C944 File Offset: 0x0016B544
		private void SkipSpace()
		{
			while (this._xmlCharType.IsWhiteSpace(this._curChar))
			{
				this.NextChar();
			}
		}

		// Token: 0x0600314A RID: 12618 RVA: 0x0014422F File Offset: 0x00142E2F
		private static bool IsAsciiDigit(char ch)
		{
			return ch - '0' <= '\t';
		}

		// Token: 0x0600314B RID: 12619 RVA: 0x0016C964 File Offset: 0x0016B564
		public void NextLex()
		{
			this._prevLexEnd = this._curIndex;
			this._prevKind = this._kind;
			this.SkipSpace();
			this._lexStart = this._curIndex;
			char curChar = this._curChar;
			if (curChar <= '[')
			{
				if (curChar != '\0')
				{
					switch (curChar)
					{
					case '!':
						this.NextChar();
						if (this._curChar == '=')
						{
							this._kind = LexKind.Ne;
							this.NextChar();
							return;
						}
						this._kind = LexKind.Unknown;
						return;
					case '"':
					case '\'':
						this._kind = LexKind.String;
						this.ScanString();
						return;
					case '#':
					case '%':
					case '&':
					case ';':
					case '?':
						goto IL_27C;
					case '$':
					case '(':
					case ')':
					case ',':
					case '@':
						goto IL_F2;
					case '*':
						this._kind = LexKind.Star;
						this.NextChar();
						this.CheckOperator(true);
						return;
					case '+':
						this._kind = LexKind.Plus;
						this.NextChar();
						return;
					case '-':
						this._kind = LexKind.Minus;
						this.NextChar();
						return;
					case '.':
						this.NextChar();
						if (this._curChar == '.')
						{
							this._kind = LexKind.DotDot;
							this.NextChar();
							return;
						}
						if (!XPathScanner.IsAsciiDigit(this._curChar))
						{
							this._kind = LexKind.Dot;
							return;
						}
						this.SetSourceIndex(this._lexStart);
						break;
					case '/':
						this.NextChar();
						if (this._curChar == '/')
						{
							this._kind = LexKind.SlashSlash;
							this.NextChar();
							return;
						}
						this._kind = LexKind.Slash;
						return;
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
						break;
					case ':':
						this.NextChar();
						if (this._curChar == ':')
						{
							this._kind = LexKind.ColonColon;
							this.NextChar();
							return;
						}
						this._kind = LexKind.Unknown;
						return;
					case '<':
						this.NextChar();
						if (this._curChar == '=')
						{
							this._kind = LexKind.Le;
							this.NextChar();
							return;
						}
						this._kind = LexKind.Lt;
						return;
					case '=':
						this._kind = LexKind.Eq;
						this.NextChar();
						return;
					case '>':
						this.NextChar();
						if (this._curChar == '=')
						{
							this._kind = LexKind.Ge;
							this.NextChar();
							return;
						}
						this._kind = LexKind.Gt;
						return;
					default:
						if (curChar != '[')
						{
							goto IL_27C;
						}
						goto IL_F2;
					}
					this._kind = LexKind.Number;
					this.ScanNumber();
					return;
				}
				this._kind = LexKind.Eof;
				return;
			}
			else if (curChar != ']')
			{
				if (curChar == '|')
				{
					this._kind = LexKind.Union;
					this.NextChar();
					return;
				}
				if (curChar != '}')
				{
					goto IL_27C;
				}
			}
			IL_F2:
			this._kind = (LexKind)this._curChar;
			this.NextChar();
			return;
			IL_27C:
			if (this._xmlCharType.IsStartNCNameSingleChar(this._curChar))
			{
				this._kind = LexKind.Name;
				this._name = this.ScanNCName();
				this._prefix = string.Empty;
				this._canBeFunction = false;
				this._axis = XPathAxis.Unknown;
				bool flag = false;
				int curIndex = this._curIndex;
				if (this._curChar == ':')
				{
					this.NextChar();
					if (this._curChar == ':')
					{
						this.NextChar();
						flag = true;
						this.SetSourceIndex(curIndex);
					}
					else if (this._curChar == '*')
					{
						this.NextChar();
						this._prefix = this._name;
						this._name = "*";
					}
					else if (this._xmlCharType.IsStartNCNameSingleChar(this._curChar))
					{
						this._prefix = this._name;
						this._name = this.ScanNCName();
						curIndex = this._curIndex;
						this.SkipSpace();
						this._canBeFunction = (this._curChar == '(');
						this.SetSourceIndex(curIndex);
					}
					else
					{
						this.SetSourceIndex(curIndex);
					}
				}
				else
				{
					this.SkipSpace();
					if (this._curChar == ':')
					{
						this.NextChar();
						if (this._curChar == ':')
						{
							this.NextChar();
							flag = true;
						}
						this.SetSourceIndex(curIndex);
					}
					else
					{
						this._canBeFunction = (this._curChar == '(');
					}
				}
				if (!this.CheckOperator(false) && flag)
				{
					this._axis = this.CheckAxis();
					return;
				}
			}
			else
			{
				this._kind = LexKind.Unknown;
				this.NextChar();
			}
		}

		// Token: 0x0600314C RID: 12620 RVA: 0x0016CD5C File Offset: 0x0016B95C
		private bool CheckOperator(bool star)
		{
			LexKind kind;
			if (star)
			{
				kind = LexKind.Multiply;
			}
			else
			{
				if (this._prefix.Length != 0 || this._name.Length > 3)
				{
					return false;
				}
				string name = this._name;
				if (!(name == "or"))
				{
					if (!(name == "and"))
					{
						if (!(name == "div"))
						{
							if (!(name == "mod"))
							{
								return false;
							}
							kind = LexKind.Modulo;
						}
						else
						{
							kind = LexKind.Divide;
						}
					}
					else
					{
						kind = LexKind.And;
					}
				}
				else
				{
					kind = LexKind.Or;
				}
			}
			if (this._prevKind <= LexKind.Union)
			{
				return false;
			}
			LexKind prevKind = this._prevKind;
			if (prevKind <= LexKind.LParens)
			{
				if (prevKind - LexKind.ColonColon > 1 && prevKind != LexKind.Dollar && prevKind != LexKind.LParens)
				{
					goto IL_BE;
				}
			}
			else if (prevKind <= LexKind.Slash)
			{
				if (prevKind != LexKind.Comma && prevKind != LexKind.Slash)
				{
					goto IL_BE;
				}
			}
			else if (prevKind != LexKind.At && prevKind != LexKind.LBracket)
			{
				goto IL_BE;
			}
			return false;
			IL_BE:
			this._kind = kind;
			return true;
		}

		// Token: 0x0600314D RID: 12621 RVA: 0x0016CE30 File Offset: 0x0016BA30
		private XPathAxis CheckAxis()
		{
			this._kind = LexKind.Axis;
			string name = this._name;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(name);
			if (num <= 2535512472U)
			{
				if (num <= 1047347951U)
				{
					if (num != 21436113U)
					{
						if (num != 510973315U)
						{
							if (num == 1047347951U)
							{
								if (name == "attribute")
								{
									return XPathAxis.Attribute;
								}
							}
						}
						else if (name == "ancestor-or-self")
						{
							return XPathAxis.AncestorOrSelf;
						}
					}
					else if (name == "preceding-sibling")
					{
						return XPathAxis.PrecedingSibling;
					}
				}
				else if (num != 1683726967U)
				{
					if (num != 2452897184U)
					{
						if (num == 2535512472U)
						{
							if (name == "following")
							{
								return XPathAxis.Following;
							}
						}
					}
					else if (name == "ancestor")
					{
						return XPathAxis.Ancestor;
					}
				}
				else if (name == "self")
				{
					return XPathAxis.Self;
				}
			}
			else if (num <= 3726896370U)
			{
				if (num != 2944295921U)
				{
					if (num != 3402529440U)
					{
						if (num == 3726896370U)
						{
							if (name == "preceding")
							{
								return XPathAxis.Preceding;
							}
						}
					}
					else if (name == "namespace")
					{
						return XPathAxis.Namespace;
					}
				}
				else if (name == "descendant-or-self")
				{
					return XPathAxis.DescendantOrSelf;
				}
			}
			else if (num <= 3939368189U)
			{
				if (num != 3852476509U)
				{
					if (num == 3939368189U)
					{
						if (name == "parent")
						{
							return XPathAxis.Parent;
						}
					}
				}
				else if (name == "child")
				{
					return XPathAxis.Child;
				}
			}
			else if (num != 3998959382U)
			{
				if (num == 4042989175U)
				{
					if (name == "following-sibling")
					{
						return XPathAxis.FollowingSibling;
					}
				}
			}
			else if (name == "descendant")
			{
				return XPathAxis.Descendant;
			}
			this._kind = LexKind.Name;
			return XPathAxis.Unknown;
		}

		// Token: 0x0600314E RID: 12622 RVA: 0x0016D020 File Offset: 0x0016BC20
		private void ScanNumber()
		{
			while (XPathScanner.IsAsciiDigit(this._curChar))
			{
				this.NextChar();
			}
			if (this._curChar == '.')
			{
				this.NextChar();
				while (XPathScanner.IsAsciiDigit(this._curChar))
				{
					this.NextChar();
				}
			}
			if (((int)this._curChar & -33) == 69)
			{
				this.NextChar();
				if (this._curChar == '+' || this._curChar == '-')
				{
					this.NextChar();
				}
				while (XPathScanner.IsAsciiDigit(this._curChar))
				{
					this.NextChar();
				}
				throw this.CreateException(SR.XPath_ScientificNotation, Array.Empty<string>());
			}
		}

		// Token: 0x0600314F RID: 12623 RVA: 0x0016D0BC File Offset: 0x0016BCBC
		private void ScanString()
		{
			int num = this._curIndex + 1;
			int num2 = this._xpathExpr.IndexOf(this._curChar, num);
			if (num2 < 0)
			{
				this.SetSourceIndex(this._xpathExpr.Length);
				throw this.CreateException(SR.XPath_UnclosedString, Array.Empty<string>());
			}
			this._stringValue = this._xpathExpr.Substring(num, num2 - num);
			this.SetSourceIndex(num2 + 1);
		}

		// Token: 0x06003150 RID: 12624 RVA: 0x0016D12C File Offset: 0x0016BD2C
		private string ScanNCName()
		{
			int curIndex = this._curIndex;
			while (this._xmlCharType.IsNCNameSingleChar(this._curChar))
			{
				this.NextChar();
			}
			return this._xpathExpr.Substring(curIndex, this._curIndex - curIndex);
		}

		// Token: 0x06003151 RID: 12625 RVA: 0x0016D16F File Offset: 0x0016BD6F
		public void PassToken(LexKind t)
		{
			this.CheckToken(t);
			this.NextLex();
		}

		// Token: 0x06003152 RID: 12626 RVA: 0x0016D180 File Offset: 0x0016BD80
		public void CheckToken(LexKind t)
		{
			if (this._kind == t)
			{
				return;
			}
			if (t == LexKind.Eof)
			{
				throw this.CreateException(SR.XPath_EofExpected, new string[]
				{
					this.RawValue
				});
			}
			throw this.CreateException(SR.XPath_TokenExpected, new string[]
			{
				this.LexKindToString(t),
				this.RawValue
			});
		}

		// Token: 0x06003153 RID: 12627 RVA: 0x0016D1DB File Offset: 0x0016BDDB
		private string LexKindToString(LexKind t)
		{
			if (LexKind.Eof < t)
			{
				return char.ToString((char)t);
			}
			switch (t)
			{
			case LexKind.Name:
				return "<name>";
			case LexKind.String:
				return "<string literal>";
			case LexKind.Eof:
				return "<eof>";
			default:
				return string.Empty;
			}
		}

		// Token: 0x06003154 RID: 12628 RVA: 0x0016D218 File Offset: 0x0016BE18
		public XPathCompileException CreateException(string resId, params string[] args)
		{
			return new XPathCompileException(this._xpathExpr, this._lexStart, this._curIndex, resId, args);
		}

		// Token: 0x04001BAF RID: 7087
		private readonly string _xpathExpr;

		// Token: 0x04001BB0 RID: 7088
		private int _curIndex;

		// Token: 0x04001BB1 RID: 7089
		private char _curChar;

		// Token: 0x04001BB2 RID: 7090
		private LexKind _kind;

		// Token: 0x04001BB3 RID: 7091
		private string _name;

		// Token: 0x04001BB4 RID: 7092
		private string _prefix;

		// Token: 0x04001BB5 RID: 7093
		private string _stringValue;

		// Token: 0x04001BB6 RID: 7094
		private bool _canBeFunction;

		// Token: 0x04001BB7 RID: 7095
		private int _lexStart;

		// Token: 0x04001BB8 RID: 7096
		private int _prevLexEnd;

		// Token: 0x04001BB9 RID: 7097
		private LexKind _prevKind;

		// Token: 0x04001BBA RID: 7098
		private XPathAxis _axis;

		// Token: 0x04001BBB RID: 7099
		private XmlCharType _xmlCharType = XmlCharType.Instance;
	}
}
