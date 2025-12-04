using System;
using System.Collections;
using System.Xml.XPath;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x0200048C RID: 1164
	internal class Key
	{
		// Token: 0x06002FAB RID: 12203 RVA: 0x00164A79 File Offset: 0x00163679
		public Key(XmlQualifiedName name, int matchkey, int usekey)
		{
			this._name = name;
			this._matchKey = matchkey;
			this._useKey = usekey;
			this._keyNodes = null;
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06002FAC RID: 12204 RVA: 0x00164A9D File Offset: 0x0016369D
		public XmlQualifiedName Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06002FAD RID: 12205 RVA: 0x00164AA5 File Offset: 0x001636A5
		public int MatchKey
		{
			get
			{
				return this._matchKey;
			}
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06002FAE RID: 12206 RVA: 0x00164AAD File Offset: 0x001636AD
		public int UseKey
		{
			get
			{
				return this._useKey;
			}
		}

		// Token: 0x06002FAF RID: 12207 RVA: 0x00164AB5 File Offset: 0x001636B5
		public void AddKey(XPathNavigator root, Hashtable table)
		{
			if (this._keyNodes == null)
			{
				this._keyNodes = new ArrayList();
			}
			this._keyNodes.Add(new DocumentKeyList(root, table));
		}

		// Token: 0x06002FB0 RID: 12208 RVA: 0x00164AE4 File Offset: 0x001636E4
		public Hashtable GetKeys(XPathNavigator root)
		{
			if (this._keyNodes != null)
			{
				for (int i = 0; i < this._keyNodes.Count; i++)
				{
					if (((DocumentKeyList)this._keyNodes[i]).RootNav.IsSamePosition(root))
					{
						return ((DocumentKeyList)this._keyNodes[i]).KeyTable;
					}
				}
			}
			return null;
		}

		// Token: 0x06002FB1 RID: 12209 RVA: 0x00164B4B File Offset: 0x0016374B
		public Key Clone()
		{
			return new Key(this._name, this._matchKey, this._useKey);
		}

		// Token: 0x04001A75 RID: 6773
		private readonly XmlQualifiedName _name;

		// Token: 0x04001A76 RID: 6774
		private readonly int _matchKey;

		// Token: 0x04001A77 RID: 6775
		private readonly int _useKey;

		// Token: 0x04001A78 RID: 6776
		private ArrayList _keyNodes;
	}
}
