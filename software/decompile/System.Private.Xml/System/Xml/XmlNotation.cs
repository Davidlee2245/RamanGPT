using System;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x0200026C RID: 620
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlNotation : XmlNode
	{
		// Token: 0x06001B88 RID: 7048 RVA: 0x000F247B File Offset: 0x000F107B
		internal XmlNotation(string name, string publicId, string systemId, XmlDocument doc) : base(doc)
		{
			this._name = doc.NameTable.Add(name);
			this._publicId = publicId;
			this._systemId = systemId;
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06001B89 RID: 7049 RVA: 0x000F24A6 File Offset: 0x000F10A6
		public override string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06001B8A RID: 7050 RVA: 0x000F24A6 File Offset: 0x000F10A6
		public override string LocalName
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06001B8B RID: 7051 RVA: 0x0009F692 File Offset: 0x0009E292
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Notation;
			}
		}

		// Token: 0x06001B8C RID: 7052 RVA: 0x000ECF49 File Offset: 0x000EBB49
		public override XmlNode CloneNode(bool deep)
		{
			throw new InvalidOperationException(SR.Xdom_Node_Cloning);
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06001B8D RID: 7053 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06001B8E RID: 7054 RVA: 0x000F24AE File Offset: 0x000F10AE
		[Nullable(2)]
		public string PublicId
		{
			[NullableContext(2)]
			get
			{
				return this._publicId;
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06001B8F RID: 7055 RVA: 0x000F24B6 File Offset: 0x000F10B6
		[Nullable(2)]
		public string SystemId
		{
			[NullableContext(2)]
			get
			{
				return this._systemId;
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06001B90 RID: 7056 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string OuterXml
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06001B91 RID: 7057 RVA: 0x00070E99 File Offset: 0x0006FA99
		// (set) Token: 0x06001B92 RID: 7058 RVA: 0x000ECFEA File Offset: 0x000EBBEA
		public override string InnerXml
		{
			get
			{
				return string.Empty;
			}
			set
			{
				throw new InvalidOperationException(SR.Xdom_Set_InnerXml);
			}
		}

		// Token: 0x06001B93 RID: 7059 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteTo(XmlWriter w)
		{
		}

		// Token: 0x06001B94 RID: 7060 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x04000DE7 RID: 3559
		private readonly string _publicId;

		// Token: 0x04000DE8 RID: 3560
		private readonly string _systemId;

		// Token: 0x04000DE9 RID: 3561
		private readonly string _name;
	}
}
