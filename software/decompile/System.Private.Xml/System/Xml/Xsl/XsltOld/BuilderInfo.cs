using System;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200045A RID: 1114
	internal class BuilderInfo
	{
		// Token: 0x06002D78 RID: 11640 RVA: 0x0015BB79 File Offset: 0x0015A779
		internal BuilderInfo()
		{
			this.Initialize(string.Empty, string.Empty, string.Empty);
		}

		// Token: 0x06002D79 RID: 11641 RVA: 0x0015BBA2 File Offset: 0x0015A7A2
		[MemberNotNull("_prefix")]
		[MemberNotNull("_localName")]
		[MemberNotNull("_namespaceURI")]
		internal void Initialize(string prefix, string name, string nspace)
		{
			this._prefix = prefix;
			this._localName = name;
			this._namespaceURI = nspace;
			this._name = null;
			this.htmlProps = null;
			this.htmlAttrProps = null;
			this.TextInfoCount = 0;
		}

		// Token: 0x06002D7A RID: 11642 RVA: 0x0015BBD8 File Offset: 0x0015A7D8
		[MemberNotNull("_prefix")]
		[MemberNotNull("_localName")]
		[MemberNotNull("_namespaceURI")]
		internal void Initialize(BuilderInfo src)
		{
			this._prefix = src.Prefix;
			this._localName = src.LocalName;
			this._namespaceURI = src.NamespaceURI;
			this._name = null;
			this._depth = src.Depth;
			this._nodeType = src.NodeType;
			this.htmlProps = src.htmlProps;
			this.htmlAttrProps = src.htmlAttrProps;
			this.TextInfoCount = 0;
			this.EnsureTextInfoSize(src.TextInfoCount);
			src.TextInfo.CopyTo(this.TextInfo, 0);
			this.TextInfoCount = src.TextInfoCount;
		}

		// Token: 0x06002D7B RID: 11643 RVA: 0x0015BC74 File Offset: 0x0015A874
		private void EnsureTextInfoSize(int newSize)
		{
			if (this.TextInfo.Length < newSize)
			{
				string[] array = new string[newSize * 2];
				Array.Copy(this.TextInfo, array, this.TextInfoCount);
				this.TextInfo = array;
			}
		}

		// Token: 0x06002D7C RID: 11644 RVA: 0x0015BCB0 File Offset: 0x0015A8B0
		internal BuilderInfo Clone()
		{
			BuilderInfo builderInfo = new BuilderInfo();
			builderInfo.Initialize(this);
			return builderInfo;
		}

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06002D7D RID: 11645 RVA: 0x0015BCCC File Offset: 0x0015A8CC
		internal string Name
		{
			get
			{
				if (this._name == null)
				{
					string prefix = this.Prefix;
					string localName = this.LocalName;
					if (prefix != null && 0 < prefix.Length)
					{
						if (localName.Length > 0)
						{
							this._name = prefix + ":" + localName;
						}
						else
						{
							this._name = prefix;
						}
					}
					else
					{
						this._name = localName;
					}
				}
				return this._name;
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06002D7E RID: 11646 RVA: 0x0015BD2E File Offset: 0x0015A92E
		// (set) Token: 0x06002D7F RID: 11647 RVA: 0x0015BD36 File Offset: 0x0015A936
		internal string LocalName
		{
			get
			{
				return this._localName;
			}
			set
			{
				this._localName = value;
			}
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06002D80 RID: 11648 RVA: 0x0015BD3F File Offset: 0x0015A93F
		// (set) Token: 0x06002D81 RID: 11649 RVA: 0x0015BD47 File Offset: 0x0015A947
		internal string NamespaceURI
		{
			get
			{
				return this._namespaceURI;
			}
			set
			{
				this._namespaceURI = value;
			}
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06002D82 RID: 11650 RVA: 0x0015BD50 File Offset: 0x0015A950
		// (set) Token: 0x06002D83 RID: 11651 RVA: 0x0015BD58 File Offset: 0x0015A958
		internal string Prefix
		{
			get
			{
				return this._prefix;
			}
			set
			{
				this._prefix = value;
			}
		}

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06002D84 RID: 11652 RVA: 0x0015BD64 File Offset: 0x0015A964
		// (set) Token: 0x06002D85 RID: 11653 RVA: 0x0015BDF5 File Offset: 0x0015A9F5
		internal string Value
		{
			get
			{
				int textInfoCount = this.TextInfoCount;
				if (textInfoCount == 0)
				{
					return string.Empty;
				}
				if (textInfoCount != 1)
				{
					int num = 0;
					for (int i = 0; i < this.TextInfoCount; i++)
					{
						string text = this.TextInfo[i];
						if (text != null)
						{
							num += text.Length;
						}
					}
					StringBuilder stringBuilder = new StringBuilder(num);
					for (int j = 0; j < this.TextInfoCount; j++)
					{
						string text2 = this.TextInfo[j];
						if (text2 != null)
						{
							stringBuilder.Append(text2);
						}
					}
					return stringBuilder.ToString();
				}
				return this.TextInfo[0];
			}
			set
			{
				this.TextInfoCount = 0;
				this.ValueAppend(value, false);
			}
		}

		// Token: 0x06002D86 RID: 11654 RVA: 0x0015BE08 File Offset: 0x0015AA08
		internal void ValueAppend(string s, bool disableEscaping)
		{
			if (s == null || s.Length == 0)
			{
				return;
			}
			this.EnsureTextInfoSize(this.TextInfoCount + (disableEscaping ? 2 : 1));
			int textInfoCount;
			if (disableEscaping)
			{
				string[] textInfo = this.TextInfo;
				textInfoCount = this.TextInfoCount;
				this.TextInfoCount = textInfoCount + 1;
				textInfo[textInfoCount] = null;
			}
			string[] textInfo2 = this.TextInfo;
			textInfoCount = this.TextInfoCount;
			this.TextInfoCount = textInfoCount + 1;
			textInfo2[textInfoCount] = s;
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x06002D87 RID: 11655 RVA: 0x0015BE6A File Offset: 0x0015AA6A
		// (set) Token: 0x06002D88 RID: 11656 RVA: 0x0015BE72 File Offset: 0x0015AA72
		internal XmlNodeType NodeType
		{
			get
			{
				return this._nodeType;
			}
			set
			{
				this._nodeType = value;
			}
		}

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06002D89 RID: 11657 RVA: 0x0015BE7B File Offset: 0x0015AA7B
		// (set) Token: 0x06002D8A RID: 11658 RVA: 0x0015BE83 File Offset: 0x0015AA83
		internal int Depth
		{
			get
			{
				return this._depth;
			}
			set
			{
				this._depth = value;
			}
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x06002D8B RID: 11659 RVA: 0x0015BE8C File Offset: 0x0015AA8C
		// (set) Token: 0x06002D8C RID: 11660 RVA: 0x0015BE94 File Offset: 0x0015AA94
		internal bool IsEmptyTag
		{
			get
			{
				return this._isEmptyTag;
			}
			set
			{
				this._isEmptyTag = value;
			}
		}

		// Token: 0x04001988 RID: 6536
		private string _name;

		// Token: 0x04001989 RID: 6537
		private string _localName;

		// Token: 0x0400198A RID: 6538
		private string _namespaceURI;

		// Token: 0x0400198B RID: 6539
		private string _prefix;

		// Token: 0x0400198C RID: 6540
		private XmlNodeType _nodeType;

		// Token: 0x0400198D RID: 6541
		private int _depth;

		// Token: 0x0400198E RID: 6542
		private bool _isEmptyTag;

		// Token: 0x0400198F RID: 6543
		internal string[] TextInfo = new string[4];

		// Token: 0x04001990 RID: 6544
		internal int TextInfoCount;

		// Token: 0x04001991 RID: 6545
		internal bool search;

		// Token: 0x04001992 RID: 6546
		internal HtmlElementProps htmlProps;

		// Token: 0x04001993 RID: 6547
		internal HtmlAttributeProps htmlAttrProps;
	}
}
