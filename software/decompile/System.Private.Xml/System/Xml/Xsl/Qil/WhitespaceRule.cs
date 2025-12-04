using System;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x02000551 RID: 1361
	internal class WhitespaceRule
	{
		// Token: 0x06003759 RID: 14169 RVA: 0x000700C8 File Offset: 0x0006ECC8
		protected WhitespaceRule()
		{
		}

		// Token: 0x0600375A RID: 14170 RVA: 0x0017B965 File Offset: 0x0017A565
		public WhitespaceRule(string localName, string namespaceName, bool preserveSpace)
		{
			this.Init(localName, namespaceName, preserveSpace);
		}

		// Token: 0x0600375B RID: 14171 RVA: 0x0017B976 File Offset: 0x0017A576
		protected void Init(string localName, string namespaceName, bool preserveSpace)
		{
			this._localName = localName;
			this._namespaceName = namespaceName;
			this._preserveSpace = preserveSpace;
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x0600375C RID: 14172 RVA: 0x0017B98D File Offset: 0x0017A58D
		// (set) Token: 0x0600375D RID: 14173 RVA: 0x0017B995 File Offset: 0x0017A595
		public string LocalName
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

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x0600375E RID: 14174 RVA: 0x0017B99E File Offset: 0x0017A59E
		// (set) Token: 0x0600375F RID: 14175 RVA: 0x0017B9A6 File Offset: 0x0017A5A6
		public string NamespaceName
		{
			get
			{
				return this._namespaceName;
			}
			set
			{
				this._namespaceName = value;
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06003760 RID: 14176 RVA: 0x0017B9AF File Offset: 0x0017A5AF
		public bool PreserveSpace
		{
			get
			{
				return this._preserveSpace;
			}
		}

		// Token: 0x06003761 RID: 14177 RVA: 0x0017B9B7 File Offset: 0x0017A5B7
		public void GetObjectData(XmlQueryDataWriter writer)
		{
			writer.WriteStringQ(this._localName);
			writer.WriteStringQ(this._namespaceName);
			writer.Write(this._preserveSpace);
		}

		// Token: 0x06003762 RID: 14178 RVA: 0x0017B9DD File Offset: 0x0017A5DD
		public WhitespaceRule(XmlQueryDataReader reader)
		{
			this._localName = reader.ReadStringQ();
			this._namespaceName = reader.ReadStringQ();
			this._preserveSpace = reader.ReadBoolean();
		}

		// Token: 0x04001E0E RID: 7694
		private string _localName;

		// Token: 0x04001E0F RID: 7695
		private string _namespaceName;

		// Token: 0x04001E10 RID: 7696
		private bool _preserveSpace;
	}
}
