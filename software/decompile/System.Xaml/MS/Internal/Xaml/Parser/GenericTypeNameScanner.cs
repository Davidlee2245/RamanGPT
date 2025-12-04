using System;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000C3 RID: 195
	internal class GenericTypeNameScanner : Sample_StringParserBase
	{
		// Token: 0x06000889 RID: 2185 RVA: 0x00037241 File Offset: 0x00036041
		public GenericTypeNameScanner(string text) : base(text)
		{
			this._state = GenericTypeNameScanner.State.START;
			this._pushedBackSymbol = GenericTypeNameScannerToken.NONE;
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x00037258 File Offset: 0x00036058
		public GenericTypeNameScannerToken Token
		{
			get
			{
				return this._token;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x00037260 File Offset: 0x00036060
		public string MultiCharTokenText
		{
			get
			{
				return this._tokenText;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x00037268 File Offset: 0x00036068
		public char ErrorCurrentChar
		{
			get
			{
				return this._lastChar;
			}
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00037270 File Offset: 0x00036070
		public void Read()
		{
			if (this._pushedBackSymbol != GenericTypeNameScannerToken.NONE)
			{
				this._token = this._pushedBackSymbol;
				this._pushedBackSymbol = GenericTypeNameScannerToken.NONE;
				return;
			}
			this._token = GenericTypeNameScannerToken.NONE;
			this._tokenText = string.Empty;
			this._multiCharTokenStartIdx = -1;
			this._multiCharTokenLength = 0;
			while (this._token == GenericTypeNameScannerToken.NONE)
			{
				if (base.IsAtEndOfInput)
				{
					if (this._state == GenericTypeNameScanner.State.INNAME)
					{
						this._token = GenericTypeNameScannerToken.NAME;
						this._state = GenericTypeNameScanner.State.START;
					}
					if (this._state == GenericTypeNameScanner.State.INSUBSCRIPT)
					{
						this._token = GenericTypeNameScannerToken.ERROR;
						this._state = GenericTypeNameScanner.State.START;
						break;
					}
					break;
				}
				else
				{
					switch (this._state)
					{
					case GenericTypeNameScanner.State.START:
						this.State_Start();
						break;
					case GenericTypeNameScanner.State.INNAME:
						this.State_InName();
						break;
					case GenericTypeNameScanner.State.INSUBSCRIPT:
						this.State_InSubscript();
						break;
					}
				}
			}
			if (this._token == GenericTypeNameScannerToken.NAME || this._token == GenericTypeNameScannerToken.SUBSCRIPT)
			{
				this._tokenText = this.CollectMultiCharToken();
			}
		}

		// Token: 0x0600088E RID: 2190 RVA: 0x0003734C File Offset: 0x0003614C
		internal static int ParseSubscriptSegment(string subscript, ref int pos)
		{
			bool flag = false;
			int num = 1;
			for (;;)
			{
				char c = subscript[pos];
				if (c != ',')
				{
					if (c != '[')
					{
						if (c == ']')
						{
							goto IL_32;
						}
						if (!Sample_StringParserBase.IsWhitespaceChar(subscript[pos]))
						{
							return 0;
						}
					}
					else
					{
						if (flag)
						{
							break;
						}
						flag = true;
					}
				}
				else
				{
					if (!flag)
					{
						return 0;
					}
					num++;
				}
				pos++;
				if (pos >= subscript.Length)
				{
					return 0;
				}
			}
			return 0;
			IL_32:
			if (!flag)
			{
				return 0;
			}
			pos++;
			return num;
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x000373BC File Offset: 0x000361BC
		internal static string StripSubscript(string typeName, out string subscript)
		{
			int num = typeName.IndexOf('[');
			if (num < 0)
			{
				subscript = null;
				return typeName;
			}
			subscript = typeName.Substring(num);
			return typeName.Substring(0, num);
		}

		// Token: 0x06000890 RID: 2192 RVA: 0x000373EC File Offset: 0x000361EC
		private void State_Start()
		{
			base.AdvanceOverWhitespace();
			if (base.IsAtEndOfInput)
			{
				this._token = GenericTypeNameScannerToken.NONE;
				return;
			}
			char currentChar = base.CurrentChar;
			switch (currentChar)
			{
			case '(':
				this._token = GenericTypeNameScannerToken.OPEN;
				goto IL_9D;
			case ')':
				this._token = GenericTypeNameScannerToken.CLOSE;
				goto IL_9D;
			case '*':
			case '+':
				break;
			case ',':
				this._token = GenericTypeNameScannerToken.COMMA;
				goto IL_9D;
			default:
				if (currentChar == ':')
				{
					this._token = GenericTypeNameScannerToken.COLON;
					goto IL_9D;
				}
				if (currentChar == '[')
				{
					this.StartMultiCharToken();
					this._state = GenericTypeNameScanner.State.INSUBSCRIPT;
					goto IL_9D;
				}
				break;
			}
			if (XamlName.IsValidNameStartChar(base.CurrentChar))
			{
				this.StartMultiCharToken();
				this._state = GenericTypeNameScanner.State.INNAME;
			}
			else
			{
				this._token = GenericTypeNameScannerToken.ERROR;
			}
			IL_9D:
			this._lastChar = base.CurrentChar;
			base.Advance();
		}

		// Token: 0x06000891 RID: 2193 RVA: 0x000374AC File Offset: 0x000362AC
		private void State_InName()
		{
			if (base.IsAtEndOfInput || Sample_StringParserBase.IsWhitespaceChar(base.CurrentChar) || base.CurrentChar == '[')
			{
				this._token = GenericTypeNameScannerToken.NAME;
				this._state = GenericTypeNameScanner.State.START;
				return;
			}
			char currentChar = base.CurrentChar;
			switch (currentChar)
			{
			case '(':
				this._pushedBackSymbol = GenericTypeNameScannerToken.OPEN;
				this._token = GenericTypeNameScannerToken.NAME;
				this._state = GenericTypeNameScanner.State.START;
				goto IL_D1;
			case ')':
				this._pushedBackSymbol = GenericTypeNameScannerToken.CLOSE;
				this._token = GenericTypeNameScannerToken.NAME;
				this._state = GenericTypeNameScanner.State.START;
				goto IL_D1;
			case '*':
			case '+':
				break;
			case ',':
				this._pushedBackSymbol = GenericTypeNameScannerToken.COMMA;
				this._token = GenericTypeNameScannerToken.NAME;
				this._state = GenericTypeNameScanner.State.START;
				goto IL_D1;
			default:
				if (currentChar == ':')
				{
					this._pushedBackSymbol = GenericTypeNameScannerToken.COLON;
					this._token = GenericTypeNameScannerToken.NAME;
					this._state = GenericTypeNameScanner.State.START;
					goto IL_D1;
				}
				break;
			}
			if (XamlName.IsValidQualifiedNameChar(base.CurrentChar))
			{
				this.AddToMultiCharToken();
			}
			else
			{
				this._token = GenericTypeNameScannerToken.ERROR;
			}
			IL_D1:
			this._lastChar = base.CurrentChar;
			base.Advance();
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x000375A0 File Offset: 0x000363A0
		private void State_InSubscript()
		{
			if (base.IsAtEndOfInput)
			{
				this._token = GenericTypeNameScannerToken.ERROR;
				this._state = GenericTypeNameScanner.State.START;
				return;
			}
			char currentChar = base.CurrentChar;
			if (currentChar != ',')
			{
				if (currentChar != ']')
				{
					if (Sample_StringParserBase.IsWhitespaceChar(base.CurrentChar))
					{
						this.AddToMultiCharToken();
					}
					else
					{
						this._token = GenericTypeNameScannerToken.ERROR;
					}
				}
				else
				{
					this.AddToMultiCharToken();
					this._token = GenericTypeNameScannerToken.SUBSCRIPT;
					this._state = GenericTypeNameScanner.State.START;
				}
			}
			else
			{
				this.AddToMultiCharToken();
			}
			this._lastChar = base.CurrentChar;
			base.Advance();
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00037624 File Offset: 0x00036424
		private void StartMultiCharToken()
		{
			this._multiCharTokenStartIdx = this._idx;
			this._multiCharTokenLength = 1;
		}

		// Token: 0x06000894 RID: 2196 RVA: 0x00037639 File Offset: 0x00036439
		private void AddToMultiCharToken()
		{
			this._multiCharTokenLength++;
		}

		// Token: 0x06000895 RID: 2197 RVA: 0x00037649 File Offset: 0x00036449
		private string CollectMultiCharToken()
		{
			if (this._multiCharTokenStartIdx == 0 && this._multiCharTokenLength == this._inputText.Length)
			{
				return this._inputText;
			}
			return this._inputText.Substring(this._multiCharTokenStartIdx, this._multiCharTokenLength);
		}

		// Token: 0x04000400 RID: 1024
		public const char Space = ' ';

		// Token: 0x04000401 RID: 1025
		public const char OpenParen = '(';

		// Token: 0x04000402 RID: 1026
		public const char CloseParen = ')';

		// Token: 0x04000403 RID: 1027
		public const char Comma = ',';

		// Token: 0x04000404 RID: 1028
		public const char OpenBracket = '[';

		// Token: 0x04000405 RID: 1029
		public const char CloseBracket = ']';

		// Token: 0x04000406 RID: 1030
		public const char Colon = ':';

		// Token: 0x04000407 RID: 1031
		private GenericTypeNameScannerToken _token;

		// Token: 0x04000408 RID: 1032
		private string _tokenText;

		// Token: 0x04000409 RID: 1033
		private GenericTypeNameScanner.State _state;

		// Token: 0x0400040A RID: 1034
		private GenericTypeNameScannerToken _pushedBackSymbol;

		// Token: 0x0400040B RID: 1035
		private int _multiCharTokenStartIdx;

		// Token: 0x0400040C RID: 1036
		private int _multiCharTokenLength;

		// Token: 0x0400040D RID: 1037
		private char _lastChar;

		// Token: 0x02000142 RID: 322
		internal enum State
		{
			// Token: 0x040005D7 RID: 1495
			START,
			// Token: 0x040005D8 RID: 1496
			INNAME,
			// Token: 0x040005D9 RID: 1497
			INSUBSCRIPT
		}
	}
}
