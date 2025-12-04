using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Documents.Tabs.DocViewer.ToolTips;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Text;

namespace dnSpy.Documents.Tabs.DocViewer
{
	// Token: 0x0200063B RID: 1595
	internal sealed class XmlParser
	{
		// Token: 0x06003081 RID: 12417 RVA: 0x000C3DE4 File Offset: 0x000C1FE4
		public XmlParser(string text, bool isXaml)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			this.text = text;
			this.xamlAttributeParser = (isXaml ? new XmlParser.XamlAttributeParser(this) : null);
			this.blockFlags = (isXaml ? CodeBracesRangeFlags.XamlBlockBraces : CodeBracesRangeFlags.XmlBlockBraces);
			this.references = new List<XmlParser.ReferenceInfo>();
			this.bracesInfo = new List<CodeBracesRange>();
			this.xmlNamespaceReferences = new List<XmlParser.XmlNamespaceReference>();
			this.subStringDict = new Dictionary<XmlParser.SubString, string>(EqualityComparer<XmlParser.SubString>.Default);
			this.lineSeparators = new List<int>();
			this.xmlNamespaces = new XmlParser.XmlNamespaces();
			this.xmlNamespaces.Initialize(null);
		}

		// Token: 0x06003082 RID: 12418 RVA: 0x000C3E92 File Offset: 0x000C2092
		private void SaveBraceInfo(Span span, int leftLength, int rightLength, CodeBracesRangeFlags flags)
		{
			if (span.Length < leftLength + rightLength)
			{
				return;
			}
			this.bracesInfo.Add(new CodeBracesRange(new TextSpan(span.Start, leftLength), new TextSpan(span.End - rightLength, rightLength), flags));
		}

		// Token: 0x06003083 RID: 12419 RVA: 0x000C3ECF File Offset: 0x000C20CF
		private void SaveBraceInfo(Span left, Span right, CodeBracesRangeFlags flags)
		{
			this.bracesInfo.Add(new CodeBracesRange(new TextSpan(left.Start, left.Length), new TextSpan(right.Start, right.Length), flags));
		}

		// Token: 0x06003084 RID: 12420 RVA: 0x000C3F08 File Offset: 0x000C2108
		private void SaveComment(in XmlParser.Token token)
		{
			this.SaveBraceInfo(token.Span, 4, 3, this.blockFlags);
		}

		// Token: 0x06003085 RID: 12421 RVA: 0x000C3F1E File Offset: 0x000C211E
		private void SaveString(in XmlParser.Token token)
		{
			this.SaveBraceInfo(token.Span, 1, 1, (token.Kind == XmlParser.TokenKind.SingleQuoteString) ? CodeBracesRangeFlags.BraceKind_SingleQuotes : CodeBracesRangeFlags.BraceKind_DoubleQuotes);
		}

		// Token: 0x06003086 RID: 12422 RVA: 0x000C3F3B File Offset: 0x000C213B
		private void SaveProcessingInstruction(in XmlParser.Token token)
		{
			this.SaveBraceInfo(token.Span, 2, 2, this.blockFlags);
		}

		// Token: 0x06003087 RID: 12423 RVA: 0x000C3F54 File Offset: 0x000C2154
		private string GetSubstring(Span span)
		{
			XmlParser.SubString key = new XmlParser.SubString(this.text, span.Start, span.Length);
			string s;
			if (this.subStringDict.TryGetValue(key, out s))
			{
				return s;
			}
			s = key.ToString();
			this.subStringDict[key] = s;
			return s;
		}

		// Token: 0x06003088 RID: 12424 RVA: 0x000C3FAC File Offset: 0x000C21AC
		private void SaveDefinition(Span aliasSpan)
		{
			XmlParser.XmlNamespaceTextViewerReference @ref = new XmlParser.XmlNamespaceTextViewerReference(this.GetAttributeNamespaceReference(aliasSpan));
			this.references.Add(new XmlParser.ReferenceInfo(aliasSpan, @ref, true));
		}

		// Token: 0x06003089 RID: 12425 RVA: 0x000C3FDC File Offset: 0x000C21DC
		private void SaveReference(in XmlParser.NameToken name, XmlParser.XmlNameReferenceKind refKind, bool findDefsOnly)
		{
			this.SaveReference(name.HasNamespace, name.Namespace.Span, name.Name.Span, refKind, findDefsOnly);
		}

		// Token: 0x0600308A RID: 12426 RVA: 0x000C4014 File Offset: 0x000C2214
		private void SaveReference(bool hasNamespace, Span namespaceSpan, Span nameSpan, XmlParser.XmlNameReferenceKind refKind, bool findDefsOnly)
		{
			Span aliasSpan = hasNamespace ? namespaceSpan : new Span(0, 0);
			XmlParser.XmlNamespaceReference nsRef;
			if (findDefsOnly)
			{
				string alias = this.GetSubstring(aliasSpan);
				XmlParser.XmlNamespaceDefinition def = this.xmlNamespaces.GetOrCreate(alias);
				nsRef = new XmlParser.XmlNamespaceReference(alias)
				{
					Definition = def
				};
			}
			else
			{
				nsRef = this.GetAttributeNamespaceReference(aliasSpan);
			}
			if (hasNamespace)
			{
				XmlParser.XmlNamespaceTextViewerReference @ref = new XmlParser.XmlNamespaceTextViewerReference(nsRef);
				this.references.Add(new XmlParser.ReferenceInfo(namespaceSpan, @ref, false));
			}
			XmlParser.XmlNameTextViewerReference nameRef = new XmlParser.XmlNameTextViewerReference(nsRef, this.GetSubstring(nameSpan), refKind);
			this.references.Add(new XmlParser.ReferenceInfo(nameSpan, nameRef, false));
		}

		// Token: 0x0600308B RID: 12427 RVA: 0x000C40A4 File Offset: 0x000C22A4
		public void Parse()
		{
			for (;;)
			{
				XmlParser.Token peekToken = this.PeekToken();
				this.ReadTagContents(true);
				XmlParser.Token peekToken2 = this.PeekToken();
				if (peekToken2.Kind == XmlParser.TokenKind.EOF)
				{
					break;
				}
				if (peekToken.Span.Start == peekToken2.Span.Start)
				{
					this.GetNextToken();
				}
			}
		}

		// Token: 0x0600308C RID: 12428 RVA: 0x000C40F8 File Offset: 0x000C22F8
		public void WriteTo(IDecompilerOutput output)
		{
			int length = output.Length;
			int pos = 0;
			string textLocal = this.text;
			foreach (XmlParser.ReferenceInfo info in this.references)
			{
				if (info.Span.Length != 0)
				{
					if (pos < info.Span.Start)
					{
						output.Write(textLocal, pos, info.Span.Start - pos, BoxedTextColor.Text);
					}
					DecompilerReferenceFlags flags = DecompilerReferenceFlags.Local;
					if (info.IsDefinition)
					{
						flags |= DecompilerReferenceFlags.Definition;
					}
					output.Write(textLocal, info.Span.Start, info.Span.Length, info.Reference, flags, BoxedTextColor.Text);
					pos = info.Span.End;
				}
			}
			if (pos < textLocal.Length)
			{
				output.Write(textLocal, pos, textLocal.Length - pos, BoxedTextColor.Text);
			}
			int end = this.lineSeparators.Count - 1;
			for (int i = 0; i < end; i++)
			{
				output.AddLineSeparator(this.lineSeparators[i]);
			}
			foreach (CodeBracesRange info2 in this.bracesInfo)
			{
				output.AddCodeBracesRange(info2);
			}
		}

