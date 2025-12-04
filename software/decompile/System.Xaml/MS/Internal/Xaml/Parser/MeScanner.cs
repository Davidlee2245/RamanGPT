using System;
using System.Collections.Generic;
using System.Text;
using System.Xaml;
using System.Xaml.MS.Impl;
using System.Xaml.Schema;
using MS.Internal.Xaml.Context;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000C7 RID: 199
	internal class MeScanner
	{
		// Token: 0x060008B0 RID: 2224 RVA: 0x000379CC File Offset: 0x000367CC
		public MeScanner(XamlParserContext context, string text, int lineNumber, int linePosition)
		{
			this._context = context;
			this._inputText = text;
			this._lineNumber = lineNumber;
			this._startPosition = linePosition;
			this._idx = -1;
			this._state = MeScanner.StringState.Value;
			this._currentParameterName = null;
			this._currentSpecialBracketCharacters = null;
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00037A18 File Offset: 0x00036818
		public int LineNumber
		{
			get
			{
				return this._lineNumber;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x00037A20 File Offset: 0x00036820
		public int LinePosition
		{
			get
			{
				int num = (this._idx < 0) ? 0 : this._idx;
				return this._startPosition + num;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x00037A48 File Offset: 0x00036848
		public string Namespace
		{
			get
			{
				return this._tokenNamespace;
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x00037A50 File Offset: 0x00036850
		public MeTokenType Token
		{
			get
			{
				return this._token;
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x00037A58 File Offset: 0x00036858
		public XamlType TokenType
		{
			get
			{
				return this._tokenXamlType;
			}
		}

		// Token: 0x17000258 RID: 600
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x00037A60 File Offset: 0x00036860
		public XamlMember TokenProperty
		{
			get
			{
				return this._tokenProperty;
			}
		}

		// Token: 0x17000259 RID: 601
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x00037A68 File Offset: 0x00036868
		public string TokenText
		{
			get
			{
				return this._tokenText;
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x00037A70 File Offset: 0x00036870
		public bool IsAtEndOfInput
		{
			get
			{
				return this._idx >= this._inputText.Length;
			}
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x00037A88 File Offset: 0x00036888
		public bool HasTrailingWhitespace
		{
			get
			{
				return this._hasTrailingWhitespace;
			}
		}

		// Token: 0x060008BA RID: 2234 RVA: 0x00037A90 File Offset: 0x00036890
		public void Read()
		{
			bool flag = false;
			bool flag2 = false;
			this._tokenText = string.Empty;
			this._tokenXamlType = null;
			this._tokenProperty = null;
			this._tokenNamespace = null;
			this.Advance();
			this.AdvanceOverWhitespace();
			if (this.IsAtEndOfInput)
			{
				this._token = MeTokenType.None;
				return;
			}
			char currentChar = this.CurrentChar;
			if (currentChar <= ',')
			{
				if (currentChar == '"' || currentChar == '\'')
				{
					if (this.NextChar == '{')
					{
						this.Advance();
						if (this.NextChar != '}')
						{
							flag = true;
						}
						this.PushBack();
					}
					flag2 = true;
					goto IL_171;
				}
				if (currentChar == ',')
				{
					this._token = MeTokenType.Comma;
					this._state = MeScanner.StringState.Value;
					if (this._context.CurrentBracketModeParseParameters.IsConstructorParsingMode)
					{
						BracketModeParseParameters currentBracketModeParseParameters = this._context.CurrentBracketModeParseParameters;
						BracketModeParseParameters currentBracketModeParseParameters2 = this._context.CurrentBracketModeParseParameters;
						int num = currentBracketModeParseParameters2.CurrentConstructorParam + 1;
						currentBracketModeParseParameters2.CurrentConstructorParam = num;
						currentBracketModeParseParameters.IsConstructorParsingMode = (num < this._context.CurrentBracketModeParseParameters.MaxConstructorParams);
						goto IL_171;
					}
					goto IL_171;
				}
			}
			else
			{
				if (currentChar == '=')
				{
					this._token = MeTokenType.EqualSign;
					this._state = MeScanner.StringState.Value;
					this._context.CurrentBracketModeParseParameters.IsConstructorParsingMode = false;
					goto IL_171;
				}
				if (currentChar != '{')
				{
					if (currentChar == '}')
					{
						this._token = MeTokenType.Close;
						this._state = MeScanner.StringState.Value;
						goto IL_171;
					}
				}
				else
				{
					if (this.NextChar == '}')
					{
						this._token = MeTokenType.String;
						this._state = MeScanner.StringState.Value;
						flag2 = true;
						goto IL_171;
					}
					this._token = MeTokenType.Open;
					this._state = MeScanner.StringState.Type;
					goto IL_171;
				}
			}
			flag2 = true;
			IL_171:
			if (flag2)
			{
				if (this._context.CurrentType.IsMarkupExtension && this._context.CurrentBracketModeParseParameters != null && this._context.CurrentBracketModeParseParameters.IsConstructorParsingMode)
				{
					int currentConstructorParam = this._context.CurrentBracketModeParseParameters.CurrentConstructorParam;
					this._currentParameterName = this._context.CurrentLongestConstructorOfMarkupExtension[currentConstructorParam].Name;
					this._currentSpecialBracketCharacters = this.GetBracketCharacterForProperty(this._currentParameterName);
				}
				string text = this.ReadString();
				this._token = (flag ? MeTokenType.QuotedMarkupExtension : MeTokenType.String);
				switch (this._state)
				{
				case MeScanner.StringState.Type:
					this._token = MeTokenType.TypeName;
					this.ResolveTypeName(text);
					break;
				case MeScanner.StringState.Property:
					this._token = MeTokenType.PropertyName;
					this.ResolvePropertyName(text);
					break;
				}
				this._state = MeScanner.StringState.Value;
				this._tokenText = MeScanner.RemoveEscapes(text);
			}
		}

		// Token: 0x060008BB RID: 2235 RVA: 0x00037CEC File Offset: 0x00036AEC
		private static string RemoveEscapes(string value)
		{
			if (value.StartsWith("{}", StringComparison.OrdinalIgnoreCase))
			{
				value = value.Substring(2);
			}
			if (!value.Contains("\\"))
			{
				return value;
			}
			StringBuilder stringBuilder = new StringBuilder(value.Length);
			int num = 0;
			for (;;)
			{
				int num2 = value.IndexOf('\\', num);
				if (num2 < 0)
				{
					break;
				}
				int count = num2 - num;
				stringBuilder.Append(value, num, count);
				if (num2 + 1 < value.Length)
				{
					stringBuilder.Append(value[num2 + 1]);
				}
				num = num2 + 2;
				if (num >= value.Length)
				{
					goto IL_8B;
				}
			}
			stringBuilder.Append(value, num, value.Length - num);
			IL_8B:
			return stringBuilder.ToString();
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x00037D8C File Offset: 0x00036B8C
		private void ResolveTypeName(string longName)
		{
			string message;
			XamlTypeName xamlTypeName = XamlTypeName.ParseInternal(longName, new Func<string, string>(this._context.FindNamespaceByPrefix), out message);
			if (xamlTypeName == null)
			{
				throw new XamlParseException(this, message);
			}
			string name = xamlTypeName.Name;
			xamlTypeName.Name += "Extension";
			XamlType xamlType = this._context.GetXamlType(xamlTypeName, false);
			if (xamlType == null || (xamlType.UnderlyingType != null && KS.Eq(xamlType.UnderlyingType.Name, xamlTypeName.Name + "Extension")))
			{
				xamlTypeName.Name = name;
				xamlType = this._context.GetXamlType(xamlTypeName, true);
			}
			this._tokenXamlType = xamlType;
			this._tokenNamespace = xamlTypeName.Namespace;
		}

		// Token: 0x060008BD RID: 2237 RVA: 0x00037E4C File Offset: 0x00036C4C
		private void ResolvePropertyName(string longName)
		{
			XamlPropertyName xamlPropertyName = XamlPropertyName.Parse(longName);
			if (xamlPropertyName == null)
			{
				throw new ArgumentException(SR.Get("MalformedPropertyName"));
			}
			XamlType currentType = this._context.CurrentType;
			string currentTypeNamespace = this._context.CurrentTypeNamespace;
			XamlMember tokenProperty;
			if (xamlPropertyName.IsDotted)
			{
				tokenProperty = this._context.GetDottedProperty(currentType, currentTypeNamespace, xamlPropertyName, false);
			}
			else
			{
				string attributeNamespace = this._context.GetAttributeNamespace(xamlPropertyName, this.Namespace);
				XamlType currentType2 = this._context.CurrentType;
				tokenProperty = this._context.GetNoDotAttributeProperty(currentType2, xamlPropertyName, this.Namespace, attributeNamespace, false);
			}
			this._tokenProperty = tokenProperty;
		}

		// Token: 0x060008BE RID: 2238 RVA: 0x00037EE8 File Offset: 0x00036CE8
		private string ReadString()
		{
			bool flag = false;
			char c = '\0';
			bool flag2 = true;
			bool flag3 = false;
			uint num = 0U;
			StringBuilder stringBuilder = new StringBuilder();
			while (!this.IsAtEndOfInput)
			{
				char currentChar = this.CurrentChar;
				if (flag)
				{
					stringBuilder.Append('\\');
					stringBuilder.Append(currentChar);
					flag = false;
				}
				else if (c != '\0')
				{
					if (currentChar == '\\')
					{
						flag = true;
					}
					else
					{
						if (currentChar == c)
						{
							currentChar = this.CurrentChar;
							c = '\0';
							break;
						}
						stringBuilder.Append(currentChar);
					}
				}
				else
				{
					if (this._context.CurrentBracketModeParseParameters == null || !this._context.CurrentBracketModeParseParameters.IsBracketEscapeMode)
					{
						bool flag4 = false;
						if (currentChar <= ',')
						{
							if (currentChar <= '"')
							{
								if (currentChar != ' ')
								{
									if (currentChar != '"')
									{
										goto IL_22D;
									}
								}
								else
								{
									if (this._state == MeScanner.StringState.Type)
									{
										flag4 = true;
										goto IL_27C;
									}
									stringBuilder.Append(currentChar);
									goto IL_27C;
								}
							}
							else if (currentChar != '\'')
							{
								if (currentChar != ',')
								{
									goto IL_22D;
								}
								flag4 = true;
								goto IL_27C;
							}
							if (!flag2)
							{
								throw new XamlParseException(this, SR.Get("QuoteCharactersOutOfPlace"));
							}
							c = currentChar;
							flag3 = true;
						}
						else if (currentChar <= '\\')
						{
							if (currentChar != '=')
							{
								if (currentChar != '\\')
								{
									goto IL_22D;
								}
								flag = true;
							}
							else
							{
								this._state = MeScanner.StringState.Property;
								flag4 = true;
							}
						}
						else if (currentChar != '{')
						{
							if (currentChar != '}')
							{
								goto IL_22D;
							}
							if (num == 0U)
							{
								flag4 = true;
							}
							else
							{
								num -= 1U;
								stringBuilder.Append(currentChar);
							}
						}
						else
						{
							num += 1U;
							stringBuilder.Append(currentChar);
						}
						IL_27C:
						if (!flag4)
						{
							goto IL_2E0;
						}
						if (num > 0U)
						{
							throw new XamlParseException(this, SR.Get("UnexpectedTokenAfterME"));
						}
						BracketModeParseParameters currentBracketModeParseParameters = this._context.CurrentBracketModeParseParameters;
						if (currentBracketModeParseParameters != null && currentBracketModeParseParameters.BracketCharacterStack.Count > 0)
						{
							throw new XamlParseException(this, SR.Get("MalformedBracketCharacters", new object[]
							{
								currentChar.ToString()
							}));
						}
						this.PushBack();
						break;
						IL_22D:
						if (this._currentSpecialBracketCharacters != null && this._currentSpecialBracketCharacters.StartsEscapeSequence(currentChar))
						{
							Stack<char> bracketCharacterStack = this._context.CurrentBracketModeParseParameters.BracketCharacterStack;
							bracketCharacterStack.Clear();
							bracketCharacterStack.Push(currentChar);
							this._context.CurrentBracketModeParseParameters.IsBracketEscapeMode = true;
						}
						stringBuilder.Append(currentChar);
						goto IL_27C;
					}
					Stack<char> bracketCharacterStack2 = this._context.CurrentBracketModeParseParameters.BracketCharacterStack;
					if (this._currentSpecialBracketCharacters.StartsEscapeSequence(currentChar))
					{
						bracketCharacterStack2.Push(currentChar);
					}
					else if (this._currentSpecialBracketCharacters.EndsEscapeSequence(currentChar))
					{
						if (!this._currentSpecialBracketCharacters.Match(bracketCharacterStack2.Peek(), currentChar))
						{
							throw new XamlParseException(this, SR.Get("InvalidClosingBracketCharacers", new object[]
							{
								currentChar.ToString()
							}));
						}
						bracketCharacterStack2.Pop();
					}
					else if (currentChar == '\\')
					{
						flag = true;
					}
					if (bracketCharacterStack2.Count == 0)
					{
						this._context.CurrentBracketModeParseParameters.IsBracketEscapeMode = false;
					}
					if (!flag)
					{
						stringBuilder.Append(currentChar);
					}
				}
				IL_2E0:
				flag2 = false;
				this.Advance();
			}
			if (c != '\0')
			{
				throw new XamlParseException(this, SR.Get("UnclosedQuote"));
			}
			string text = stringBuilder.ToString();
			if (!flag3)
			{
				text = text.TrimEnd(KnownStrings.WhitespaceChars);
				text = text.TrimStart(KnownStrings.WhitespaceChars);
			}
			if (this._state == MeScanner.StringState.Property)
			{
				this._currentParameterName = text;
				this._currentSpecialBracketCharacters = this.GetBracketCharacterForProperty(this._currentParameterName);
			}
			return text;
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x060008BF RID: 2239 RVA: 0x0003824A File Offset: 0x0003704A
		private char CurrentChar
		{
			get
			{
				return this._inputText[this._idx];
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x060008C0 RID: 2240 RVA: 0x0003825D File Offset: 0x0003705D
		private char NextChar
		{
			get
			{
				if (this._idx + 1 < this._inputText.Length)
				{
					return this._inputText[this._idx + 1];
				}
				return '\0';
			}
		}

		// Token: 0x060008C1 RID: 2241 RVA: 0x00038289 File Offset: 0x00037089
		private bool Advance()
		{
			this._idx++;
			if (this.IsAtEndOfInput)
			{
				this._idx = this._inputText.Length;
				return false;
			}
			return true;
		}

		// Token: 0x060008C2 RID: 2242 RVA: 0x000376F1 File Offset: 0x000364F1
		private static bool IsWhitespaceChar(char ch)
		{
			return ch == KnownStrings.WhitespaceChars[0] || ch == KnownStrings.WhitespaceChars[1] || ch == KnownStrings.WhitespaceChars[2] || ch == KnownStrings.WhitespaceChars[3] || ch == KnownStrings.WhitespaceChars[4];
		}

		// Token: 0x060008C3 RID: 2243 RVA: 0x000382B8 File Offset: 0x000370B8
		private void AdvanceOverWhitespace()
		{
			bool flag = false;
			while (!this.IsAtEndOfInput && MeScanner.IsWhitespaceChar(this.CurrentChar))
			{
				flag = true;
				this.Advance();
			}
			if (this.IsAtEndOfInput && flag)
			{
				this._hasTrailingWhitespace = true;
			}
		}

		// Token: 0x060008C4 RID: 2244 RVA: 0x000382F8 File Offset: 0x000370F8
		private void PushBack()
		{
			this._idx--;
		}

		// Token: 0x060008C5 RID: 2245 RVA: 0x00038308 File Offset: 0x00037108
		private SpecialBracketCharacters GetBracketCharacterForProperty(string propertyName)
		{
			SpecialBracketCharacters result = null;
			if (this._context.CurrentEscapeCharacterMapForMarkupExtension != null && this._context.CurrentEscapeCharacterMapForMarkupExtension.ContainsKey(propertyName))
			{
				result = this._context.CurrentEscapeCharacterMapForMarkupExtension[propertyName];
			}
			return result;
		}

		// Token: 0x0400041F RID: 1055
		public const char Space = ' ';

		// Token: 0x04000420 RID: 1056
		public const char OpenCurlie = '{';

		// Token: 0x04000421 RID: 1057
		public const char CloseCurlie = '}';

		// Token: 0x04000422 RID: 1058
		public const char Comma = ',';

		// Token: 0x04000423 RID: 1059
		public const char EqualSign = '=';

		// Token: 0x04000424 RID: 1060
		public const char Quote1 = '\'';

		// Token: 0x04000425 RID: 1061
		public const char Quote2 = '"';

		// Token: 0x04000426 RID: 1062
		public const char Backslash = '\\';

		// Token: 0x04000427 RID: 1063
		public const char NullChar = '\0';

		// Token: 0x04000428 RID: 1064
		private XamlParserContext _context;

		// Token: 0x04000429 RID: 1065
		private string _inputText;

		// Token: 0x0400042A RID: 1066
		private int _idx;

		// Token: 0x0400042B RID: 1067
		private MeTokenType _token;

		// Token: 0x0400042C RID: 1068
		private XamlType _tokenXamlType;

		// Token: 0x0400042D RID: 1069
		private XamlMember _tokenProperty;

		// Token: 0x0400042E RID: 1070
		private string _tokenNamespace;

		// Token: 0x0400042F RID: 1071
		private string _tokenText;

		// Token: 0x04000430 RID: 1072
		private MeScanner.StringState _state;

		// Token: 0x04000431 RID: 1073
		private bool _hasTrailingWhitespace;

		// Token: 0x04000432 RID: 1074
		private int _lineNumber;

		// Token: 0x04000433 RID: 1075
		private int _startPosition;

		// Token: 0x04000434 RID: 1076
		private string _currentParameterName;

		// Token: 0x04000435 RID: 1077
		private SpecialBracketCharacters _currentSpecialBracketCharacters;

		// Token: 0x0200014B RID: 331
		private enum StringState
		{
			// Token: 0x04000619 RID: 1561
			Value,
			// Token: 0x0400061A RID: 1562
			Type,
			// Token: 0x0400061B RID: 1563
			Property
		}
	}
}
