using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace System.Xml
{
	// Token: 0x020000DB RID: 219
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlNamedNodeMap : IEnumerable
	{
		// Token: 0x06000AFB RID: 2811 RVA: 0x0009A2BE File Offset: 0x00098EBE
		internal XmlNamedNodeMap(XmlNode parent)
		{
			this.parent = parent;
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x0009A2D0 File Offset: 0x00098ED0
		[NullableContext(1)]
		[return: Nullable(2)]
		public virtual XmlNode GetNamedItem(string name)
		{
			int num = this.FindNodeOffset(name);
			if (num >= 0)
			{
				return (XmlNode)this.nodes[num];
			}
			return null;
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x0009A2FC File Offset: 0x00098EFC
		public virtual XmlNode SetNamedItem(XmlNode node)
		{
			if (node == null)
			{
				return null;
			}
			int num = this.FindNodeOffset(node.LocalName, node.NamespaceURI);
			if (num == -1)
			{
				this.AddNode(node);
				return null;
			}
			return this.ReplaceNodeAt(num, node);
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x0009A338 File Offset: 0x00098F38
		[NullableContext(1)]
		[return: Nullable(2)]
		public virtual XmlNode RemoveNamedItem(string name)
		{
			int num = this.FindNodeOffset(name);
			if (num >= 0)
			{
				return this.RemoveNodeAt(num);
			}
			return null;
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x06000AFF RID: 2815 RVA: 0x0009A35A File Offset: 0x00098F5A
		public virtual int Count
		{
			get
			{
				return this.nodes.Count;
			}
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x0009A368 File Offset: 0x00098F68
		public virtual XmlNode Item(int index)
		{
			if (index < 0 || index >= this.nodes.Count)
			{
				return null;
			}
			XmlNode result;
			try
			{
				result = (XmlNode)this.nodes[index];
			}
			catch (ArgumentOutOfRangeException)
			{
				throw new IndexOutOfRangeException(SR.Xdom_IndexOutOfRange);
			}
			return result;
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x0009A3BC File Offset: 0x00098FBC
		public virtual XmlNode GetNamedItem([Nullable(1)] string localName, string namespaceURI)
		{
			int num = this.FindNodeOffset(localName, namespaceURI);
			if (num >= 0)
			{
				return (XmlNode)this.nodes[num];
			}
			return null;
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x0009A3EC File Offset: 0x00098FEC
		public virtual XmlNode RemoveNamedItem([Nullable(1)] string localName, string namespaceURI)
		{
			int num = this.FindNodeOffset(localName, namespaceURI);
			if (num >= 0)
			{
				return this.RemoveNodeAt(num);
			}
			return null;
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x0009A40F File Offset: 0x0009900F
		[NullableContext(1)]
		public virtual IEnumerator GetEnumerator()
		{
			return this.nodes.GetEnumerator();
		}

		// Token: 0x06000B04 RID: 2820 RVA: 0x0009A41C File Offset: 0x0009901C
		internal int FindNodeOffset(string name)
		{
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				XmlNode xmlNode = (XmlNode)this.nodes[i];
				if (name == xmlNode.Name)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000B05 RID: 2821 RVA: 0x0009A460 File Offset: 0x00099060
		internal int FindNodeOffset(string localName, string namespaceURI)
		{
			int count = this.Count;
			for (int i = 0; i < count; i++)
			{
				XmlNode xmlNode = (XmlNode)this.nodes[i];
				if (xmlNode.LocalName == localName && xmlNode.NamespaceURI == namespaceURI)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000B06 RID: 2822 RVA: 0x0009A4B4 File Offset: 0x000990B4
		internal virtual XmlNode AddNode(XmlNode node)
		{
			XmlNode oldParent;
			if (node.NodeType == XmlNodeType.Attribute)
			{
				oldParent = ((XmlAttribute)node).OwnerElement;
			}
			else
			{
				oldParent = node.ParentNode;
			}
			string value = node.Value;
			XmlNodeChangedEventArgs eventArgs = this.parent.GetEventArgs(node, oldParent, this.parent, value, value, XmlNodeChangedAction.Insert);
			if (eventArgs != null)
			{
				this.parent.BeforeEvent(eventArgs);
			}
			this.nodes.Add(node);
			node.SetParent(this.parent);
			if (eventArgs != null)
			{
				this.parent.AfterEvent(eventArgs);
			}
			return node;
		}

		// Token: 0x06000B07 RID: 2823 RVA: 0x0009A534 File Offset: 0x00099134
		internal virtual XmlNode AddNodeForLoad(XmlNode node, XmlDocument doc)
		{
			XmlNodeChangedEventArgs insertEventArgsForLoad = doc.GetInsertEventArgsForLoad(node, this.parent);
			if (insertEventArgsForLoad != null)
			{
				doc.BeforeEvent(insertEventArgsForLoad);
			}
			this.nodes.Add(node);
			node.SetParent(this.parent);
			if (insertEventArgsForLoad != null)
			{
				doc.AfterEvent(insertEventArgsForLoad);
			}
			return node;
		}

		// Token: 0x06000B08 RID: 2824 RVA: 0x0009A57C File Offset: 0x0009917C
		internal virtual XmlNode RemoveNodeAt(int i)
		{
			XmlNode xmlNode = (XmlNode)this.nodes[i];
			string value = xmlNode.Value;
			XmlNodeChangedEventArgs eventArgs = this.parent.GetEventArgs(xmlNode, this.parent, null, value, value, XmlNodeChangedAction.Remove);
			if (eventArgs != null)
			{
				this.parent.BeforeEvent(eventArgs);
			}
			this.nodes.RemoveAt(i);
			xmlNode.SetParent(null);
			if (eventArgs != null)
			{
				this.parent.AfterEvent(eventArgs);
			}
			return xmlNode;
		}

		// Token: 0x06000B09 RID: 2825 RVA: 0x0009A5EC File Offset: 0x000991EC
		internal XmlNode ReplaceNodeAt(int i, XmlNode node)
		{
			XmlNode result = this.RemoveNodeAt(i);
			this.InsertNodeAt(i, node);
			return result;
		}

		// Token: 0x06000B0A RID: 2826 RVA: 0x0009A60C File Offset: 0x0009920C
		internal virtual XmlNode InsertNodeAt(int i, XmlNode node)
		{
			XmlNode oldParent;
			if (node.NodeType == XmlNodeType.Attribute)
			{
				oldParent = ((XmlAttribute)node).OwnerElement;
			}
			else
			{
				oldParent = node.ParentNode;
			}
			string value = node.Value;
			XmlNodeChangedEventArgs eventArgs = this.parent.GetEventArgs(node, oldParent, this.parent, value, value, XmlNodeChangedAction.Insert);
			if (eventArgs != null)
			{
				this.parent.BeforeEvent(eventArgs);
			}
			this.nodes.Insert(i, node);
			node.SetParent(this.parent);
			if (eventArgs != null)
			{
				this.parent.AfterEvent(eventArgs);
			}
			return node;
		}

		// Token: 0x040004A3 RID: 1187
		internal XmlNode parent;

		// Token: 0x040004A4 RID: 1188
		internal XmlNamedNodeMap.SmallXmlNodeList nodes;

		// Token: 0x020000DC RID: 220
		internal struct SmallXmlNodeList
		{
			// Token: 0x1700052E RID: 1326
			// (get) Token: 0x06000B0B RID: 2827 RVA: 0x0009A690 File Offset: 0x00099290
			public int Count
			{
				get
				{
					if (this._field == null)
					{
						return 0;
					}
					List<object> list = this._field as List<object>;
					if (list != null)
					{
						return list.Count;
					}
					return 1;
				}
			}

			// Token: 0x1700052F RID: 1327
			public object this[int index]
			{
				get
				{
					if (this._field == null)
					{
						throw new ArgumentOutOfRangeException("index");
					}
					List<object> list = this._field as List<object>;
					if (list != null)
					{
						return list[index];
					}
					if (index != 0)
					{
						throw new ArgumentOutOfRangeException("index");
					}
					return this._field;
				}
			}

			// Token: 0x06000B0D RID: 2829 RVA: 0x0009A70C File Offset: 0x0009930C
			public void Add(object value)
			{
				if (this._field == null)
				{
					if (value == null)
					{
						this._field = new List<object>
						{
							null
						};
						return;
					}
					this._field = value;
					return;
				}
				else
				{
					List<object> list = this._field as List<object>;
					if (list != null)
					{
						list.Add(value);
						return;
					}
					this._field = new List<object>
					{
						this._field,
						value
					};
					return;
				}
			}

			// Token: 0x06000B0E RID: 2830 RVA: 0x0009A778 File Offset: 0x00099378
			public void RemoveAt(int index)
			{
				if (this._field == null)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				List<object> list = this._field as List<object>;
				if (list != null)
				{
					list.RemoveAt(index);
					return;
				}
				if (index != 0)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				this._field = null;
			}

			// Token: 0x06000B0F RID: 2831 RVA: 0x0009A7C4 File Offset: 0x000993C4
			public void Insert(int index, object value)
			{
				if (this._field == null)
				{
					if (index != 0)
					{
						throw new ArgumentOutOfRangeException("index");
					}
					this.Add(value);
					return;
				}
				else
				{
					List<object> list = this._field as List<object>;
					if (list != null)
					{
						list.Insert(index, value);
						return;
					}
					if (index == 0)
					{
						this._field = new List<object>
						{
							value,
							this._field
						};
						return;
					}
					if (index == 1)
					{
						this._field = new List<object>
						{
							this._field,
							value
						};
						return;
					}
					throw new ArgumentOutOfRangeException("index");
				}
			}

			// Token: 0x06000B10 RID: 2832 RVA: 0x0009A85C File Offset: 0x0009945C
			public IEnumerator GetEnumerator()
			{
				if (this._field == null)
				{
					return XmlDocument.EmptyEnumerator;
				}
				List<object> list = this._field as List<object>;
				if (list != null)
				{
					return list.GetEnumerator();
				}
				return new XmlNamedNodeMap.SmallXmlNodeList.SingleObjectEnumerator(this._field);
			}

			// Token: 0x040004A5 RID: 1189
			private object _field;

			// Token: 0x020000DD RID: 221
			private class SingleObjectEnumerator : IEnumerator
			{
				// Token: 0x06000B11 RID: 2833 RVA: 0x0009A89D File Offset: 0x0009949D
				public SingleObjectEnumerator(object value)
				{
					this._loneValue = value;
				}

				// Token: 0x17000530 RID: 1328
				// (get) Token: 0x06000B12 RID: 2834 RVA: 0x0009A8B3 File Offset: 0x000994B3
				public object Current
				{
					get
					{
						if (this._position != 0)
						{
							throw new InvalidOperationException();
						}
						return this._loneValue;
					}
				}

				// Token: 0x06000B13 RID: 2835 RVA: 0x0009A8C9 File Offset: 0x000994C9
				public bool MoveNext()
				{
					if (this._position < 0)
					{
						this._position = 0;
						return true;
					}
					this._position = 1;
					return false;
				}

				// Token: 0x06000B14 RID: 2836 RVA: 0x0009A8E5 File Offset: 0x000994E5
				public void Reset()
				{
					this._position = -1;
				}

				// Token: 0x040004A6 RID: 1190
				private readonly object _loneValue;

				// Token: 0x040004A7 RID: 1191
				private int _position = -1;
			}
		}
	}
}
