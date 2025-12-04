using System;
using System.Xaml.MS.Impl;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000C4 RID: 196
	internal class Sample_StringParserBase
	{
		// Token: 0x06000896 RID: 2198 RVA: 0x00037684 File Offset: 0x00036484
		public Sample_StringParserBase(string text)
		{
			this._inputText = text;
			this._idx = 0;
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000897 RID: 2199 RVA: 0x0003769A File Offset: 0x0003649A
		protected char CurrentChar
		{
			get
			{
				return this._inputText[this._idx];
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x000376AD File Offset: 0x000364AD
		public bool IsAtEndOfInput
		{
			get
			{
				return this._idx >= this._inputText.Length;
			}
		}

		// Token: 0x06000899 RID: 2201 RVA: 0x000376C5 File Offset: 0x000364C5
		protected bool Advance()
		{
			this._idx++;
			if (this.IsAtEndOfInput)
			{
				this._idx = this._inputText.Length;
				return false;
			}
			return true;
		}

		// Token: 0x0600089A RID: 2202 RVA: 0x000376F1 File Offset: 0x000364F1
		protected static bool IsWhitespaceChar(char ch)
		{
			return ch == KnownStrings.WhitespaceChars[0] || ch == KnownStrings.WhitespaceChars[1] || ch == KnownStrings.WhitespaceChars[2] || ch == KnownStrings.WhitespaceChars[3] || ch == KnownStrings.WhitespaceChars[4];
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00037728 File Offset: 0x00036528
		protected bool AdvanceOverWhitespace()
		{
			bool result = true;
			while (!this.IsAtEndOfInput && Sample_StringParserBase.IsWhitespaceChar(this.CurrentChar))
			{
				result = true;
				this.Advance();
			}
			return result;
		}

		// Token: 0x0400040E RID: 1038
		protected const char NullChar = '\0';

		// Token: 0x0400040F RID: 1039
		protected string _inputText;

		// Token: 0x04000410 RID: 1040
		protected int _idx;
	}
}