		// Token: 0x0600308D RID: 12429 RVA: 0x000C4290 File Offset: 0x000C2490
		private void ReadTagContents(bool isTopLevel)
		{
			int num = this.recursionCounter + 1;
			this.recursionCounter = num;
			if (num >= 500)
			{
				this.textPosition = this.text.Length;
				this.GetNextToken();
				return;
			}
			try
			{
				for (;;)
				{
					XmlParser.Token token = this.GetNextToken();
					switch (token.Kind)
					{
					case XmlParser.TokenKind.EOF:
						goto IL_7D;
					case XmlParser.TokenKind.Unknown:
					case XmlParser.TokenKind.GreaterThan:
					case XmlParser.TokenKind.Colon:
					case XmlParser.TokenKind.Equals:
					case XmlParser.TokenKind.Name:
					case XmlParser.TokenKind.SlashGreaterThan:
						continue;
					case XmlParser.TokenKind.Comment:
						this.SaveComment(token);
						continue;
					case XmlParser.TokenKind.LessThan:
						this.ReadTag(token);
						continue;
					case XmlParser.TokenKind.SingleQuoteString:
					case XmlParser.TokenKind.DoubleQuoteString:
						this.SaveString(token);
						continue;
					case XmlParser.TokenKind.ProcessingInstruction:
						this.SaveProcessingInstruction(token);
						continue;
					case XmlParser.TokenKind.LessThanSlash:
						goto IL_A7;
					}
					break;
				}
				throw new InvalidOperationException();
				IL_7D:
				return;
				IL_A7:
				if (!isTopLevel)
				{
					XmlParser.Token token;
					this.Undo(token);
				}
			}
			finally
			{
				this.recursionCounter--;
			}
		}

		// Token: 0x0600308E RID: 12430 RVA: 0x000C4378 File Offset: 0x000C2578
		private XmlParser.XmlNamespaces GetCachedXmlNamespaces(XmlParser.XmlNamespaces previous)
		{
			XmlParser.XmlNamespaces newInst;
			if (this.cachedXmlNamespaces.Count == 0)
			{
				newInst = new XmlParser.XmlNamespaces();
			}
			else
			{
				int index = this.cachedXmlNamespaces.Count - 1;
				newInst = this.cachedXmlNamespaces[index];
				this.cachedXmlNamespaces.RemoveAt(index);
			}
			newInst.Initialize(previous);
			return newInst;
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x000C43C9 File Offset: 0x000C25C9
		private void FreeXmlNamespaces(XmlParser.XmlNamespaces xmlNamespaces)
		{
			xmlNamespaces.Clear();
			this.cachedXmlNamespaces.Add(xmlNamespaces);
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x000C43E0 File Offset: 0x000C25E0
		private void ReadTag(in XmlParser.Token lessThanToken)
		{
			XmlParser.NameToken? tagName = this.ReadNameToken();
			if (tagName == null)
			{
				return;
			}
			XmlParser.XmlNamespaces oldXmlNamespaces = this.xmlNamespaces;
			try
			{
				this.xmlNamespaces = this.GetCachedXmlNamespaces(this.xmlNamespaces);
				XmlParser.NameToken value = tagName.Value;
				this.SaveReference(value, XmlParser.XmlNameReferenceKind.Tag, false);
				this.ReadAttributes();
				this.SaveXmlNamespaceReferences();
				XmlParser.Token token = this.GetNextToken();
				XmlParser.TokenKind kind = token.Kind;
				if (kind != XmlParser.TokenKind.EOF)
				{
					int endTagPos;
					if (kind != XmlParser.TokenKind.GreaterThan)
					{
						if (kind != XmlParser.TokenKind.SlashGreaterThan)
						{
							goto IL_6A;
						}
						int start = lessThanToken.Span.Start;
						value = tagName.Value;
						this.SaveBraceInfo(Span.FromBounds(start, value.Span.End), token.Span, this.blockFlags);
						endTagPos = token.Span.Start;
					}
					else
					{
						XmlParser.Token firstGreaterThan = token;
						this.ReadTagContents(false);
						token = this.GetNextToken();
						if (token.Kind != XmlParser.TokenKind.LessThanSlash)
						{
							return;
						}
						XmlParser.NameToken? tagEndName = this.ReadNameToken();
						if (tagEndName == null)
						{
							return;
						}
						XmlParser.Token greaterThanToken = this.GetNextToken();
						if (greaterThanToken.Kind != XmlParser.TokenKind.GreaterThan)
						{
							return;
						}
						int start2 = lessThanToken.Span.Start;
						value = tagName.Value;
						int end;
						if (value.Span.End != firstGreaterThan.Span.Start)
						{
							value = tagName.Value;
							end = value.Span.End;
						}
						else
						{
							end = firstGreaterThan.Span.End;
						}
						this.SaveBraceInfo(Span.FromBounds(start2, end), Span.FromBounds(token.Span.Start, greaterThanToken.Span.End), this.blockFlags);
						value = tagEndName.Value;
						this.SaveReference(value, XmlParser.XmlNameReferenceKind.Tag, true);
						endTagPos = greaterThanToken.Span.Start;
					}
					if (endTagPos >= 0 && this.recursionCounter == 2)
					{
						this.lineSeparators.Add(endTagPos);
					}
				}
				IL_6A:;
			}
			finally
			{
				this.FreeXmlNamespaces(this.xmlNamespaces);
				this.xmlNamespaces = oldXmlNamespaces;
			}
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x000C460C File Offset: 0x000C280C
		private XmlParser.XmlNamespaceReference GetAttributeNamespaceReference(Span aliasSpan)
		{
			XmlParser.XmlNamespaceReference nsRef = this.TryGetAttributeNamespaceReference(aliasSpan);
			if (nsRef != null)
			{
				return nsRef;
			}
			nsRef = new XmlParser.XmlNamespaceReference(this.GetSubstring(aliasSpan));
			this.xmlNamespaceReferences.Add(nsRef);
			return nsRef;
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x000C4640 File Offset: 0x000C2840
		private XmlParser.XmlNamespaceReference TryGetAttributeNamespaceReference(Span aliasSpan)
		{
			foreach (XmlParser.XmlNamespaceReference nsRef in this.xmlNamespaceReferences)
			{
				if (this.Equals(aliasSpan, nsRef.Alias))
				{
					return nsRef;
				}
			}
			return null;
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x000C46A4 File Offset: 0x000C28A4
		private void SaveXmlNamespaceReferences()
		{
			foreach (XmlParser.XmlNamespaceReference nsRef in this.xmlNamespaceReferences)
			{
				nsRef.Definition = this.xmlNamespaces.GetOrCreate(nsRef.Alias);
			}
			this.xmlNamespaceReferences.Clear();
		}

		// Token: 0x06003094 RID: 12436 RVA: 0x000C4714 File Offset: 0x000C2914
		private bool Equals(Span span, string name)
		{
			if (name.Length != span.Length)
			{
				return false;
			}
			string textLocal = this.text;
			int spanIndex = span.Start;
			int i = 0;
			while (i < name.Length)
			{
				if (textLocal[spanIndex] != name[i])
				{
					return false;
				}
				i++;
				spanIndex++;
			}
			return true;
		}

		// Token: 0x06003095 RID: 12437 RVA: 0x000C476C File Offset: 0x000C296C
		private void ReadAttributes()
		{
			XmlParser.Token token;
			for (;;)
			{
				token = this.GetNextToken();
				if (token.Kind != XmlParser.TokenKind.EOF)
				{
					switch (token.Kind)
					{
					case XmlParser.TokenKind.EOF:
						return;
					case XmlParser.TokenKind.Unknown:
					case XmlParser.TokenKind.Comment:
					case XmlParser.TokenKind.LessThan:
					case XmlParser.TokenKind.Colon:
					case XmlParser.TokenKind.Equals:
					case XmlParser.TokenKind.SingleQuoteString:
					case XmlParser.TokenKind.DoubleQuoteString:
					case XmlParser.TokenKind.ProcessingInstruction:
					case XmlParser.TokenKind.LessThanSlash:
						continue;
					case XmlParser.TokenKind.GreaterThan:
					case XmlParser.TokenKind.SlashGreaterThan:
						goto IL_5D;
					case XmlParser.TokenKind.Name:
					{
						this.Undo(token);
						XmlParser.NameToken name = this.ReadNameToken().Value;
						if (this.GetNextToken().Kind != XmlParser.TokenKind.Equals)
						{
							continue;
						}
						XmlParser.Token value = this.GetNextToken();
						if (value.Kind == XmlParser.TokenKind.SingleQuoteString || value.Kind == XmlParser.TokenKind.DoubleQuoteString)
						{
							if (this.Equals(name.FirstToken.Span, "xmlns"))
							{
								if (name.HasNamespace)
								{
									this.SaveReference(false, new Span(0, 0), name.Namespace.Span, XmlParser.XmlNameReferenceKind.Xmlns, false);
									this.xmlNamespaces.Add(this, name.Name.Span, value.Span);
									this.SaveDefinition(name.Name.Span);
								}
								else
								{
									this.SaveReference(name, XmlParser.XmlNameReferenceKind.Xmlns, false);
									this.xmlNamespaces.Add(this, new Span(0, 0), value.Span);
								}
							}
							else
							{
								this.SaveReference(name, XmlParser.XmlNameReferenceKind.Attribute, false);
								if (this.xamlAttributeParser != null)
								{
									this.ParseXamlString(new Span(value.Span.Start + 1, value.Span.Length - 2));
								}
							}
							this.SaveString(value);
							continue;
						}
						continue;
					}
					}
					break;
				}
				return;
			}
			throw new InvalidOperationException();
			IL_5D:
			this.Undo(token);
		}

		// Token: 0x06003096 RID: 12438 RVA: 0x000C4928 File Offset: 0x000C2B28
		private void ParseXamlString(Span span)
		{
			if (span.Length <= 3)
			{
				return;
			}
			if (this.text[span.Start] != '{' || this.text[span.Start + 1] == '}')
			{
				return;
			}
			this.xamlAttributeParser.Parse(this.text, span);
		}

		// Token: 0x06003097 RID: 12439 RVA: 0x000C4984 File Offset: 0x000C2B84
		private XmlParser.NameToken? ReadNameToken()
		{
			XmlParser.Token first = this.GetNextToken();
			if (first.Kind != XmlParser.TokenKind.Name)
			{
				return null;
			}
			XmlParser.Token colon = this.GetNextToken();
			if (colon.Kind != XmlParser.TokenKind.Colon)
			{
				this.Undo(colon);
				return new XmlParser.NameToken?(new XmlParser.NameToken(ref first));
			}
			XmlParser.Token last = this.GetNextToken();
			if (last.Kind != XmlParser.TokenKind.Name)
			{
				this.Undo(last);
				return null;
			}
			return new XmlParser.NameToken?(new XmlParser.NameToken(ref first, ref colon, ref last));
		}

		// Token: 0x06003098 RID: 12440 RVA: 0x000C4A08 File Offset: 0x000C2C08
		private void Undo(in XmlParser.Token token)
		{
			XmlParser.Token? token2 = this.cachedToken;
			if (token2 != null)
			{
				throw new InvalidOperationException();
			}
			this.cachedToken = new XmlParser.Token?(token);
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x000C4A3C File Offset: 0x000C2C3C
		private XmlParser.Token PeekToken()
		{
			XmlParser.Token? token = this.cachedToken;
			if (token != null)
			{
				return this.cachedToken.Value;
			}
			this.cachedToken = new XmlParser.Token?(this.GetNextToken());
			return this.cachedToken.Value;
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x000C4A84 File Offset: 0x000C2C84
		private XmlParser.Token GetNextToken()
		{
			XmlParser.Token? token = this.cachedToken;
			if (token != null)
			{
				XmlParser.Token value = this.cachedToken.Value;
				this.cachedToken = null;
				return value;
			}
			return this.ReadTokenCore();
		}

		// Token: 0x0600309B RID: 12443 RVA: 0x000C4AC0 File Offset: 0x000C2CC0
		private XmlParser.Token ReadTokenCore()
		{
			this.SkipWhitespace();
			int startPos = this.textPosition;
			int c = this.NextChar();
			if (c < 0)
			{
				return new XmlParser.Token(new Span(this.text.Length, 0), XmlParser.TokenKind.EOF);
			}
			if (c == 60)
			{
				c = this.PeekChar();
				if (c == 47)
				{
					this.SkipChar();
					return new XmlParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.TokenKind.LessThanSlash);
				}
				if (c == 63)
				{
					this.SkipChar();
					return this.ReadProcessingInstruction(startPos);
				}
				if (c != 33)
				{
					return new XmlParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.TokenKind.LessThan);
				}
				this.SkipChar();
				c = this.PeekChar();
				if (c != 45)
				{
					return new XmlParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.TokenKind.Unknown);
				}
				this.SkipChar();
				c = this.PeekChar();
				if (c != 45)
				{
					return new XmlParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.TokenKind.Unknown);
				}
				this.SkipChar();
				return this.ReadComment(startPos);
			}
			else
			{
				if (c == 62)
				{
					return new XmlParser.Token(new Span(startPos, 1), XmlParser.TokenKind.GreaterThan);
				}
				if (c == 58)
				{
					return new XmlParser.Token(new Span(startPos, 1), XmlParser.TokenKind.Colon);
				}
				if (c == 61)
				{
					return new XmlParser.Token(new Span(startPos, 1), XmlParser.TokenKind.Equals);
				}
				if (c == 47)
				{
					c = this.PeekChar();
					if (c == 62)
					{
						this.SkipChar();
						return new XmlParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.TokenKind.SlashGreaterThan);
					}
					return new XmlParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.TokenKind.Unknown);
				}
				else
				{
					if (c == 39 || c == 34)
					{
						return this.ReadString(startPos, (char)c);
					}
					if (this.IsNameStartChar((char)c))
					{
						return this.ReadName(startPos);
					}
					return new XmlParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.TokenKind.Unknown);
				}
			}
		}

