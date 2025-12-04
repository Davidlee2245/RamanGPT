using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Xaml.Schema;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000C0 RID: 192
	internal class GenericTypeNameParser
	{
		// Token: 0x06000871 RID: 2161 RVA: 0x00036D1B File Offset: 0x00035B1B
		public GenericTypeNameParser(Func<string, string> prefixResolver)
		{
			this._prefixResolver = prefixResolver;
		}

		// Token: 0x06000872 RID: 2162 RVA: 0x00036D2C File Offset: 0x00035B2C
		public static XamlTypeName ParseIfTrivalName(string text, Func<string, string> prefixResolver, out string error)
		{
			int num = text.IndexOf('(');
			int num2 = text.IndexOf('[');
			if (num != -1 || num2 != -1)
			{
				error = string.Empty;
				return null;
			}
			error = string.Empty;
			string text2;
			string name;
			if (!XamlQualifiedName.Parse(text, out text2, out name))
			{
				error = SR.Get("InvalidTypeString", new object[]
				{
					text
				});
				return null;
			}
			string text3 = prefixResolver(text2);
			if (string.IsNullOrEmpty(text3))
			{
				error = SR.Get("PrefixNotFound", new object[]
				{
					text2
				});
				return null;
			}
			return new XamlTypeName(text3, name);
		}

		// Token: 0x06000873 RID: 2163 RVA: 0x00036DB4 File Offset: 0x00035BB4
		public XamlTypeName ParseName(string text, out string error)
		{
			error = string.Empty;
			this._scanner = new GenericTypeNameScanner(text);
			this._inputText = text;
			this.StartStack();
			try
			{
				this._scanner.Read();
				this.P_XamlTypeName();
				if (this._scanner.Token != GenericTypeNameScannerToken.NONE)
				{
					this.ThrowOnBadInput();
				}
			}
			catch (GenericTypeNameParser.TypeNameParserException ex)
			{
				error = ex.Message;
			}
			XamlTypeName result = null;
			if (string.IsNullOrEmpty(error))
			{
				result = this.CollectNameFromStack();
			}
			return result;
		}

		// Token: 0x06000874 RID: 2164 RVA: 0x00036E38 File Offset: 0x00035C38
		public IList<XamlTypeName> ParseList(string text, out string error)
		{
			this._scanner = new GenericTypeNameScanner(text);
			this._inputText = text;
			this.StartStack();
			error = string.Empty;
			try
			{
				this._scanner.Read();
				this.P_XamlTypeNameList();
				if (this._scanner.Token != GenericTypeNameScannerToken.NONE)
				{
					this.ThrowOnBadInput();
				}
			}
			catch (GenericTypeNameParser.TypeNameParserException ex)
			{
				error = ex.Message;
			}
			IList<XamlTypeName> result = null;
			if (string.IsNullOrEmpty(error))
			{
				result = this.CollectNameListFromStack();
			}
			return result;
		}

		// Token: 0x06000875 RID: 2165 RVA: 0x00036EBC File Offset: 0x00035CBC
		private void P_XamlTypeName()
		{
			if (this._scanner.Token != GenericTypeNameScannerToken.NAME)
			{
				this.ThrowOnBadInput();
			}
			this.P_SimpleTypeName();
			if (this._scanner.Token == GenericTypeNameScannerToken.OPEN)
			{
				this.P_TypeParameters();
			}
			if (this._scanner.Token == GenericTypeNameScannerToken.SUBSCRIPT)
			{
				this.P_RepeatingSubscript();
			}
			this.Callout_EndOfType();
		}

		// Token: 0x06000876 RID: 2166 RVA: 0x00036F14 File Offset: 0x00035D14
		private void P_SimpleTypeName()
		{
			string prefix = string.Empty;
			string multiCharTokenText = this._scanner.MultiCharTokenText;
			this._scanner.Read();
			if (this._scanner.Token == GenericTypeNameScannerToken.COLON)
			{
				prefix = multiCharTokenText;
				this._scanner.Read();
				if (this._scanner.Token != GenericTypeNameScannerToken.NAME)
				{
					this.ThrowOnBadInput();
				}
				multiCharTokenText = this._scanner.MultiCharTokenText;
				this._scanner.Read();
			}
			this.Callout_FoundName(prefix, multiCharTokenText);
		}

		// Token: 0x06000877 RID: 2167 RVA: 0x00036F8C File Offset: 0x00035D8C
		private void P_TypeParameters()
		{
			this._scanner.Read();
			this.P_XamlTypeNameList();
			if (this._scanner.Token != GenericTypeNameScannerToken.CLOSE)
			{
				this.ThrowOnBadInput();
			}
			this._scanner.Read();
		}

		// Token: 0x06000878 RID: 2168 RVA: 0x00036FBE File Offset: 0x00035DBE
		private void P_XamlTypeNameList()
		{
			this.P_XamlTypeName();
			while (this._scanner.Token == GenericTypeNameScannerToken.COMMA)
			{
				this.P_NameListExt();
			}
		}

		// Token: 0x06000879 RID: 2169 RVA: 0x00036FDC File Offset: 0x00035DDC
		private void P_NameListExt()
		{
			this._scanner.Read();
			this.P_XamlTypeName();
		}

		// Token: 0x0600087A RID: 2170 RVA: 0x00036FEF File Offset: 0x00035DEF
		private void P_RepeatingSubscript()
		{
			do
			{
				this.Callout_Subscript(this._scanner.MultiCharTokenText);
				this._scanner.Read();
			}
			while (this._scanner.Token == GenericTypeNameScannerToken.SUBSCRIPT);
		}

		// Token: 0x0600087B RID: 2171 RVA: 0x0003701B File Offset: 0x00035E1B
		private void ThrowOnBadInput()
		{
			throw new GenericTypeNameParser.TypeNameParserException(SR.Get("InvalidCharInTypeName", new object[]
			{
				this._scanner.ErrorCurrentChar,
				this._inputText
			}));
		}

		// Token: 0x0600087C RID: 2172 RVA: 0x00037050 File Offset: 0x00035E50
		private void StartStack()
		{
			this._stack = new Stack<TypeNameFrame>();
			TypeNameFrame item = new TypeNameFrame();
			this._stack.Push(item);
		}

		// Token: 0x0600087D RID: 2173 RVA: 0x0003707C File Offset: 0x00035E7C
		private void Callout_FoundName(string prefix, string name)
		{
			TypeNameFrame typeNameFrame = new TypeNameFrame();
			typeNameFrame.Name = name;
			string text = this._prefixResolver(prefix);
			TypeNameFrame typeNameFrame2 = typeNameFrame;
			string text2 = text;
			if (text2 == null)
			{
				throw new GenericTypeNameParser.TypeNameParserException(SR.Get("PrefixNotFound", new object[]
				{
					prefix
				}));
			}
			typeNameFrame2.Namespace = text2;
			this._stack.Push(typeNameFrame);
		}

		// Token: 0x0600087E RID: 2174 RVA: 0x000370D4 File Offset: 0x00035ED4
		private void Callout_EndOfType()
		{
			TypeNameFrame typeNameFrame = this._stack.Pop();
			XamlTypeName item = new XamlTypeName(typeNameFrame.Namespace, typeNameFrame.Name, typeNameFrame.TypeArgs);
			typeNameFrame = this._stack.Peek();
			if (typeNameFrame.TypeArgs == null)
			{
				typeNameFrame.AllocateTypeArgs();
			}
			typeNameFrame.TypeArgs.Add(item);
		}

		// Token: 0x0600087F RID: 2175 RVA: 0x0003712B File Offset: 0x00035F2B
		private void Callout_Subscript(string subscript)
		{
			TypeNameFrame typeNameFrame = this._stack.Peek();
			typeNameFrame.Name += subscript;
		}

		// Token: 0x06000880 RID: 2176 RVA: 0x0003714C File Offset: 0x00035F4C
		private XamlTypeName CollectNameFromStack()
		{
			if (this._stack.Count != 1)
			{
				throw new GenericTypeNameParser.TypeNameParserException(SR.Get("InvalidTypeString", new object[]
				{
					this._inputText
				}));
			}
			TypeNameFrame typeNameFrame = this._stack.Peek();
			if (typeNameFrame.TypeArgs.Count != 1)
			{
				throw new GenericTypeNameParser.TypeNameParserException(SR.Get("InvalidTypeString", new object[]
				{
					this._inputText
				}));
			}
			return typeNameFrame.TypeArgs[0];
		}

		// Token: 0x06000881 RID: 2177 RVA: 0x000371CB File Offset: 0x00035FCB
		private IList<XamlTypeName> CollectNameListFromStack()
		{
			if (this._stack.Count != 1)
			{
				throw new GenericTypeNameParser.TypeNameParserException(SR.Get("InvalidTypeString", new object[]
				{
					this._inputText
				}));
			}
			return this._stack.Peek().TypeArgs;
		}

		// Token: 0x040003F0 RID: 1008
		private GenericTypeNameScanner _scanner;

		// Token: 0x040003F1 RID: 1009
		private string _inputText;

		// Token: 0x040003F2 RID: 1010
		private Func<string, string> _prefixResolver;

		// Token: 0x040003F3 RID: 1011
		private Stack<TypeNameFrame> _stack;

		// Token: 0x02000141 RID: 321
		[Serializable]
		private class TypeNameParserException : Exception
		{
			// Token: 0x06000D82 RID: 3458 RVA: 0x00020803 File Offset: 0x0001F603
			public TypeNameParserException(string message) : base(message)
			{
			}

			// Token: 0x06000D83 RID: 3459 RVA: 0x00045347 File Offset: 0x00044147
			protected TypeNameParserException(SerializationInfo si, StreamingContext sc) : base(si, sc)
			{
			}
		}
	}
}
