using System;
using System.Runtime.CompilerServices;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000392 RID: 914
	[Nullable(0)]
	[NullableContext(2)]
	public abstract class XmlSchemaObject
	{
		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060024AE RID: 9390 RVA: 0x00127212 File Offset: 0x00125E12
		// (set) Token: 0x060024AF RID: 9391 RVA: 0x0012721A File Offset: 0x00125E1A
		[XmlIgnore]
		public int LineNumber
		{
			get
			{
				return this._lineNum;
			}
			set
			{
				this._lineNum = value;
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060024B0 RID: 9392 RVA: 0x00127223 File Offset: 0x00125E23
		// (set) Token: 0x060024B1 RID: 9393 RVA: 0x0012722B File Offset: 0x00125E2B
		[XmlIgnore]
		public int LinePosition
		{
			get
			{
				return this._linePos;
			}
			set
			{
				this._linePos = value;
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060024B2 RID: 9394 RVA: 0x00127234 File Offset: 0x00125E34
		// (set) Token: 0x060024B3 RID: 9395 RVA: 0x0012723C File Offset: 0x00125E3C
		[XmlIgnore]
		public string SourceUri
		{
			get
			{
				return this._sourceUri;
			}
			set
			{
				this._sourceUri = value;
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x060024B4 RID: 9396 RVA: 0x00127245 File Offset: 0x00125E45
		// (set) Token: 0x060024B5 RID: 9397 RVA: 0x0012724D File Offset: 0x00125E4D
		[XmlIgnore]
		public XmlSchemaObject Parent
		{
			get
			{
				return this._parent;
			}
			set
			{
				this._parent = value;
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x060024B6 RID: 9398 RVA: 0x00127256 File Offset: 0x00125E56
		// (set) Token: 0x060024B7 RID: 9399 RVA: 0x00127271 File Offset: 0x00125E71
		[Nullable(1)]
		[XmlNamespaceDeclarations]
		public XmlSerializerNamespaces Namespaces
		{
			[NullableContext(1)]
			get
			{
				if (this._namespaces == null)
				{
					this._namespaces = new XmlSerializerNamespaces();
				}
				return this._namespaces;
			}
			[NullableContext(1)]
			set
			{
				this._namespaces = value;
			}
		}

		// Token: 0x060024B8 RID: 9400 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal virtual void OnAdd(XmlSchemaObjectCollection container, object item)
		{
		}

		// Token: 0x060024B9 RID: 9401 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal virtual void OnRemove(XmlSchemaObjectCollection container, object item)
		{
		}

		// Token: 0x060024BA RID: 9402 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal virtual void OnClear(XmlSchemaObjectCollection container)
		{
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x060024BB RID: 9403 RVA: 0x0007140A File Offset: 0x0007000A
		// (set) Token: 0x060024BC RID: 9404 RVA: 0x00070D8A File Offset: 0x0006F98A
		[XmlIgnore]
		internal virtual string IdAttribute
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x060024BD RID: 9405 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal virtual void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
		}

		// Token: 0x060024BE RID: 9406 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal virtual void AddAnnotation(XmlSchemaAnnotation annotation)
		{
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x060024BF RID: 9407 RVA: 0x0007140A File Offset: 0x0007000A
		// (set) Token: 0x060024C0 RID: 9408 RVA: 0x00070D8A File Offset: 0x0006F98A
		[XmlIgnore]
		internal virtual string NameAttribute
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060024C1 RID: 9409 RVA: 0x0012727A File Offset: 0x00125E7A
		// (set) Token: 0x060024C2 RID: 9410 RVA: 0x00127282 File Offset: 0x00125E82
		[XmlIgnore]
		internal bool IsProcessing
		{
			get
			{
				return this._isProcessing;
			}
			set
			{
				this._isProcessing = value;
			}
		}

		// Token: 0x060024C3 RID: 9411 RVA: 0x0012728B File Offset: 0x00125E8B
		internal virtual XmlSchemaObject Clone()
		{
			return (XmlSchemaObject)base.MemberwiseClone();
		}

		// Token: 0x04001415 RID: 5141
		private int _lineNum;

		// Token: 0x04001416 RID: 5142
		private int _linePos;

		// Token: 0x04001417 RID: 5143
		private string _sourceUri;

		// Token: 0x04001418 RID: 5144
		private XmlSerializerNamespaces _namespaces;

		// Token: 0x04001419 RID: 5145
		private XmlSchemaObject _parent;

		// Token: 0x0400141A RID: 5146
		private bool _isProcessing;
	}
}
