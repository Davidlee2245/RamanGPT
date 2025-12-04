using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x0200024D RID: 589
	[Nullable(0)]
	[NullableContext(1)]
	public abstract class XmlCharacterData : XmlLinkedNode
	{
		// Token: 0x060018FF RID: 6399 RVA: 0x000E84B8 File Offset: 0x000E70B8
		protected internal XmlCharacterData([Nullable(2)] string data, XmlDocument doc) : base(doc)
		{
			this._data = data;
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06001900 RID: 6400 RVA: 0x000E84C8 File Offset: 0x000E70C8
		// (set) Token: 0x06001901 RID: 6401 RVA: 0x000E84D0 File Offset: 0x000E70D0
		[Nullable(2)]
		public override string Value
		{
			[NullableContext(2)]
			get
			{
				return this.Data;
			}
			[NullableContext(2)]
			set
			{
				this.Data = value;
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x000E84D9 File Offset: 0x000E70D9
		// (set) Token: 0x06001903 RID: 6403 RVA: 0x000E84E1 File Offset: 0x000E70E1
		public override string InnerText
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = value;
			}
		}

		// Token: 0x170007C6 RID: 1990
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x000E84EA File Offset: 0x000E70EA
		// (set) Token: 0x06001905 RID: 6405 RVA: 0x000E8500 File Offset: 0x000E7100
		public virtual string Data
		{
			get
			{
				if (this._data != null)
				{
					return this._data;
				}
				return string.Empty;
			}
			[param: AllowNull]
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

		// Token: 0x170007C7 RID: 1991
		// (get) Token: 0x06001906 RID: 6406 RVA: 0x000E8541 File Offset: 0x000E7141
		public virtual int Length
		{
			get
			{
				if (this._data != null)
				{
					return this._data.Length;
				}
				return 0;
			}
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x000E8558 File Offset: 0x000E7158
		public virtual string Substring(int offset, int count)
		{
			int num = (this._data != null) ? this._data.Length : 0;
			if (num > 0)
			{
				if (num < offset + count)
				{
					count = num - offset;
				}
				return this._data.Substring(offset, count);
			}
			return string.Empty;
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x000E85A0 File Offset: 0x000E71A0
		[NullableContext(2)]
		public virtual void AppendData(string strData)
		{
			XmlNode parentNode = this.ParentNode;
			int num = (this._data != null) ? this._data.Length : 0;
			if (strData != null)
			{
				num += strData.Length;
			}
			string text = new StringBuilder(num).Append(this._data).Append(strData).ToString();
			XmlNodeChangedEventArgs eventArgs = this.GetEventArgs(this, parentNode, parentNode, this._data, text, XmlNodeChangedAction.Change);
			if (eventArgs != null)
			{
				this.BeforeEvent(eventArgs);
			}
			this._data = text;
			if (eventArgs != null)
			{
				this.AfterEvent(eventArgs);
			}
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x000E8624 File Offset: 0x000E7224
		[NullableContext(2)]
		public virtual void InsertData(int offset, string strData)
		{
			XmlNode parentNode = this.ParentNode;
			int num = (this._data != null) ? this._data.Length : 0;
			if (strData != null)
			{
				num += strData.Length;
			}
			string text = new StringBuilder(num).Append(this._data).Insert(offset, strData).ToString();
			XmlNodeChangedEventArgs eventArgs = this.GetEventArgs(this, parentNode, parentNode, this._data, text, XmlNodeChangedAction.Change);
			if (eventArgs != null)
			{
				this.BeforeEvent(eventArgs);
			}
			this._data = text;
			if (eventArgs != null)
			{
				this.AfterEvent(eventArgs);
			}
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x000E86A8 File Offset: 0x000E72A8
		public virtual void DeleteData(int offset, int count)
		{
			int num = (this._data != null) ? this._data.Length : 0;
			if (num > 0 && num < offset + count)
			{
				count = Math.Max(num - offset, 0);
			}
			string text = new StringBuilder(this._data).Remove(offset, count).ToString();
			XmlNode parentNode = this.ParentNode;
			XmlNodeChangedEventArgs eventArgs = this.GetEventArgs(this, parentNode, parentNode, this._data, text, XmlNodeChangedAction.Change);
			if (eventArgs != null)
			{
				this.BeforeEvent(eventArgs);
			}
			this._data = text;
			if (eventArgs != null)
			{
				this.AfterEvent(eventArgs);
			}
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x000E8730 File Offset: 0x000E7330
		[NullableContext(2)]
		public virtual void ReplaceData(int offset, int count, string strData)
		{
			int num = (this._data != null) ? this._data.Length : 0;
			if (num > 0 && num < offset + count)
			{
				count = Math.Max(num - offset, 0);
			}
			StringBuilder stringBuilder = new StringBuilder(this._data).Remove(offset, count);
			string text = stringBuilder.Insert(offset, strData).ToString();
			XmlNode parentNode = this.ParentNode;
			XmlNodeChangedEventArgs eventArgs = this.GetEventArgs(this, parentNode, parentNode, this._data, text, XmlNodeChangedAction.Change);
			if (eventArgs != null)
			{
				this.BeforeEvent(eventArgs);
			}
			this._data = text;
			if (eventArgs != null)
			{
				this.AfterEvent(eventArgs);
			}
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x000E87C4 File Offset: 0x000E73C4
		internal bool CheckOnData(string data)
		{
			return XmlCharType.Instance.IsOnlyWhitespace(data);
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x000E87E0 File Offset: 0x000E73E0
		internal bool DecideXPNodeTypeForTextNodes(XmlNode node, ref XPathNodeType xnt)
		{
			for (XmlNode xmlNode = node; xmlNode != null; xmlNode = xmlNode.NextSibling)
			{
				XmlNodeType nodeType = xmlNode.NodeType;
				if (nodeType <= XmlNodeType.EntityReference)
				{
					if (nodeType - XmlNodeType.Text <= 1)
					{
						xnt = XPathNodeType.Text;
						return false;
					}
					if (nodeType != XmlNodeType.EntityReference)
					{
						return false;
					}
					if (!this.DecideXPNodeTypeForTextNodes(xmlNode.FirstChild, ref xnt))
					{
						return false;
					}
				}
				else if (nodeType != XmlNodeType.Whitespace)
				{
					if (nodeType != XmlNodeType.SignificantWhitespace)
					{
						return false;
					}
					xnt = XPathNodeType.SignificantWhitespace;
				}
			}
			return true;
		}

		// Token: 0x04000D3E RID: 3390
		private string _data;
	}
}
