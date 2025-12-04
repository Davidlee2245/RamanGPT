using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Xaml;
using MS.Internal.Xaml.Context;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000C5 RID: 197
	internal class MePullParser
	{
		// Token: 0x0600089C RID: 2204 RVA: 0x00037758 File Offset: 0x00036558
		public MePullParser(XamlParserContext stack)
		{
			this._context = stack;
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x00037767 File Offset: 0x00036567
		public IEnumerable<XamlNode> Parse(string text, int lineNumber, int linePosition)
		{
			this._tokenizer = new MeScanner(this._context, text, lineNumber, linePosition);
			this._originalText = text;
			MePullParser.Found f = new MePullParser.Found();
			this.NextToken();
			foreach (XamlNode xamlNode in this.P_MarkupExtension(f))
			{
				yield return xamlNode;
			}
			IEnumerator<XamlNode> enumerator = null;
			if (!f.found)
			{
				string brokenRule = this._brokenRule;
				this._brokenRule = null;
				throw new XamlParseException(this._tokenizer, brokenRule);
			}
			if (this._tokenizer.Token != MeTokenType.None)
			{
				throw new XamlParseException(this._tokenizer, SR.Get("UnexpectedTokenAfterME"));
			}
			if (this._tokenizer.HasTrailingWhitespace)
			{
				throw new XamlParseException(this._tokenizer, SR.Get("WhitespaceAfterME"));
			}
			yield break;
			yield break;
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0003778C File Offset: 0x0003658C
		private void SetBrokenRuleString(string ruleString)
		{
			if (string.IsNullOrEmpty(this._brokenRule))
			{
				this._brokenRule = SR.Get("UnexpectedToken", new object[]
				{
					this._tokenizer.Token,
					ruleString,
					this._originalText
				});
			}
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x000377DC File Offset: 0x000365DC
		private bool Expect(MeTokenType token, string ruleString)
		{
			if (this._tokenizer.Token != token)
			{
				this.SetBrokenRuleString(ruleString);
				return false;
			}
			return true;
		}

		// Token: 0x060008A0 RID: 2208 RVA: 0x000377F6 File Offset: 0x000365F6
		private IEnumerable<XamlNode> P_MarkupExtension(MePullParser.Found f)
		{
			if (this.Expect(MeTokenType.Open, "MarkupExtension ::= @'{' Expr '}'"))
			{
				this.NextToken();
				if (this._tokenizer.Token == MeTokenType.TypeName)
				{
					XamlType tokenType = this._tokenizer.TokenType;
					yield return this.Logic_StartElement(tokenType, this._tokenizer.Namespace);
					this.NextToken();
					MePullParser.Found f2 = new MePullParser.Found();
					MeTokenType token = this._tokenizer.Token;
					if (token - MeTokenType.PropertyName > 2 && token != MeTokenType.Open)
					{
						if (token == MeTokenType.Close)
						{
							yield return this.Logic_EndObject();
							this.NextToken();
							f.found = true;
						}
						else
						{
							this.SetBrokenRuleString("MarkupExtension ::= '{' TYPENAME @(Arguments)? '}'");
						}
					}
					else
					{
						foreach (XamlNode xamlNode in this.P_Arguments(f2))
						{
							yield return xamlNode;
						}
						IEnumerator<XamlNode> enumerator = null;
					}
					if (f2.found && this.Expect(MeTokenType.Close, "MarkupExtension ::= '{' TYPENAME (Arguments)? @'}'"))
					{
						yield return this.Logic_EndObject();
						f.found = true;
						this.NextToken();
					}
					f2 = null;
				}
				else
				{
					this.SetBrokenRuleString("MarkupExtension ::= '{' @TYPENAME (Arguments)? '}'");
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x060008A1 RID: 2209 RVA: 0x0003780D File Offset: 0x0003660D
		private IEnumerable<XamlNode> P_Arguments(MePullParser.Found f)
		{
			MePullParser.Found f2 = new MePullParser.Found();
			MeTokenType token = this._tokenizer.Token;
			IEnumerator<XamlNode> enumerator;
			if (token <= MeTokenType.QuotedMarkupExtension)
			{
				if (token == MeTokenType.PropertyName)
				{
					foreach (XamlNode xamlNode in this.P_NamedArgs(f2))
					{
						yield return xamlNode;
					}
					enumerator = null;
					f.found = f2.found;
					goto IL_23E;
				}
				if (token - MeTokenType.String > 1)
				{
					goto IL_233;
				}
			}
			else if (token != MeTokenType.Open)
			{
				if (token != MeTokenType.Close)
				{
					goto IL_233;
				}
				goto IL_23E;
			}
			foreach (XamlNode xamlNode2 in this.P_PositionalArgs(f2))
			{
				yield return xamlNode2;
			}
			enumerator = null;
			f.found = f2.found;
			if (f.found && this._context.CurrentArgCount > 0)
			{
				yield return this.Logic_EndPositionalParameters();
			}
			while (this._tokenizer.Token == MeTokenType.Comma)
			{
				this.NextToken();
				foreach (XamlNode xamlNode3 in this.P_NamedArgs(f2))
				{
					yield return xamlNode3;
				}
				enumerator = null;
			}
			goto IL_23E;
			IL_233:
			this.SetBrokenRuleString("Arguments ::= @ (PositionalArgs ( ',' NamedArgs)?) | NamedArgs");
			IL_23E:
			yield break;
			yield break;
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x00037824 File Offset: 0x00036624
		private IEnumerable<XamlNode> P_PositionalArgs(MePullParser.Found f)
		{
			MePullParser.Found f2 = new MePullParser.Found();
			MeTokenType token = this._tokenizer.Token;
			if (token != MeTokenType.PropertyName)
			{
				if (token - MeTokenType.String <= 1 || token == MeTokenType.Open)
				{
					XamlParserContext context = this._context;
					int currentArgCount = context.CurrentArgCount;
					context.CurrentArgCount = currentArgCount + 1;
					if (currentArgCount == 0)
					{
						yield return this.Logic_StartPositionalParameters();
					}
					foreach (XamlNode xamlNode in this.P_Value(f2))
					{
						yield return xamlNode;
					}
					IEnumerator<XamlNode> enumerator = null;
					if (!f2.found)
					{
						this.SetBrokenRuleString("PositionalArgs ::= (NamedArg | (@Value (',' PositionalArgs)?)");
					}
					else
					{
						f.found = f2.found;
						if (this._tokenizer.Token == MeTokenType.Comma)
						{
							MePullParser.Found f3 = new MePullParser.Found();
							this.NextToken();
							foreach (XamlNode xamlNode2 in this.P_PositionalArgs(f3))
							{
								yield return xamlNode2;
							}
							enumerator = null;
							if (!f3.found)
							{
								this.SetBrokenRuleString("PositionalArgs ::= (Value (',' @ PositionalArgs)?) | NamedArg");
							}
							else
							{
								f3 = null;
							}
						}
					}
				}
				else
				{
					this.SetBrokenRuleString("PositionalArgs ::= @ (Value (',' PositionalArgs)?) | NamedArg");
				}
			}
			else
			{
				if (this._context.CurrentArgCount > 0)
				{
					yield return this.Logic_EndPositionalParameters();
				}
				foreach (XamlNode xamlNode3 in this.P_NamedArg(f2))
				{
					yield return xamlNode3;
				}
				IEnumerator<XamlNode> enumerator = null;
				if (!f2.found)
				{
					this.SetBrokenRuleString("PositionalArgs ::= (Value (',' PositionalArgs)?) | @ NamedArg");
				}
				f.found = f2.found;
			}
			yield break;
			yield break;
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x0003783B File Offset: 0x0003663B
		private IEnumerable<XamlNode> P_NamedArgs(MePullParser.Found f)
		{
			MePullParser.Found f2 = new MePullParser.Found();
			if (this._tokenizer.Token == MeTokenType.PropertyName)
			{
				foreach (XamlNode xamlNode in this.P_NamedArg(f2))
				{
					yield return xamlNode;
				}
				IEnumerator<XamlNode> enumerator = null;
				f.found = f2.found;
				while (this._tokenizer.Token == MeTokenType.Comma)
				{
					this.NextToken();
					foreach (XamlNode xamlNode2 in this.P_NamedArg(f2))
					{
						yield return xamlNode2;
					}
					enumerator = null;
				}
			}
			else
			{
				this.SetBrokenRuleString("NamedArgs ::= @NamedArg ( ',' NamedArg )*");
			}
			yield break;
			yield break;
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x00037852 File Offset: 0x00036652
		private IEnumerable<XamlNode> P_Value(MePullParser.Found f)
		{
			MePullParser.Found f2 = new MePullParser.Found();
			MeTokenType token = this._tokenizer.Token;
			if (token != MeTokenType.String)
			{
				if (token != MeTokenType.QuotedMarkupExtension)
				{
					if (token == MeTokenType.Open)
					{
						foreach (XamlNode xamlNode in this.P_MarkupExtension(f2))
						{
							yield return xamlNode;
						}
						IEnumerator<XamlNode> enumerator = null;
						f.found = f2.found;
					}
				}
				else
				{
					MePullParser mePullParser = new MePullParser(this._context);
					foreach (XamlNode xamlNode2 in mePullParser.Parse(this._tokenizer.TokenText, this.LineNumber, this.LinePosition))
					{
						yield return xamlNode2;
					}
					IEnumerator<XamlNode> enumerator = null;
					f.found = true;
					this.NextToken();
				}
			}
			else
			{
				yield return this.Logic_Text();
				f.found = true;
				this.NextToken();
			}
			yield break;
			yield break;
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00037869 File Offset: 0x00036669
		private IEnumerable<XamlNode> P_NamedArg(MePullParser.Found f)
		{
			MePullParser.Found f2 = new MePullParser.Found();
			if (this._tokenizer.Token == MeTokenType.PropertyName)
			{
				XamlMember tokenProperty = this._tokenizer.TokenProperty;
				yield return this.Logic_StartMember();
				this.NextToken();
				this.Expect(MeTokenType.EqualSign, "NamedArg ::= PROPERTYNAME @'=' Value");
				this.NextToken();
				MeTokenType token = this._tokenizer.Token;
				switch (token)
				{
				case MeTokenType.PropertyName:
				{
					string message;
					if (this._context.CurrentMember == null)
					{
						message = SR.Get("MissingComma1", new object[]
						{
							this._tokenizer.TokenText
						});
					}
					else
					{
						message = SR.Get("MissingComma2", new object[]
						{
							this._context.CurrentMember.Name,
							this._tokenizer.TokenText
						});
					}
					throw new XamlParseException(this._tokenizer, message);
				}
				case MeTokenType.String:
					yield return this.Logic_Text();
					f.found = true;
					this.NextToken();
					break;
				case MeTokenType.QuotedMarkupExtension:
				{
					MePullParser mePullParser = new MePullParser(this._context);
					foreach (XamlNode xamlNode in mePullParser.Parse(this._tokenizer.TokenText, this.LineNumber, this.LinePosition))
					{
						yield return xamlNode;
					}
					IEnumerator<XamlNode> enumerator = null;
					f.found = true;
					this.NextToken();
					break;
				}
				default:
					if (token != MeTokenType.Open)
					{
						this.SetBrokenRuleString("NamedArg ::= PROPERTYNAME '=' @(STRING | QUOTEDMARKUPEXTENSION | MarkupExtension)");
					}
					else
					{
						foreach (XamlNode xamlNode2 in this.P_Value(f2))
						{
							yield return xamlNode2;
						}
						IEnumerator<XamlNode> enumerator = null;
						f.found = f2.found;
					}
					break;
				}
				yield return this.Logic_EndMember();
			}
			yield break;
			yield break;
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00037880 File Offset: 0x00036680
		private void NextToken()
		{
			this._tokenizer.Read();
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x0003788D File Offset: 0x0003668D
		private int LineNumber
		{
			get
			{
				return this._tokenizer.LineNumber;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x0003789A File Offset: 0x0003669A
		private int LinePosition
		{
			get
			{
				return this._tokenizer.LinePosition;
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x000378A8 File Offset: 0x000366A8
		private XamlNode Logic_StartElement(XamlType xamlType, string xamlNamespace)
		{
			this._context.PushScope();
			this._context.CurrentType = xamlType;
			this._context.CurrentTypeNamespace = xamlNamespace;
			this._context.InitLongestConstructor(xamlType);
			this._context.InitBracketCharacterCacheForType(xamlType);
			this._context.CurrentBracketModeParseParameters = new BracketModeParseParameters(this._context);
			return new XamlNode(XamlNodeType.StartObject, xamlType);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x0003790D File Offset: 0x0003670D
		private XamlNode Logic_EndObject()
		{
			this._context.PopScope();
			return new XamlNode(XamlNodeType.EndObject);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00037920 File Offset: 0x00036720
		private XamlNode Logic_StartMember()
		{
			XamlMember tokenProperty = this._tokenizer.TokenProperty;
			this._context.CurrentMember = tokenProperty;
			return new XamlNode(XamlNodeType.StartMember, tokenProperty);
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x0003794C File Offset: 0x0003674C
		private XamlNode Logic_EndMember()
		{
			this._context.CurrentMember = null;
			return new XamlNode(XamlNodeType.EndMember);
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00037960 File Offset: 0x00036760
		private XamlNode Logic_StartPositionalParameters()
		{
			this._context.CurrentMember = XamlLanguage.PositionalParameters;
			return new XamlNode(XamlNodeType.StartMember, XamlLanguage.PositionalParameters);
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0003797D File Offset: 0x0003677D
		private XamlNode Logic_EndPositionalParameters()
		{
			XamlType currentType = this._context.CurrentType;
			this._context.CurrentArgCount = 0;
			this._context.CurrentMember = null;
			return new XamlNode(XamlNodeType.EndMember);
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x000379AC File Offset: 0x000367AC
		private XamlNode Logic_Text()
		{
			string tokenText = this._tokenizer.TokenText;
			return new XamlNode(XamlNodeType.Value, tokenText);
		}

		// Token: 0x04000411 RID: 1041
		private XamlParserContext _context;

		// Token: 0x04000412 RID: 1042
		private string _originalText;

		// Token: 0x04000413 RID: 1043
		private MeScanner _tokenizer;

		// Token: 0x04000414 RID: 1044
		private string _brokenRule;

		// Token: 0x02000143 RID: 323
		[DebuggerDisplay("{found}")]
		private class Found
		{
			// Token: 0x040005DA RID: 1498
			public bool found;
		}
	}
}