		// Token: 0x0600309C RID: 12444 RVA: 0x000C4C6C File Offset: 0x000C2E6C
		private XmlParser.Token ReadName(int startPos)
		{
			for (;;)
			{
				int c = this.PeekChar();
				if (c < 0 || !this.IsNameChar((char)c))
				{
					break;
				}
				this.SkipChar();
			}
			return new XmlParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.TokenKind.Name);
		}

		// Token: 0x0600309D RID: 12445 RVA: 0x000C4CAC File Offset: 0x000C2EAC
		private bool IsNameStartChar(char c)
		{
			return ('A' <= c && c <= 'Z') || c == '_' || ('a' <= c && c <= 'z') || ('À' <= c && c <= 'Ö') || ('Ø' <= c && c <= 'ö') || ('ø' <= c && c <= '˿') || ('Ͱ' <= c && c <= 'ͽ') || ('Ϳ' <= c && c <= '῿') || ('‌' <= c && c <= '‍') || ('⁰' <= c && c <= '↏') || ('Ⰰ' <= c && c <= '⿯') || ('、' <= c && c <= '퟿') || ('豈' <= c && c <= '﷏') || ('ﷰ' <= c && c <= '�');
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x000C4D9C File Offset: 0x000C2F9C
		private bool IsNameChar(char c)
		{
			return this.IsNameStartChar(c) || c == '-' || c == '.' || ('0' <= c && c <= '9') || c == '·' || ('̀' <= c && c <= 'ͯ') || ('‿' <= c && c <= '⁀');
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x000C4DF8 File Offset: 0x000C2FF8
		private XmlParser.Token ReadString(int startPos, char stringChar)
		{
			for (;;)
			{
				int c = this.NextChar();
				if (c < 0)
				{
					break;
				}
				if (c == (int)stringChar)
				{
					goto Block_1;
				}
			}
			return new XmlParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.TokenKind.Unknown);
			Block_1:
			return new XmlParser.Token(new Span(startPos, this.textPosition - startPos), (stringChar == '\'') ? XmlParser.TokenKind.SingleQuoteString : XmlParser.TokenKind.DoubleQuoteString);
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x000C4E48 File Offset: 0x000C3048
		private XmlParser.Token ReadProcessingInstruction(int startPos)
		{
			for (;;)
			{
				int c = this.NextChar();
				if (c < 0)
				{
					break;
				}
				if (c == 63)
				{
					c = this.NextChar();
					if (c < 0 || c == 62)
					{
						break;
					}
				}
			}
			return new XmlParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.TokenKind.ProcessingInstruction);
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x000C4E8C File Offset: 0x000C308C
		private XmlParser.Token ReadComment(int startPos)
		{
			for (;;)
			{
				int c = this.NextChar();
				if (c < 0)
				{
					break;
				}
				if (c == 45)
				{
					c = this.NextChar();
					if (c < 0)
					{
						break;
					}
					if (c == 45)
					{
						c = this.NextChar();
						if (c < 0 || c == 62)
						{
							break;
						}
					}
				}
			}
			return new XmlParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.TokenKind.Comment);
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x000C4EE0 File Offset: 0x000C30E0
		private void SkipWhitespace()
		{
			for (;;)
			{
				int c = this.PeekChar();
				if (c < 0 || !char.IsWhiteSpace((char)c))
				{
					break;
				}
				this.SkipChar();
			}
		}

		// Token: 0x060030A3 RID: 12451 RVA: 0x000C4F0C File Offset: 0x000C310C
		private int NextChar()
		{
			if (this.textPosition >= this.text.Length)
			{
				return -1;
			}
			string text = this.text;
			int num = this.textPosition;
			this.textPosition = num + 1;
			return (int)text[num];
		}

		// Token: 0x060030A4 RID: 12452 RVA: 0x000C4F4A File Offset: 0x000C314A
		private int PeekChar()
		{
			if (this.textPosition >= this.text.Length)
			{
				return -1;
			}
			return (int)this.text[this.textPosition];
		}

		// Token: 0x060030A5 RID: 12453 RVA: 0x000C4F72 File Offset: 0x000C3172
		private void SkipChar()
		{
			this.textPosition++;
		}

		// Token: 0x04001291 RID: 4753
		private readonly string text;

		// Token: 0x04001292 RID: 4754
		private readonly XmlParser.XamlAttributeParser xamlAttributeParser;

		// Token: 0x04001293 RID: 4755
		private readonly CodeBracesRangeFlags blockFlags;

		// Token: 0x04001294 RID: 4756
		private readonly List<XmlParser.ReferenceInfo> references;

		// Token: 0x04001295 RID: 4757
		private readonly List<CodeBracesRange> bracesInfo;

		// Token: 0x04001296 RID: 4758
		private readonly List<XmlParser.XmlNamespaceReference> xmlNamespaceReferences;

		// Token: 0x04001297 RID: 4759
		private readonly Dictionary<XmlParser.SubString, string> subStringDict;

		// Token: 0x04001298 RID: 4760
		private readonly List<int> lineSeparators;

		// Token: 0x04001299 RID: 4761
		private XmlParser.XmlNamespaces xmlNamespaces;

		// Token: 0x0400129A RID: 4762
		private int textPosition;

		// Token: 0x0400129B RID: 4763
		private int recursionCounter;

		// Token: 0x0400129C RID: 4764
		private const int MAX_RECURSION = 500;

		// Token: 0x0400129D RID: 4765
		private readonly List<XmlParser.XmlNamespaces> cachedXmlNamespaces = new List<XmlParser.XmlNamespaces>();

		// Token: 0x0400129E RID: 4766
		private XmlParser.Token? cachedToken;

		// Token: 0x02000BC5 RID: 3013
		private readonly struct ReferenceInfo
		{
			// Token: 0x170012BE RID: 4798
			// (get) Token: 0x060049C1 RID: 18881 RVA: 0x0010E0EB File Offset: 0x0010C2EB
			public Span Span { get; }

			// Token: 0x170012BF RID: 4799
			// (get) Token: 0x060049C2 RID: 18882 RVA: 0x0010E0F3 File Offset: 0x0010C2F3
			public object Reference { get; }

			// Token: 0x170012C0 RID: 4800
			// (get) Token: 0x060049C3 RID: 18883 RVA: 0x0010E0FB File Offset: 0x0010C2FB
			public bool IsDefinition { get; }

			// Token: 0x060049C4 RID: 18884 RVA: 0x0010E103 File Offset: 0x0010C303
			public ReferenceInfo(Span span, object reference, bool isDefinition)
			{
				this.Span = span;
				this.Reference = reference;
				this.IsDefinition = isDefinition;
			}
		}

		// Token: 0x02000BC6 RID: 3014
		private enum TokenKind
		{
			// Token: 0x0400224F RID: 8783
			EOF,
			// Token: 0x04002250 RID: 8784
			Unknown,
			// Token: 0x04002251 RID: 8785
			Comment,
			// Token: 0x04002252 RID: 8786
			LessThan,
			// Token: 0x04002253 RID: 8787
			GreaterThan,
			// Token: 0x04002254 RID: 8788
			Colon,
			// Token: 0x04002255 RID: 8789
			Equals,
			// Token: 0x04002256 RID: 8790
			SingleQuoteString,
			// Token: 0x04002257 RID: 8791
			DoubleQuoteString,
			// Token: 0x04002258 RID: 8792
			ProcessingInstruction,
			// Token: 0x04002259 RID: 8793
			Name,
			// Token: 0x0400225A RID: 8794
			SlashGreaterThan,
			// Token: 0x0400225B RID: 8795
			LessThanSlash
		}

		// Token: 0x02000BC7 RID: 3015
		private readonly struct Token
		{
			// Token: 0x170012C1 RID: 4801
			// (get) Token: 0x060049C5 RID: 18885 RVA: 0x0010E11A File Offset: 0x0010C31A
			public Span Span { get; }

			// Token: 0x170012C2 RID: 4802
			// (get) Token: 0x060049C6 RID: 18886 RVA: 0x0010E122 File Offset: 0x0010C322
			public XmlParser.TokenKind Kind { get; }

			// Token: 0x060049C7 RID: 18887 RVA: 0x0010E12A File Offset: 0x0010C32A
			public Token(Span span, XmlParser.TokenKind kind)
			{
				this.Span = span;
				this.Kind = kind;
			}
		}

		// Token: 0x02000BC8 RID: 3016
		private readonly struct NameToken
		{
			// Token: 0x170012C3 RID: 4803
			// (get) Token: 0x060049C8 RID: 18888 RVA: 0x0010E13C File Offset: 0x0010C33C
			public bool HasNamespace
			{
				get
				{
					return this.Namespace.Kind > XmlParser.TokenKind.EOF;
				}
			}

			// Token: 0x170012C4 RID: 4804
			// (get) Token: 0x060049C9 RID: 18889 RVA: 0x0010E15C File Offset: 0x0010C35C
			public Span Span
			{
				get
				{
					if (!this.HasNamespace)
					{
						return this.Name.Span;
					}
					return Span.FromBounds(this.Namespace.Span.Start, this.Name.Span.End);
				}
			}

			// Token: 0x170012C5 RID: 4805
			// (get) Token: 0x060049CA RID: 18890 RVA: 0x0010E1B1 File Offset: 0x0010C3B1
			public XmlParser.Token FirstToken
			{
				get
				{
					if (!this.HasNamespace)
					{
						return this.Name;
					}
					return this.Namespace;
				}
			}

			// Token: 0x170012C6 RID: 4806
			// (get) Token: 0x060049CB RID: 18891 RVA: 0x0010E1C8 File Offset: 0x0010C3C8
			public XmlParser.Token Namespace { get; }

			// Token: 0x170012C7 RID: 4807
			// (get) Token: 0x060049CC RID: 18892 RVA: 0x0010E1D0 File Offset: 0x0010C3D0
			public XmlParser.Token Colon { get; }

			// Token: 0x170012C8 RID: 4808
			// (get) Token: 0x060049CD RID: 18893 RVA: 0x0010E1D8 File Offset: 0x0010C3D8
			public XmlParser.Token Name { get; }

			// Token: 0x060049CE RID: 18894 RVA: 0x0010E1E0 File Offset: 0x0010C3E0
			public NameToken(in XmlParser.Token name)
			{
				this.Namespace = new XmlParser.Token(new Span(0, 0), XmlParser.TokenKind.EOF);
				this.Colon = new XmlParser.Token(new Span(0, 0), XmlParser.TokenKind.EOF);
				this.Name = name;
			}

			// Token: 0x060049CF RID: 18895 RVA: 0x0010E214 File Offset: 0x0010C414
			public NameToken(in XmlParser.Token @namespace, in XmlParser.Token colon, in XmlParser.Token name)
			{
				this.Namespace = @namespace;
				this.Colon = colon;
				this.Name = name;
			}
		}

		// Token: 0x02000BC9 RID: 3017
		private enum XmlNameReferenceKind
		{
			// Token: 0x04002262 RID: 8802
			Tag,
			// Token: 0x04002263 RID: 8803
			Attribute,
			// Token: 0x04002264 RID: 8804
			Resource,
			// Token: 0x04002265 RID: 8805
			RelativeSource,
			// Token: 0x04002266 RID: 8806
			Xmlns
		}

		// Token: 0x02000BCA RID: 3018
		private sealed class XmlNameTextViewerReference
		{
			// Token: 0x060049D0 RID: 18896 RVA: 0x0010E23A File Offset: 0x0010C43A
			public XmlNameTextViewerReference(XmlParser.XmlNamespaceReference nsRef, string name, XmlParser.XmlNameReferenceKind refKind)
			{
				if (nsRef == null)
				{
					throw new ArgumentNullException("nsRef");
				}
				this.nsRef = nsRef;
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				this.name = name;
				this.refKind = refKind;
			}

			// Token: 0x060049D1 RID: 18897 RVA: 0x0010E278 File Offset: 0x0010C478
			public override bool Equals(object obj)
			{
				XmlParser.XmlNameTextViewerReference other = obj as XmlParser.XmlNameTextViewerReference;
				return other != null && this.nsRef.Equals(other.nsRef) && this.name == other.name && this.refKind == other.refKind;
			}

			// Token: 0x060049D2 RID: 18898 RVA: 0x0010E2C5 File Offset: 0x0010C4C5
			public override int GetHashCode()
			{
				return this.nsRef.GetHashCode() ^ this.name.GetHashCode() ^ (int)this.refKind;
			}

			// Token: 0x04002267 RID: 8807
			private readonly XmlParser.XmlNamespaceReference nsRef;

			// Token: 0x04002268 RID: 8808
			private readonly string name;

			// Token: 0x04002269 RID: 8809
			private readonly XmlParser.XmlNameReferenceKind refKind;
		}

		// Token: 0x02000BCB RID: 3019
		private sealed class XmlNamespaceTextViewerReference
		{
			// Token: 0x170012C9 RID: 4809
			// (get) Token: 0x060049D3 RID: 18899 RVA: 0x0010E2E5 File Offset: 0x0010C4E5
			public XmlParser.XmlNamespaceReference XmlNamespaceReference { get; }

			// Token: 0x060049D4 RID: 18900 RVA: 0x0010E2ED File Offset: 0x0010C4ED
			public XmlNamespaceTextViewerReference(XmlParser.XmlNamespaceReference nsRef)
			{
				if (nsRef == null)
				{
					throw new ArgumentNullException("nsRef");
				}
				this.XmlNamespaceReference = nsRef;
			}

			// Token: 0x060049D5 RID: 18901 RVA: 0x0010E30C File Offset: 0x0010C50C
			public override bool Equals(object obj)
			{
				XmlParser.XmlNamespaceTextViewerReference other = obj as XmlParser.XmlNamespaceTextViewerReference;
				return other != null && this.XmlNamespaceReference.Equals(other.XmlNamespaceReference);
			}

			// Token: 0x060049D6 RID: 18902 RVA: 0x0010E336 File Offset: 0x0010C536
			public override int GetHashCode()
			{
				return this.XmlNamespaceReference.GetHashCode();
			}
		}

		// Token: 0x02000BCC RID: 3020
		private readonly struct SubString : IEquatable<XmlParser.SubString>
		{
			// Token: 0x060049D7 RID: 18903 RVA: 0x0010E343 File Offset: 0x0010C543
			public SubString(string text, int start, int length)
			{
				this.text = text;
				this.start = start;
				this.length = length;
			}

			// Token: 0x060049D8 RID: 18904 RVA: 0x0010E35C File Offset: 0x0010C55C
			public bool Equals(XmlParser.SubString other)
			{
				int lengthLocal = this.length;
				if (lengthLocal != other.length)
				{
					return false;
				}
				string textLocal = this.text;
				string otherTextLocal = other.text;
				int startLocal = this.start;
				int otherStartLocal = other.start;
				for (int i = 0; i < lengthLocal; i++)
				{
					if (textLocal[startLocal + i] != otherTextLocal[otherStartLocal + i])
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x060049D9 RID: 18905 RVA: 0x0010E3C2 File Offset: 0x0010C5C2
			public override bool Equals(object obj)
			{
				return obj is XmlParser.SubString && this.Equals((XmlParser.SubString)obj);
			}

			// Token: 0x060049DA RID: 18906 RVA: 0x0010E3DC File Offset: 0x0010C5DC
			public override int GetHashCode()
			{
				int h = 17;
				string textLocal = this.text;
				int startLocal = this.start;
				int lengthLocal = this.length;
				for (int i = 0; i < lengthLocal; i++)
				{
					h = 23 * h + (int)textLocal[startLocal + i];
				}
				return h;
			}

			// Token: 0x060049DB RID: 18907 RVA: 0x0010E422 File Offset: 0x0010C622
			public override string ToString()
			{
				return this.text.Substring(this.start, this.length);
			}

			// Token: 0x0400226B RID: 8811
			private readonly string text;

			// Token: 0x0400226C RID: 8812
			private readonly int start;

			// Token: 0x0400226D RID: 8813
			private readonly int length;
		}

		// Token: 0x02000BCD RID: 3021
		private sealed class XmlNamespaces
		{
			// Token: 0x060049DC RID: 18908 RVA: 0x0010E43B File Offset: 0x0010C63B
			public XmlNamespaces()
			{
				this.namespaces = new Dictionary<string, XmlParser.XmlNamespaceDefinition>(StringComparer.Ordinal);
			}

			// Token: 0x060049DD RID: 18909 RVA: 0x0010E453 File Offset: 0x0010C653
			public void Clear()
			{
				this.previous = null;
				this.namespaces.Clear();
			}

			// Token: 0x060049DE RID: 18910 RVA: 0x0010E467 File Offset: 0x0010C667
			public void Initialize(XmlParser.XmlNamespaces previous)
			{
				this.previous = previous;
			}

			// Token: 0x060049DF RID: 18911 RVA: 0x0010E470 File Offset: 0x0010C670
			public XmlParser.XmlNamespaceDefinition GetOrCreate(string xmlNsAlias)
			{
				XmlParser.XmlNamespaceDefinition def;
				for (XmlParser.XmlNamespaces curr = this; curr != null; curr = curr.previous)
				{
					if (curr.namespaces.TryGetValue(xmlNsAlias, out def))
					{
						return def;
					}
				}
				def = new XmlParser.XmlNamespaceDefinition(xmlNsAlias, "???");
				this.namespaces.Add(xmlNsAlias, def);
				return def;
			}

			// Token: 0x060049E0 RID: 18912 RVA: 0x0010E4B8 File Offset: 0x0010C6B8
			public void Add(XmlParser xmlParser, Span aliasSpan, Span quotedSpan)
			{
				new Span(quotedSpan.Start + 1, quotedSpan.Length - 2);
				XmlParser.XmlNamespaceDefinition def = new XmlParser.XmlNamespaceDefinition(xmlParser.GetSubstring(aliasSpan), xmlParser.GetSubstring(new Span(quotedSpan.Start + 1, quotedSpan.Length - 2)));
				if (!this.namespaces.ContainsKey(def.Alias))
				{
					this.namespaces.Add(def.Alias, def);
				}
			}

			// Token: 0x0400226E RID: 8814
			private XmlParser.XmlNamespaces previous;

			// Token: 0x0400226F RID: 8815
			private readonly Dictionary<string, XmlParser.XmlNamespaceDefinition> namespaces;
		}

		// Token: 0x02000BCE RID: 3022
		private sealed class XmlNamespaceDefinition
		{
			// Token: 0x170012CA RID: 4810
			// (get) Token: 0x060049E1 RID: 18913 RVA: 0x0010E52C File Offset: 0x0010C72C
			public string Alias { get; }

			// Token: 0x170012CB RID: 4811
			// (get) Token: 0x060049E2 RID: 18914 RVA: 0x0010E534 File Offset: 0x0010C734
			public string Name { get; }

			// Token: 0x060049E3 RID: 18915 RVA: 0x0010E53C File Offset: 0x0010C73C
			public XmlNamespaceDefinition(string alias, string name)
			{
				if (alias == null)
				{
					throw new ArgumentNullException("alias");
				}
				this.Alias = alias;
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				this.Name = name;
			}

			// Token: 0x060049E4 RID: 18916 RVA: 0x0010E570 File Offset: 0x0010C770
			public override bool Equals(object obj)
			{
				XmlParser.XmlNamespaceDefinition other = obj as XmlParser.XmlNamespaceDefinition;
				return other != null && this.Name == other.Name;
			}

			// Token: 0x060049E5 RID: 18917 RVA: 0x0010E59A File Offset: 0x0010C79A
			public override int GetHashCode()
			{
				return this.Name.GetHashCode();
			}
		}

		// Token: 0x02000BCF RID: 3023
		private sealed class XmlNamespaceReference : IEquatable<XmlParser.XmlNamespaceReference>
		{
			// Token: 0x170012CC RID: 4812
			// (get) Token: 0x060049E6 RID: 18918 RVA: 0x0010E5A7 File Offset: 0x0010C7A7
			public string Alias { get; }

			// Token: 0x170012CD RID: 4813
			// (get) Token: 0x060049E7 RID: 18919 RVA: 0x0010E5AF File Offset: 0x0010C7AF
			// (set) Token: 0x060049E8 RID: 18920 RVA: 0x0010E5B7 File Offset: 0x0010C7B7
			public XmlParser.XmlNamespaceDefinition Definition { get; set; }

			// Token: 0x060049E9 RID: 18921 RVA: 0x0010E5C0 File Offset: 0x0010C7C0
			public XmlNamespaceReference(string alias)
			{
				if (alias == null)
				{
					throw new ArgumentNullException("alias");
				}
				this.Alias = alias;
			}

			// Token: 0x060049EA RID: 18922 RVA: 0x0010E5DE File Offset: 0x0010C7DE
			public bool Equals([AllowNull] XmlParser.XmlNamespaceReference other)
			{
				return object.Equals(this.Definition, (other != null) ? other.Definition : null);
			}

			// Token: 0x060049EB RID: 18923 RVA: 0x0010E5F7 File Offset: 0x0010C7F7
			public override bool Equals(object obj)
			{
				return obj is XmlParser.XmlNamespaceReference && this.Equals((XmlParser.XmlNamespaceReference)obj);
			}

			// Token: 0x060049EC RID: 18924 RVA: 0x0010E60F File Offset: 0x0010C80F
			public override int GetHashCode()
			{
				XmlParser.XmlNamespaceDefinition definition = this.Definition;
				if (definition == null)
				{
					return 0;
				}
				return definition.GetHashCode();
			}
		}

		// Token: 0x02000BD0 RID: 3024
		[ExportDocumentViewerToolTipProvider]
		private sealed class DocumentViewerToolTipProvider : IDocumentViewerToolTipProvider
		{
			// Token: 0x060049ED RID: 18925 RVA: 0x0010E624 File Offset: 0x0010C824
			public object Create(IDocumentViewerToolTipProviderContext context, object @ref)
			{
				XmlParser.XmlNamespaceTextViewerReference nsRef = @ref as XmlParser.XmlNamespaceTextViewerReference;
				if (nsRef != null)
				{
					return XmlParser.DocumentViewerToolTipProvider.Create(context, nsRef);
				}
				return null;
			}

			// Token: 0x060049EE RID: 18926 RVA: 0x0010E644 File Offset: 0x0010C844
			private static object Create(IDocumentViewerToolTipProviderContext context, XmlParser.XmlNamespaceTextViewerReference nsRef)
			{
				ICodeToolTipProvider provider = context.Create();
				provider.Image = new ImageReference?(DsImages.Namespace);
				XmlParser.XmlNamespaceDefinition definition = nsRef.XmlNamespaceReference.Definition;
				string origName = ((definition != null) ? definition.Name : null) ?? string.Empty;
				string name = origName;
				if (name.StartsWith("clr-namespace:"))
				{
					name = name.Substring("clr-namespace:".Length);
					string assemblyName;
					string @namespace;
					XmlParser.DocumentViewerToolTipProvider.ParseClrNamespace(name, out assemblyName, out @namespace);
					if (assemblyName == null && @namespace == null)
					{
						provider.Output.Write(origName);
					}
					else
					{
						if (!string.IsNullOrEmpty(@namespace))
						{
							provider.Output.WriteNamespace(@namespace);
						}
						if (!string.IsNullOrEmpty(assemblyName))
						{
							if (!string.IsNullOrEmpty(@namespace))
							{
								provider.Output.WriteLine<ICodeToolTipWriter>();
							}
							provider.Output.Write(BoxedTextColor.Assembly, assemblyName);
						}
					}
				}
				else
				{
					provider.Output.Write(name);
				}
				return provider.Create();
			}

			// Token: 0x060049EF RID: 18927 RVA: 0x0010E724 File Offset: 0x0010C924
			private static void ParseClrNamespace(string name, out string assemblyName, out string @namespace)
			{
				assemblyName = null;
				@namespace = null;
				string[] array = name.Split(new char[]
				{
					';'
				}, StringSplitOptions.RemoveEmptyEntries);
				for (int i = 0; i < array.Length; i++)
				{
					string[] kv = array[i].Split(new char[]
					{
						'='
					}, StringSplitOptions.None);
					if (kv.Length == 1)
					{
						@namespace = kv[0];
					}
					else if (kv.Length == 2 && kv[0] == "assembly")
					{
						assemblyName = kv[1];
					}
				}
			}
		}

		// Token: 0x02000BD1 RID: 3025
		private sealed class XamlAttributeParser
		{
			// Token: 0x060049F1 RID: 18929 RVA: 0x0010E79C File Offset: 0x0010C99C
			public XamlAttributeParser(XmlParser owner)
			{
				if (owner == null)
				{
					throw new ArgumentNullException("owner");
				}
				this.owner = owner;
			}

			// Token: 0x060049F2 RID: 18930 RVA: 0x0010E7BC File Offset: 0x0010C9BC
			public void Parse(string text, Span span)
			{
				this.text = text;
				this.textPosition = span.Start;
				this.textEnd = span.End;
				this.recursionCounter = 0;
				XmlParser.XamlAttributeParser.Token token = this.GetNextToken();
				if (token.Kind == XmlParser.XamlAttributeParser.TokenKind.OpenCurlyBrace)
				{
					this.ReadMarkupExtension(token);
				}
			}

			// Token: 0x060049F3 RID: 18931 RVA: 0x0010E80A File Offset: 0x0010CA0A
			private void Error()
			{
				this.textPosition = this.textEnd;
				this.GetNextToken();
			}

			// Token: 0x060049F4 RID: 18932 RVA: 0x0010E820 File Offset: 0x0010CA20
			private void SaveReference(in XmlParser.XamlAttributeParser.NameToken name, XmlParser.XmlNameReferenceKind refKind)
			{
				this.owner.SaveReference(name.HasNamespace, name.Namespace.Span, name.Name.Span, refKind, false);
			}

			// Token: 0x060049F5 RID: 18933 RVA: 0x0010E85C File Offset: 0x0010CA5C
			private XmlParser.XamlAttributeParser.MarkupExtensionKind GetMarkupExtensionKind(in XmlParser.XamlAttributeParser.NameToken name)
			{
				if (name.HasNamespace)
				{
					if (this.owner.Equals(name.Namespace.Span, "x"))
					{
						if (this.owner.Equals(name.Name.Span, "Type"))
						{
							return XmlParser.XamlAttributeParser.MarkupExtensionKind.TypeParam;
						}
						if (this.owner.Equals(name.Name.Span, "Static"))
						{
							return XmlParser.XamlAttributeParser.MarkupExtensionKind.TypeParam;
						}
					}
				}
				else
				{
					if (this.owner.Equals(name.Name.Span, "Binding"))
					{
						return XmlParser.XamlAttributeParser.MarkupExtensionKind.PropertyParam;
					}
					if (this.owner.Equals(name.Name.Span, "TemplateBinding"))
					{
						return XmlParser.XamlAttributeParser.MarkupExtensionKind.PropertyParam;
					}
					if (this.owner.Equals(name.Name.Span, "DynamicResource"))
					{
						return XmlParser.XamlAttributeParser.MarkupExtensionKind.ResourceParam;
					}
					if (this.owner.Equals(name.Name.Span, "StaticResource"))
					{
						return XmlParser.XamlAttributeParser.MarkupExtensionKind.ResourceParam;
					}
					if (this.owner.Equals(name.Name.Span, "RelativeSource"))
					{
						return XmlParser.XamlAttributeParser.MarkupExtensionKind.RelativeSource;
					}
				}
				return XmlParser.XamlAttributeParser.MarkupExtensionKind.Unknown;
			}

			// Token: 0x060049F6 RID: 18934 RVA: 0x0010E988 File Offset: 0x0010CB88
			private void ReadMarkupExtension(in XmlParser.XamlAttributeParser.Token openCurlyBraceToken)
			{
				int num = this.recursionCounter + 1;
				this.recursionCounter = num;
				if (num > 50)
				{
					this.Error();
					return;
				}
				try
				{
					XmlParser.XamlAttributeParser.NameToken? markupExtName = this.ReadNameToken();
					if (markupExtName != null)
					{
						XmlParser.XamlAttributeParser.NameToken value = markupExtName.Value;
						this.SaveReference(value, XmlParser.XmlNameReferenceKind.Tag);
						value = markupExtName.Value;
						XmlParser.XamlAttributeParser.MarkupExtensionKind markupKind = this.GetMarkupExtensionKind(value);
						int counter = 0;
						XmlParser.XamlAttributeParser.Token token;
						for (;;)
						{
							token = this.GetNextToken();
							if (token.Kind == XmlParser.XamlAttributeParser.TokenKind.EOF)
							{
								break;
							}
							if (token.Kind == XmlParser.XamlAttributeParser.TokenKind.CloseCurlyBrace)
							{
								goto Block_6;
							}
							XmlParser.XamlAttributeParser.TokenKind kind = token.Kind;
							if (kind != XmlParser.XamlAttributeParser.TokenKind.OpenCurlyBrace)
							{
								if (kind == XmlParser.XamlAttributeParser.TokenKind.Name)
								{
									this.Undo(token);
									XmlParser.XamlAttributeParser.NameToken name = this.ReadNameToken().Value;
									this.SkipNamesAndPeriods();
									if (this.PeekToken().Kind != XmlParser.XamlAttributeParser.TokenKind.Equals)
									{
										switch (markupKind)
										{
										case XmlParser.XamlAttributeParser.MarkupExtensionKind.Unknown:
											if (name.HasNamespace)
											{
												this.SaveReference(name, XmlParser.XmlNameReferenceKind.Tag);
												goto IL_1AA;
											}
											this.SaveReference(name, XmlParser.XmlNameReferenceKind.Attribute);
											goto IL_1AA;
										case XmlParser.XamlAttributeParser.MarkupExtensionKind.TypeParam:
											if (counter == 0)
											{
												this.SaveReference(name, XmlParser.XmlNameReferenceKind.Tag);
												goto IL_1AA;
											}
											this.SaveReference(name, XmlParser.XmlNameReferenceKind.Attribute);
											goto IL_1AA;
										case XmlParser.XamlAttributeParser.MarkupExtensionKind.PropertyParam:
											this.SaveReference(name, XmlParser.XmlNameReferenceKind.Attribute);
											goto IL_1AA;
										case XmlParser.XamlAttributeParser.MarkupExtensionKind.ResourceParam:
											if (counter == 0)
											{
												this.SaveReference(name, XmlParser.XmlNameReferenceKind.Resource);
												goto IL_1AA;
											}
											this.SaveReference(name, XmlParser.XmlNameReferenceKind.Attribute);
											goto IL_1AA;
										case XmlParser.XamlAttributeParser.MarkupExtensionKind.RelativeSource:
											if (counter == 0)
											{
												this.SaveReference(name, XmlParser.XmlNameReferenceKind.RelativeSource);
												goto IL_1AA;
											}
											this.SaveReference(name, XmlParser.XmlNameReferenceKind.Attribute);
											goto IL_1AA;
										}
										goto Block_10;
									}
									this.GetNextToken();
									this.SkipNamesAndPeriods();
									this.SaveReference(name, XmlParser.XmlNameReferenceKind.Attribute);
								}
							}
							else
							{
								this.ReadMarkupExtension(token);
							}
							IL_1AA:
							counter++;
						}
						return;
						Block_6:
						this.owner.SaveBraceInfo(openCurlyBraceToken.Span, token.Span, CodeBracesRangeFlags.OtherBlockBraces);
						return;
						Block_10:
						throw new InvalidOperationException();
					}
					this.Error();
				}
				finally
				{
					this.recursionCounter--;
				}
			}

			// Token: 0x060049F7 RID: 18935 RVA: 0x0010EB78 File Offset: 0x0010CD78
			private void SkipNamesAndPeriods()
			{
				for (;;)
				{
					XmlParser.XamlAttributeParser.Token token = this.PeekToken();
					if (token.Kind == XmlParser.XamlAttributeParser.TokenKind.Period)
					{
						this.GetNextToken();
					}
					else
					{
						if (token.Kind != XmlParser.XamlAttributeParser.TokenKind.Name)
						{
							break;
						}
						this.ReadNameToken();
					}
				}
			}

			// Token: 0x060049F8 RID: 18936 RVA: 0x0010EBB4 File Offset: 0x0010CDB4
			private XmlParser.XamlAttributeParser.NameToken? ReadNameToken()
			{
				XmlParser.XamlAttributeParser.Token first = this.GetNextToken();
				if (first.Kind != XmlParser.XamlAttributeParser.TokenKind.Name)
				{
					return null;
				}
				XmlParser.XamlAttributeParser.Token colon = this.GetNextToken();
				if (colon.Kind != XmlParser.XamlAttributeParser.TokenKind.Colon)
				{
					this.Undo(colon);
					return new XmlParser.XamlAttributeParser.NameToken?(new XmlParser.XamlAttributeParser.NameToken(ref first));
				}
				XmlParser.XamlAttributeParser.Token last = this.GetNextToken();
				if (last.Kind != XmlParser.XamlAttributeParser.TokenKind.Name)
				{
					this.Undo(last);
					return null;
				}
				return new XmlParser.XamlAttributeParser.NameToken?(new XmlParser.XamlAttributeParser.NameToken(ref first, ref colon, ref last));
			}

			// Token: 0x060049F9 RID: 18937 RVA: 0x0010EC38 File Offset: 0x0010CE38
			private void Undo(in XmlParser.XamlAttributeParser.Token token)
			{
				XmlParser.XamlAttributeParser.Token? token2 = this.cachedToken;
				if (token2 != null)
				{
					throw new InvalidOperationException();
				}
				this.cachedToken = new XmlParser.XamlAttributeParser.Token?(token);
			}

			// Token: 0x060049FA RID: 18938 RVA: 0x0010EC6C File Offset: 0x0010CE6C
			private XmlParser.XamlAttributeParser.Token PeekToken()
			{
				XmlParser.XamlAttributeParser.Token? token = this.cachedToken;
				if (token != null)
				{
					return this.cachedToken.Value;
				}
				this.cachedToken = new XmlParser.XamlAttributeParser.Token?(this.GetNextToken());
				return this.cachedToken.Value;
			}

			// Token: 0x060049FB RID: 18939 RVA: 0x0010ECB4 File Offset: 0x0010CEB4
			private XmlParser.XamlAttributeParser.Token GetNextToken()
			{
				XmlParser.XamlAttributeParser.Token? token = this.cachedToken;
				if (token != null)
				{
					XmlParser.XamlAttributeParser.Token value = this.cachedToken.Value;
					this.cachedToken = null;
					return value;
				}
				return this.ReadTokenCore();
			}

			// Token: 0x060049FC RID: 18940 RVA: 0x0010ECF0 File Offset: 0x0010CEF0
			private XmlParser.XamlAttributeParser.Token ReadTokenCore()
			{
				this.SkipWhitespace();
				int startPos = this.textPosition;
				int c = this.NextChar();
				if (c < 0)
				{
					return new XmlParser.XamlAttributeParser.Token(new Span(this.text.Length, 0), XmlParser.XamlAttributeParser.TokenKind.EOF);
				}
				if (c == 123)
				{
					return new XmlParser.XamlAttributeParser.Token(new Span(startPos, 1), XmlParser.XamlAttributeParser.TokenKind.OpenCurlyBrace);
				}
				if (c == 125)
				{
					return new XmlParser.XamlAttributeParser.Token(new Span(startPos, 1), XmlParser.XamlAttributeParser.TokenKind.CloseCurlyBrace);
				}
				if (c == 58)
				{
					return new XmlParser.XamlAttributeParser.Token(new Span(startPos, 1), XmlParser.XamlAttributeParser.TokenKind.Colon);
				}
				if (c == 44)
				{
					return new XmlParser.XamlAttributeParser.Token(new Span(startPos, 1), XmlParser.XamlAttributeParser.TokenKind.Comma);
				}
				if (c == 46)
				{
					return new XmlParser.XamlAttributeParser.Token(new Span(startPos, 1), XmlParser.XamlAttributeParser.TokenKind.Period);
				}
				if (c == 61)
				{
					return new XmlParser.XamlAttributeParser.Token(new Span(startPos, 1), XmlParser.XamlAttributeParser.TokenKind.Equals);
				}
				if (this.IsNameStartChar((char)c))
				{
					return this.ReadName(startPos);
				}
				return new XmlParser.XamlAttributeParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.XamlAttributeParser.TokenKind.Unknown);
			}

			// Token: 0x060049FD RID: 18941 RVA: 0x0010EDC8 File Offset: 0x0010CFC8
			private XmlParser.XamlAttributeParser.Token ReadName(int startPos)
			{
				for (;;)
				{
					int c = this.PeekChar();
					if (c < 0 || !this.IsNameChar((char)c))
					{
						break;
					}
					this.SkipChar();
				}
				return new XmlParser.XamlAttributeParser.Token(new Span(startPos, this.textPosition - startPos), XmlParser.XamlAttributeParser.TokenKind.Name);
			}

			// Token: 0x060049FE RID: 18942 RVA: 0x0010EE06 File Offset: 0x0010D006
			private bool IsNameStartChar(char c)
			{
				return char.IsLetter(c) || c == '_';
			}

			// Token: 0x060049FF RID: 18943 RVA: 0x0010EE17 File Offset: 0x0010D017
			private bool IsNameChar(char c)
			{
				return char.IsLetterOrDigit(c) || c == '_';
			}

			// Token: 0x06004A00 RID: 18944 RVA: 0x0010EE28 File Offset: 0x0010D028
			private void SkipWhitespace()
			{
				for (;;)
				{
					int c = this.PeekChar();
					if (c < 0 || !char.IsWhiteSpace((char)c))
					{
						break;
					}
					this.SkipChar();
				}
			}

			// Token: 0x06004A01 RID: 18945 RVA: 0x0010EE54 File Offset: 0x0010D054
			private int NextChar()
			{
				if (this.textPosition >= this.textEnd)
				{
					return -1;
				}
				string text = this.text;
				int num = this.textPosition;
				this.textPosition = num + 1;
				return (int)text[num];
			}

			// Token: 0x06004A02 RID: 18946 RVA: 0x0010EE8D File Offset: 0x0010D08D
			private int PeekChar()
			{
				if (this.textPosition >= this.textEnd)
				{
					return -1;
				}
				return (int)this.text[this.textPosition];
			}

			// Token: 0x06004A03 RID: 18947 RVA: 0x0010EEB0 File Offset: 0x0010D0B0
			private void SkipChar()
			{
				this.textPosition++;
			}

			// Token: 0x04002274 RID: 8820
			private readonly XmlParser owner;

			// Token: 0x04002275 RID: 8821
			private string text;

			// Token: 0x04002276 RID: 8822
			private int textPosition;

			// Token: 0x04002277 RID: 8823
			private int textEnd;

			// Token: 0x04002278 RID: 8824
			private const int MAX_RECURSION = 50;

			// Token: 0x04002279 RID: 8825
			private int recursionCounter;

			// Token: 0x0400227A RID: 8826
			private XmlParser.XamlAttributeParser.Token? cachedToken;

			// Token: 0x02000C9C RID: 3228
			private enum TokenKind
			{
				// Token: 0x0400249A RID: 9370
				EOF,
				// Token: 0x0400249B RID: 9371
				Unknown,
				// Token: 0x0400249C RID: 9372
				OpenCurlyBrace,
				// Token: 0x0400249D RID: 9373
				CloseCurlyBrace,
				// Token: 0x0400249E RID: 9374
				Colon,
				// Token: 0x0400249F RID: 9375
				Comma,
				// Token: 0x040024A0 RID: 9376
				Period,
				// Token: 0x040024A1 RID: 9377
				Equals,
				// Token: 0x040024A2 RID: 9378
				Name
			}

			// Token: 0x02000C9D RID: 3229
			private enum MarkupExtensionKind
			{
				// Token: 0x040024A4 RID: 9380
				Unknown,
				// Token: 0x040024A5 RID: 9381
				TypeParam,
				// Token: 0x040024A6 RID: 9382
				PropertyParam,
				// Token: 0x040024A7 RID: 9383
				ResourceParam,
				// Token: 0x040024A8 RID: 9384
				RelativeSource
			}

			// Token: 0x02000C9E RID: 3230
			private readonly struct Token
			{
				// Token: 0x17001375 RID: 4981
				// (get) Token: 0x06004D84 RID: 19844 RVA: 0x0011656B File Offset: 0x0011476B
				public Span Span { get; }

				// Token: 0x17001376 RID: 4982
				// (get) Token: 0x06004D85 RID: 19845 RVA: 0x00116573 File Offset: 0x00114773
				public XmlParser.XamlAttributeParser.TokenKind Kind { get; }

				// Token: 0x06004D86 RID: 19846 RVA: 0x0011657B File Offset: 0x0011477B
				public Token(Span span, XmlParser.XamlAttributeParser.TokenKind kind)
				{
					this.Span = span;
					this.Kind = kind;
				}
			}

			// Token: 0x02000C9F RID: 3231
			private readonly struct NameToken
			{
				// Token: 0x17001377 RID: 4983
				// (get) Token: 0x06004D87 RID: 19847 RVA: 0x0011658C File Offset: 0x0011478C
				public bool HasNamespace
				{
					get
					{
						return this.Namespace.Kind > XmlParser.XamlAttributeParser.TokenKind.EOF;
					}
				}

				// Token: 0x17001378 RID: 4984
				// (get) Token: 0x06004D88 RID: 19848 RVA: 0x001165AC File Offset: 0x001147AC
				public Span Span
				{
					get
					{
						if (!this.HasNamespace)
						{
							return this.Name.Span;
						}
						return Span.FromBounds(this.Namespace.Span.Start, this.Name.Span.End);
					}
				}

				// Token: 0x17001379 RID: 4985
				// (get) Token: 0x06004D89 RID: 19849 RVA: 0x00116601 File Offset: 0x00114801
				public XmlParser.XamlAttributeParser.Token FirstToken
				{
					get
					{
						if (!this.HasNamespace)
						{
							return this.Name;
						}
						return this.Namespace;
					}
				}

				// Token: 0x1700137A RID: 4986
				// (get) Token: 0x06004D8A RID: 19850 RVA: 0x00116618 File Offset: 0x00114818
				public XmlParser.XamlAttributeParser.Token Namespace { get; }

				// Token: 0x1700137B RID: 4987
				// (get) Token: 0x06004D8B RID: 19851 RVA: 0x00116620 File Offset: 0x00114820
				public XmlParser.XamlAttributeParser.Token Colon { get; }

				// Token: 0x1700137C RID: 4988
				// (get) Token: 0x06004D8C RID: 19852 RVA: 0x00116628 File Offset: 0x00114828
				public XmlParser.XamlAttributeParser.Token Name { get; }

				// Token: 0x06004D8D RID: 19853 RVA: 0x00116630 File Offset: 0x00114830
				public NameToken(in XmlParser.XamlAttributeParser.Token name)
				{
					this.Namespace = new XmlParser.XamlAttributeParser.Token(new Span(0, 0), XmlParser.XamlAttributeParser.TokenKind.EOF);
					this.Colon = new XmlParser.XamlAttributeParser.Token(new Span(0, 0), XmlParser.XamlAttributeParser.TokenKind.EOF);
					this.Name = name;
				}

				// Token: 0x06004D8E RID: 19854 RVA: 0x00116664 File Offset: 0x00114864
				public NameToken(in XmlParser.XamlAttributeParser.Token @namespace, in XmlParser.XamlAttributeParser.Token colon, in XmlParser.XamlAttributeParser.Token name)
				{
					this.Namespace = @namespace;
					this.Colon = colon;
					this.Name = name;
				}
			}
		}
	}
}
