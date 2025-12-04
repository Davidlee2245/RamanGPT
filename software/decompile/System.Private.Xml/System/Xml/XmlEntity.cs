using System;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x0200025C RID: 604
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlEntity : XmlNode
	{
		// Token: 0x06001A4A RID: 6730 RVA: 0x000ECEF8 File Offset: 0x000EBAF8
		internal XmlEntity(string name, string strdata, string publicId, string systemId, string notationName, XmlDocument doc) : base(doc)
		{
			this._name = doc.NameTable.Add(name);
			this._publicId = publicId;
			this._systemId = systemId;
			this._notationName = notationName;
			this._childrenFoliating = false;
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x000ECF49 File Offset: 0x000EBB49
		public override XmlNode CloneNode(bool deep)
		{
			throw new InvalidOperationException(SR.Xdom_Node_Cloning);
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x0007108E File Offset: 0x0006FC8E
		public override bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06001A4D RID: 6733 RVA: 0x000ECF55 File Offset: 0x000EBB55
		public override string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06001A4E RID: 6734 RVA: 0x000ECF55 File Offset: 0x000EBB55
		public override string LocalName
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06001A4F RID: 6735 RVA: 0x000EC795 File Offset: 0x000EB395
		// (set) Token: 0x06001A50 RID: 6736 RVA: 0x000ECF5D File Offset: 0x000EBB5D
		public override string InnerText
		{
			get
			{
				return base.InnerText;
			}
			set
			{
				throw new InvalidOperationException(SR.Xdom_Ent_Innertext);
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06001A51 RID: 6737 RVA: 0x0007108E File Offset: 0x0006FC8E
		internal override bool IsContainer
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06001A52 RID: 6738 RVA: 0x000ECF6C File Offset: 0x000EBB6C
		// (set) Token: 0x06001A53 RID: 6739 RVA: 0x000ECFA3 File Offset: 0x000EBBA3
		[Nullable(2)]
		internal override XmlLinkedNode LastNode
		{
			get
			{
				if (this._lastChild == null && !this._childrenFoliating)
				{
					this._childrenFoliating = true;
					XmlLoader xmlLoader = new XmlLoader();
					xmlLoader.ExpandEntity(this);
				}
				return this._lastChild;
			}
			set
			{
				this._lastChild = value;
			}
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x000ECFAC File Offset: 0x000EBBAC
		internal override bool IsValidChildType(XmlNodeType type)
		{
			return type == XmlNodeType.Text || type == XmlNodeType.Element || type == XmlNodeType.ProcessingInstruction || type == XmlNodeType.Comment || type == XmlNodeType.CDATA || type == XmlNodeType.Whitespace || type == XmlNodeType.SignificantWhitespace || type == XmlNodeType.EntityReference;
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06001A55 RID: 6741 RVA: 0x00074775 File Offset: 0x00073375
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.Entity;
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x06001A56 RID: 6742 RVA: 0x000ECFD2 File Offset: 0x000EBBD2
		[Nullable(2)]
		public string PublicId
		{
			[NullableContext(2)]
			get
			{
				return this._publicId;
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x06001A57 RID: 6743 RVA: 0x000ECFDA File Offset: 0x000EBBDA
		[Nullable(2)]
		public string SystemId
		{
			[NullableContext(2)]
			get
			{
				return this._systemId;
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06001A58 RID: 6744 RVA: 0x000ECFE2 File Offset: 0x000EBBE2
		[Nullable(2)]
		public string NotationName
		{
			[NullableContext(2)]
			get
			{
				return this._notationName;
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06001A59 RID: 6745 RVA: 0x00070E99 File Offset: 0x0006FA99
		public override string OuterXml
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06001A5A RID: 6746 RVA: 0x00070E99 File Offset: 0x0006FA99
		// (set) Token: 0x06001A5B RID: 6747 RVA: 0x000ECFEA File Offset: 0x000EBBEA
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

		// Token: 0x06001A5C RID: 6748 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteTo(XmlWriter w)
		{
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06001A5E RID: 6750 RVA: 0x000ECFF6 File Offset: 0x000EBBF6
		public override string BaseURI
		{
			get
			{
				return this._baseURI;
			}
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x000ECFFE File Offset: 0x000EBBFE
		internal void SetBaseURI(string inBaseURI)
		{
			this._baseURI = inBaseURI;
		}

		// Token: 0x04000DA6 RID: 3494
		private readonly string _publicId;

		// Token: 0x04000DA7 RID: 3495
		private readonly string _systemId;

		// Token: 0x04000DA8 RID: 3496
		private readonly string _notationName;

		// Token: 0x04000DA9 RID: 3497
		private readonly string _name;

		// Token: 0x04000DAA RID: 3498
		private string _baseURI = string.Empty;

		// Token: 0x04000DAB RID: 3499
		private XmlLinkedNode _lastChild;

		// Token: 0x04000DAC RID: 3500
		private bool _childrenFoliating;
	}
}
