using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000D7 RID: 215
	internal class SpecialBracketCharacters : ISupportInitialize
	{
		// Token: 0x06000996 RID: 2454 RVA: 0x0003A7F2 File Offset: 0x000395F2
		internal SpecialBracketCharacters()
		{
			this.BeginInit();
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x0003A800 File Offset: 0x00039600
		internal SpecialBracketCharacters(IReadOnlyDictionary<char, char> attributeList)
		{
			this.BeginInit();
			if (attributeList != null && attributeList.Count > 0)
			{
				this.Tokenize(attributeList);
			}
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x0003A821 File Offset: 0x00039621
		internal void AddBracketCharacters(char openingBracket, char closingBracket)
		{
			if (this._initializing)
			{
				this._startCharactersStringBuilder.Append(openingBracket);
				this._endCharactersStringBuilder.Append(closingBracket);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x0003A84C File Offset: 0x0003964C
		private void Tokenize(IReadOnlyDictionary<char, char> attributeList)
		{
			if (this._initializing)
			{
				foreach (char c in attributeList.Keys)
				{
					char c2 = attributeList[c];
					string empty = string.Empty;
					if (this.IsValidBracketCharacter(c, c2))
					{
						this._startCharactersStringBuilder.Append(c);
						this._endCharactersStringBuilder.Append(c2);
					}
				}
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x0003A8CC File Offset: 0x000396CC
		private bool IsValidBracketCharacter(char openingBracket, char closingBracket)
		{
			if (openingBracket == closingBracket)
			{
				throw new InvalidOperationException("Opening bracket character cannot be the same as closing bracket character.");
			}
			if (char.IsLetterOrDigit(openingBracket) || char.IsLetterOrDigit(closingBracket) || char.IsWhiteSpace(openingBracket) || char.IsWhiteSpace(closingBracket))
			{
				throw new InvalidOperationException("Bracket characters cannot be alpha-numeric or whitespace.");
			}
			if (SpecialBracketCharacters._restrictedCharSet.Contains(openingBracket) || SpecialBracketCharacters._restrictedCharSet.Contains(closingBracket))
			{
				throw new InvalidOperationException("Bracket characters cannot be one of the following: '=' , ',', ''', '\"', '{ ', ' }', '\\'");
			}
			return true;
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x0003A939 File Offset: 0x00039739
		internal bool IsSpecialCharacter(char ch)
		{
			return this._startChars.Contains(ch.ToString()) || this._endChars.Contains(ch.ToString());
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x0003A963 File Offset: 0x00039763
		internal bool StartsEscapeSequence(char ch)
		{
			return this._startChars.Contains(ch.ToString());
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x0003A977 File Offset: 0x00039777
		internal bool EndsEscapeSequence(char ch)
		{
			return this._endChars.Contains(ch.ToString());
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x0003A98B File Offset: 0x0003978B
		internal bool Match(char start, char end)
		{
			return this._endChars.IndexOf(end.ToString()) == this._startChars.IndexOf(start.ToString());
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x0003A9B3 File Offset: 0x000397B3
		internal string StartBracketCharacters
		{
			get
			{
				return this._startChars;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0003A9BB File Offset: 0x000397BB
		internal string EndBracketCharacters
		{
			get
			{
				return this._endChars;
			}
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x0003A9C3 File Offset: 0x000397C3
		public void BeginInit()
		{
			this._initializing = true;
			this._startCharactersStringBuilder = new StringBuilder();
			this._endCharactersStringBuilder = new StringBuilder();
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0003A9E2 File Offset: 0x000397E2
		public void EndInit()
		{
			this._startChars = this._startCharactersStringBuilder.ToString();
			this._endChars = this._endCharactersStringBuilder.ToString();
			this._initializing = false;
		}

		// Token: 0x0400049B RID: 1179
		private string _startChars;

		// Token: 0x0400049C RID: 1180
		private string _endChars;

		// Token: 0x0400049D RID: 1181
		private static readonly ISet<char> _restrictedCharSet = new SortedSet<char>(new char[]
		{
			'=',
			',',
			'\'',
			'"',
			'{',
			'}',
			'\\'
		});

		// Token: 0x0400049E RID: 1182
		private bool _initializing;

		// Token: 0x0400049F RID: 1183
		private StringBuilder _startCharactersStringBuilder;

		// Token: 0x040004A0 RID: 1184
		private StringBuilder _endCharactersStringBuilder;
	}
}
