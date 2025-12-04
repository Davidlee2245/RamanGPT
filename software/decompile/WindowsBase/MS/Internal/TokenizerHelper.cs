using System;
using System.Globalization;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000034 RID: 52
	[FriendAccessAllowed]
	internal class TokenizerHelper
	{
		// Token: 0x060002FE RID: 766 RVA: 0x0002E99C File Offset: 0x0002CF9C
		internal TokenizerHelper(string str, IFormatProvider formatProvider)
		{
			char numericListSeparator = TokenizerHelper.GetNumericListSeparator(formatProvider);
			this.Initialize(str, '\'', numericListSeparator);
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0002E9C0 File Offset: 0x0002CFC0
		internal TokenizerHelper(string str, char quoteChar, char separator)
		{
			this.Initialize(str, quoteChar, separator);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0002E9D4 File Offset: 0x0002CFD4
		private void Initialize(string str, char quoteChar, char separator)
		{
			this._str = str;
			this._strLen = ((str == null) ? 0 : str.Length);
			this._currentTokenIndex = -1;
			this._quoteChar = quoteChar;
			this._argSeparator = separator;
			while (this._charIndex < this._strLen && char.IsWhiteSpace(this._str, this._charIndex))
			{
				this._charIndex++;
			}
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0002EA40 File Offset: 0x0002D040
		internal string GetCurrentToken()
		{
			if (this._currentTokenIndex < 0)
			{
				return null;
			}
			return this._str.Substring(this._currentTokenIndex, this._currentTokenLength);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0002EA64 File Offset: 0x0002D064
		internal void LastTokenRequired()
		{
			if (this._charIndex != this._strLen)
			{
				throw new InvalidOperationException(SR.Get("TokenizerHelperExtraDataEncountered", new object[]
				{
					this._charIndex,
					this._str
				}));
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0002EAA1 File Offset: 0x0002D0A1
		internal bool NextToken()
		{
			return this.NextToken(false);
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0002EAAA File Offset: 0x0002D0AA
		internal string NextTokenRequired()
		{
			if (!this.NextToken(false))
			{
				throw new InvalidOperationException(SR.Get("TokenizerHelperPrematureStringTermination", new object[]
				{
					this._str
				}));
			}
			return this.GetCurrentToken();
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0002EADA File Offset: 0x0002D0DA
		internal string NextTokenRequired(bool allowQuotedToken)
		{
			if (!this.NextToken(allowQuotedToken))
			{
				throw new InvalidOperationException(SR.Get("TokenizerHelperPrematureStringTermination", new object[]
				{
					this._str
				}));
			}
			return this.GetCurrentToken();
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0002EB0A File Offset: 0x0002D10A
		internal bool NextToken(bool allowQuotedToken)
		{
			return this.NextToken(allowQuotedToken, this._argSeparator);
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0002EB1C File Offset: 0x0002D11C
		internal bool NextToken(bool allowQuotedToken, char separator)
		{
			this._currentTokenIndex = -1;
			this._foundSeparator = false;
			if (this._charIndex >= this._strLen)
			{
				return false;
			}
			char c = this._str[this._charIndex];
			int num = 0;
			if (allowQuotedToken && c == this._quoteChar)
			{
				num++;
				this._charIndex++;
			}
			int charIndex = this._charIndex;
			int num2 = 0;
			while (this._charIndex < this._strLen)
			{
				c = this._str[this._charIndex];
				if (num > 0)
				{
					if (c == this._quoteChar)
					{
						num--;
						if (num == 0)
						{
							this._charIndex++;
							break;
						}
					}
				}
				else if (char.IsWhiteSpace(c) || c == separator)
				{
					if (c == separator)
					{
						this._foundSeparator = true;
						break;
					}
					break;
				}
				this._charIndex++;
				num2++;
			}
			if (num > 0)
			{
				throw new InvalidOperationException(SR.Get("TokenizerHelperMissingEndQuote", new object[]
				{
					this._str
				}));
			}
			this.ScanToNextToken(separator);
			this._currentTokenIndex = charIndex;
			this._currentTokenLength = num2;
			if (this._currentTokenLength < 1)
			{
				throw new InvalidOperationException(SR.Get("TokenizerHelperEmptyToken", new object[]
				{
					this._charIndex,
					this._str
				}));
			}
			return true;
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0002EC64 File Offset: 0x0002D264
		private void ScanToNextToken(char separator)
		{
			if (this._charIndex < this._strLen)
			{
				char c = this._str[this._charIndex];
				if (c != separator && !char.IsWhiteSpace(c))
				{
					throw new InvalidOperationException(SR.Get("TokenizerHelperExtraDataEncountered", new object[]
					{
						this._charIndex,
						this._str
					}));
				}
				int num = 0;
				while (this._charIndex < this._strLen)
				{
					c = this._str[this._charIndex];
					if (c == separator)
					{
						this._foundSeparator = true;
						num++;
						this._charIndex++;
						if (num > 1)
						{
							throw new InvalidOperationException(SR.Get("TokenizerHelperEmptyToken", new object[]
							{
								this._charIndex,
								this._str
							}));
						}
					}
					else
					{
						if (!char.IsWhiteSpace(c))
						{
							break;
						}
						this._charIndex++;
					}
				}
				if (num > 0 && this._charIndex >= this._strLen)
				{
					throw new InvalidOperationException(SR.Get("TokenizerHelperEmptyToken", new object[]
					{
						this._charIndex,
						this._str
					}));
				}
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0002ED98 File Offset: 0x0002D398
		internal static char GetNumericListSeparator(IFormatProvider provider)
		{
			char c = ',';
			NumberFormatInfo instance = NumberFormatInfo.GetInstance(provider);
			if (instance.NumberDecimalSeparator.Length > 0 && c == instance.NumberDecimalSeparator[0])
			{
				c = ';';
			}
			return c;
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600030A RID: 778 RVA: 0x0002EDD0 File Offset: 0x0002D3D0
		internal bool FoundSeparator
		{
			get
			{
				return this._foundSeparator;
			}
		}

		// Token: 0x04000838 RID: 2104
		private char _quoteChar;

		// Token: 0x04000839 RID: 2105
		private char _argSeparator;

		// Token: 0x0400083A RID: 2106
		private string _str;

		// Token: 0x0400083B RID: 2107
		private int _strLen;

		// Token: 0x0400083C RID: 2108
		private int _charIndex;

		// Token: 0x0400083D RID: 2109
		internal int _currentTokenIndex;

		// Token: 0x0400083E RID: 2110
		internal int _currentTokenLength;

		// Token: 0x0400083F RID: 2111
		private bool _foundSeparator;
	}
}
