using System;
using System.Collections.Generic;
using System.Text;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000043 RID: 67
	[FriendAccessAllowed]
	internal sealed class ContentType
	{
		// Token: 0x0600036F RID: 879 RVA: 0x000302E0 File Offset: 0x0002E8E0
		internal ContentType(string contentType)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			if (string.CompareOrdinal(contentType, string.Empty) == 0)
			{
				this._contentType = string.Empty;
			}
			else
			{
				if (ContentType.IsLinearWhiteSpaceChar(contentType[0]) || ContentType.IsLinearWhiteSpaceChar(contentType[contentType.Length - 1]))
				{
					throw new ArgumentException(SR.Get("ContentTypeCannotHaveLeadingTrailingLWS"));
				}
				ContentType.ValidateCarriageReturns(contentType);
				int num = contentType.IndexOf(';');
				if (num == -1)
				{
					this.ParseTypeAndSubType(contentType);
				}
				else
				{
					this.ParseTypeAndSubType(contentType.Substring(0, num));
					this.ParseParameterAndValue(contentType.Substring(num));
				}
			}
			this._originalString = contentType;
			this._isInitialized = true;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000370 RID: 880 RVA: 0x000303A9 File Offset: 0x0002E9A9
		internal string TypeComponent
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000371 RID: 881 RVA: 0x000303B1 File Offset: 0x0002E9B1
		internal string SubTypeComponent
		{
			get
			{
				return this._subType;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000372 RID: 882 RVA: 0x000303B9 File Offset: 0x0002E9B9
		internal Dictionary<string, string>.Enumerator ParameterValuePairs
		{
			get
			{
				this.EnsureParameterDictionary();
				return this._parameterDictionary.GetEnumerator();
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000373 RID: 883 RVA: 0x000303CC File Offset: 0x0002E9CC
		internal static ContentType Empty
		{
			get
			{
				return ContentType._emptyContentType;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000374 RID: 884 RVA: 0x000303D3 File Offset: 0x0002E9D3
		internal string OriginalString
		{
			get
			{
				return this._originalString;
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x000303DB File Offset: 0x0002E9DB
		internal bool AreTypeAndSubTypeEqual(ContentType contentType)
		{
			return this.AreTypeAndSubTypeEqual(contentType, false);
		}

		// Token: 0x06000376 RID: 886 RVA: 0x000303E8 File Offset: 0x0002E9E8
		internal bool AreTypeAndSubTypeEqual(ContentType contentType, bool allowParameterValuePairs)
		{
			bool result = false;
			if (contentType != null)
			{
				if (!allowParameterValuePairs)
				{
					if (this._parameterDictionary != null && this._parameterDictionary.Count > 0)
					{
						return false;
					}
					Dictionary<string, string>.Enumerator parameterValuePairs = contentType.ParameterValuePairs;
					parameterValuePairs.MoveNext();
					KeyValuePair<string, string> keyValuePair = parameterValuePairs.Current;
					if (keyValuePair.Key != null)
					{
						return false;
					}
				}
				result = (string.Compare(this._type, contentType.TypeComponent, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(this._subType, contentType.SubTypeComponent, StringComparison.OrdinalIgnoreCase) == 0);
			}
			return result;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x00030468 File Offset: 0x0002EA68
		public override string ToString()
		{
			if (this._contentType == null)
			{
				if (!this._isInitialized)
				{
					return string.Empty;
				}
				StringBuilder stringBuilder = new StringBuilder(this._type);
				stringBuilder.Append(ContentType._forwardSlashSeparator[0]);
				stringBuilder.Append(this._subType);
				if (this._parameterDictionary != null && this._parameterDictionary.Count > 0)
				{
					foreach (string text in this._parameterDictionary.Keys)
					{
						stringBuilder.Append(ContentType._LinearWhiteSpaceChars[0]);
						stringBuilder.Append(';');
						stringBuilder.Append(ContentType._LinearWhiteSpaceChars[0]);
						stringBuilder.Append(text);
						stringBuilder.Append('=');
						stringBuilder.Append(this._parameterDictionary[text]);
					}
				}
				this._contentType = stringBuilder.ToString();
			}
			return this._contentType;
		}

		// Token: 0x06000378 RID: 888 RVA: 0x00030570 File Offset: 0x0002EB70
		private static void ValidateCarriageReturns(string contentType)
		{
			for (int num = contentType.IndexOf(ContentType._LinearWhiteSpaceChars[2]); num != -1; num = contentType.IndexOf(ContentType._LinearWhiteSpaceChars[2], num + 1))
			{
				if (contentType[num - 1] != ContentType._LinearWhiteSpaceChars[1] && contentType[num + 1] != ContentType._LinearWhiteSpaceChars[1])
				{
					throw new ArgumentException(SR.Get("InvalidLinearWhiteSpaceCharacter"));
				}
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x000305DC File Offset: 0x0002EBDC
		private void ParseTypeAndSubType(string typeAndSubType)
		{
			typeAndSubType = typeAndSubType.TrimEnd(ContentType._LinearWhiteSpaceChars);
			string[] array = typeAndSubType.Split(ContentType._forwardSlashSeparator);
			if (array.Length != 2)
			{
				throw new ArgumentException(SR.Get("InvalidTypeSubType"));
			}
			this._type = ContentType.ValidateToken(array[0]);
			this._subType = ContentType.ValidateToken(array[1]);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00030634 File Offset: 0x0002EC34
		private void ParseParameterAndValue(string parameterAndValue)
		{
			while (string.CompareOrdinal(parameterAndValue, string.Empty) != 0)
			{
				if (parameterAndValue[0] != ';')
				{
					throw new ArgumentException(SR.Get("ExpectingSemicolon"));
				}
				if (parameterAndValue.Length == 1)
				{
					throw new ArgumentException(SR.Get("ExpectingParameterValuePairs"));
				}
				parameterAndValue = parameterAndValue.Substring(1);
				parameterAndValue = parameterAndValue.TrimStart(ContentType._LinearWhiteSpaceChars);
				int num = parameterAndValue.IndexOf('=');
				if (num <= 0 || num == parameterAndValue.Length - 1)
				{
					throw new ArgumentException(SR.Get("InvalidParameterValuePair"));
				}
				int num2 = num + 1;
				int lengthOfParameterValue = ContentType.GetLengthOfParameterValue(parameterAndValue, num2);
				this.EnsureParameterDictionary();
				this._parameterDictionary.Add(ContentType.ValidateToken(parameterAndValue.Substring(0, num)), ContentType.ValidateQuotedStringOrToken(parameterAndValue.Substring(num2, lengthOfParameterValue)));
				parameterAndValue = parameterAndValue.Substring(num2 + lengthOfParameterValue).TrimStart(ContentType._LinearWhiteSpaceChars);
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00030714 File Offset: 0x0002ED14
		private static int GetLengthOfParameterValue(string s, int startIndex)
		{
			int num3;
			if (s[startIndex] != '"')
			{
				int num = s.IndexOf(';', startIndex);
				if (num != -1)
				{
					int num2 = s.IndexOfAny(ContentType._LinearWhiteSpaceChars, startIndex);
					if (num2 != -1 && num2 < num)
					{
						num3 = num2;
					}
					else
					{
						num3 = num;
					}
				}
				else
				{
					num3 = num;
				}
				if (num3 == -1)
				{
					num3 = s.Length;
				}
			}
			else
			{
				bool flag = false;
				num3 = startIndex;
				while (!flag)
				{
					num3 = s.IndexOf('"', num3 + 1);
					if (num3 == -1)
					{
						throw new ArgumentException(SR.Get("InvalidParameterValue"));
					}
					if (s[num3 - 1] != '\\')
					{
						flag = true;
						num3++;
					}
				}
			}
			return num3 - startIndex;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x000307AC File Offset: 0x0002EDAC
		private static string ValidateToken(string token)
		{
			if (string.CompareOrdinal(token, string.Empty) == 0)
			{
				throw new ArgumentException(SR.Get("InvalidToken"));
			}
			for (int i = 0; i < token.Length; i++)
			{
				if (!ContentType.IsAsciiLetterOrDigit(token[i]) && !ContentType.IsAllowedCharacter(token[i]))
				{
					throw new ArgumentException(SR.Get("InvalidToken"));
				}
			}
			return token;
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00030814 File Offset: 0x0002EE14
		private static string ValidateQuotedStringOrToken(string parameterValue)
		{
			if (string.CompareOrdinal(parameterValue, string.Empty) == 0)
			{
				throw new ArgumentException(SR.Get("InvalidParameterValue"));
			}
			if (parameterValue.Length >= 2 && parameterValue.StartsWith("\"", StringComparison.Ordinal) && parameterValue.EndsWith("\"", StringComparison.Ordinal))
			{
				ContentType.ValidateQuotedText(parameterValue.Substring(1, parameterValue.Length - 2));
			}
			else
			{
				ContentType.ValidateToken(parameterValue);
			}
			return parameterValue;
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00030884 File Offset: 0x0002EE84
		private static void ValidateQuotedText(string quotedText)
		{
			for (int i = 0; i < quotedText.Length; i++)
			{
				if (!ContentType.IsLinearWhiteSpaceChar(quotedText[i]))
				{
					if (quotedText[i] <= ' ' || quotedText[i] >= 'ÿ')
					{
						throw new ArgumentException(SR.Get("InvalidParameterValue"));
					}
					if (quotedText[i] == '"' && (i == 0 || quotedText[i - 1] != '\\'))
					{
						throw new ArgumentException(SR.Get("InvalidParameterValue"));
					}
				}
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00030904 File Offset: 0x0002EF04
		private static bool IsAllowedCharacter(char character)
		{
			char[] allowedCharacters = ContentType._allowedCharacters;
			for (int i = 0; i < allowedCharacters.Length; i++)
			{
				if (allowedCharacters[i] == character)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0003092E File Offset: 0x0002EF2E
		private static bool IsAsciiLetterOrDigit(char character)
		{
			return ContentType.IsAsciiLetter(character) || (character >= '0' && character <= '9');
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00030949 File Offset: 0x0002EF49
		private static bool IsAsciiLetter(char character)
		{
			return (character >= 'a' && character <= 'z') || (character >= 'A' && character <= 'Z');
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00030968 File Offset: 0x0002EF68
		private static bool IsLinearWhiteSpaceChar(char ch)
		{
			if (ch > ' ')
			{
				return false;
			}
			foreach (char c in ContentType._LinearWhiteSpaceChars)
			{
				if (ch == c)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000383 RID: 899 RVA: 0x0003099B File Offset: 0x0002EF9B
		private void EnsureParameterDictionary()
		{
			if (this._parameterDictionary == null)
			{
				this._parameterDictionary = new Dictionary<string, string>();
			}
		}

		// Token: 0x0400087C RID: 2172
		private string _contentType;

		// Token: 0x0400087D RID: 2173
		private string _type = string.Empty;

		// Token: 0x0400087E RID: 2174
		private string _subType = string.Empty;

		// Token: 0x0400087F RID: 2175
		private string _originalString;

		// Token: 0x04000880 RID: 2176
		private Dictionary<string, string> _parameterDictionary;

		// Token: 0x04000881 RID: 2177
		private bool _isInitialized;

		// Token: 0x04000882 RID: 2178
		private const string _quote = "\"";

		// Token: 0x04000883 RID: 2179
		private const char _semicolonSeparator = ';';

		// Token: 0x04000884 RID: 2180
		private const char _equalSeparator = '=';

		// Token: 0x04000885 RID: 2181
		private static readonly char[] _allowedCharacters = new char[]
		{
			'!',
			'#',
			'$',
			'%',
			'&',
			'\'',
			'*',
			'+',
			'-',
			'.',
			'^',
			'_',
			'`',
			'|',
			'~'
		};

		// Token: 0x04000886 RID: 2182
		private static readonly char[] _forwardSlashSeparator = new char[]
		{
			'/'
		};

		// Token: 0x04000887 RID: 2183
		private static readonly char[] _LinearWhiteSpaceChars = new char[]
		{
			' ',
			'\n',
			'\r',
			'\t'
		};

		// Token: 0x04000888 RID: 2184
		private static readonly ContentType _emptyContentType = new ContentType("");

		// Token: 0x020002CF RID: 719
		internal class StrongComparer : IEqualityComparer<ContentType>
		{
			// Token: 0x06001531 RID: 5425 RVA: 0x0005FCF4 File Offset: 0x0005E2F4
			public bool Equals(ContentType x, ContentType y)
			{
				if (x == null)
				{
					return y == null;
				}
				return x.AreTypeAndSubTypeEqual(y);
			}

			// Token: 0x06001532 RID: 5426 RVA: 0x0005FD05 File Offset: 0x0005E305
			public int GetHashCode(ContentType obj)
			{
				return obj.ToString().ToUpperInvariant().GetHashCode();
			}
		}

		// Token: 0x020002D0 RID: 720
		internal class WeakComparer : IEqualityComparer<ContentType>
		{
			// Token: 0x06001534 RID: 5428 RVA: 0x0005FD17 File Offset: 0x0005E317
			public bool Equals(ContentType x, ContentType y)
			{
				if (x == null)
				{
					return y == null;
				}
				return x.AreTypeAndSubTypeEqual(y, true);
			}

			// Token: 0x06001535 RID: 5429 RVA: 0x0005FD29 File Offset: 0x0005E329
			public int GetHashCode(ContentType obj)
			{
				return obj._type.ToUpperInvariant().GetHashCode() ^ obj._subType.ToUpperInvariant().GetHashCode();
			}
		}
	}
}
