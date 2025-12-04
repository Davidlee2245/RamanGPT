using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x0200026D RID: 621
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlProcessingInstruction : XmlLinkedNode
	{
		// Token: 0x06001B95 RID: 7061 RVA: 0x000F24BE File Offset: 0x000F10BE
		protected internal XmlProcessingInstruction(string target, string data, XmlDocument doc) : base(doc)
		{
			this._target = target;
			this._data = data;
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06001B96 RID: 7062 RVA: 0x000F24D5 File Offset: 0x000F10D5
		public override string Name
		{
			get
			{
				if (this._target != null)
				{
					return this._target;
				}
				return string.Empty;
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06001B97 RID: 7063 RVA: 0x000E8C03 File Offset: 0x000E7803
		public override string LocalName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06001B98 RID: 7064 RVA: 0x000F24EB File Offset: 0x000F10EB
		// (set) Token: 0x06001B99 RID: 7065 RVA: 0x000F24F3 File Offset: 0x000F10F3
		public override string Value
		{
			get
			{
				return this._data;
			}
			[param: AllowNull]
			set
			{
				this.Data = value;
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06001B9A RID: 7066 RVA: 0x000F24FC File Offset: 0x000F10FC
		[Nullable(2)]
		public string Target
		{
			[NullableContext(2)]
			get
			{
				return this._target;
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06001B9B RID: 7067 RVA: 0x000F24EB File Offset: 0x000F10EB
		// (set) Token: 0x06001B9C RID: 7068 RVA: 0x000F2504 File Offset: 0x000F1104
		public string Data
		{
			get
			{
				return this._data;
			}
			set
			{
				XmlNode parentNode = this.ParentNode;
				XmlNodeChangedEventArgs eventArgs = this.GetEventArgs(this, parentNode, parentNode, this._data, value, XmlNodeChangedAction.Change);
				if (eventArgs != null)
				{
					this.BeforeEvent(eventArgs);
				}
				this._data = value;
				if (eventArgs != null)
				{
					this.AfterEvent(eventArgs);
				}
			}
		}

		// Token: 0x170008B0 RID: 2224
		// (get) Token: 0x06001B9D RID: 7069 RVA: 0x000F24EB File Offset: 0x000F10EB
		// (set) Token: 0x06001B9E RID: 7070 RVA: 0x000F24F3 File Offset: 0x000F10F3
		public override string InnerText
		{
			get
			{
				return this._data;
			}
			set
			{
				this.Data = value;
			}
		}

		// Token: 0x170008B1 RID: 2225
		// (get) Token: 0x06001B9F RID: 7071 RVA: 0x00074967 File Offset: 0x00073567
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.ProcessingInstruction;
			}
		}

		// Token: 0x06001BA0 RID: 7072 RVA: 0x000F2545 File Offset: 0x000F1145
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateProcessingInstruction(this._target, this._data);
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x000F255E File Offset: 0x000F115E
		public override void WriteTo(XmlWriter w)
		{
			w.WriteProcessingInstruction(this._target, this._data);
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x170008B2 RID: 2226
		// (get) Token: 0x06001BA3 RID: 7075 RVA: 0x000E8C03 File Offset: 0x000E7803
		internal override string XPLocalName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06001BA4 RID: 7076 RVA: 0x00074967 File Offset: 0x00073567
		internal override XPathNodeType XPNodeType
		{
			get
			{
				return XPathNodeType.ProcessingInstruction;
			}
		}

		// Token: 0x04000DEA RID: 3562
		private readonly string _target;

		// Token: 0x04000DEB RID: 3563
		private string _data;
	}
}
