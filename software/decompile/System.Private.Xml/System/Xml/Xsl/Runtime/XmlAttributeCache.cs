using System;
using System.Xml.Schema;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004FF RID: 1279
	internal sealed class XmlAttributeCache : XmlRawWriter, IRemovableWriter
	{
		// Token: 0x06003229 RID: 12841 RVA: 0x0016F95D File Offset: 0x0016E55D
		public void Init(XmlRawWriter wrapped)
		{
			this.SetWrappedWriter(wrapped);
			this._numEntries = 0;
			this._idxLastName = 0;
			this._hashCodeUnion = 0;
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x0600322A RID: 12842 RVA: 0x0016F97B File Offset: 0x0016E57B
		public int Count
		{
			get
			{
				return this._numEntries;
			}
		}

		// Token: 0x17000D90 RID: 3472
		// (set) Token: 0x0600322B RID: 12843 RVA: 0x0016F983 File Offset: 0x0016E583
		public OnRemoveWriter OnRemoveWriterEvent
		{
			set
			{
				this._onRemove = value;
			}
		}

		// Token: 0x0600322C RID: 12844 RVA: 0x0016F98C File Offset: 0x0016E58C
		private void SetWrappedWriter(XmlRawWriter writer)
		{
			IRemovableWriter removableWriter = writer as IRemovableWriter;
			if (removableWriter != null)
			{
				removableWriter.OnRemoveWriterEvent = new OnRemoveWriter(this.SetWrappedWriter);
			}
			this._wrapped = writer;
		}

		// Token: 0x0600322D RID: 12845 RVA: 0x0016F9BC File Offset: 0x0016E5BC
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			int num = 0;
			int num2 = 1 << (int)localName[0];
			if ((this._hashCodeUnion & num2) != 0)
			{
				while (!this._arrAttrs[num].IsDuplicate(localName, ns, num2))
				{
					num = this._arrAttrs[num].NextNameIndex;
					if (num == 0)
					{
						break;
					}
				}
			}
			else
			{
				this._hashCodeUnion |= num2;
			}
			this.EnsureAttributeCache();
			if (this._numEntries != 0)
			{
				this._arrAttrs[this._idxLastName].NextNameIndex = this._numEntries;
			}
			int numEntries = this._numEntries;
			this._numEntries = numEntries + 1;
			this._idxLastName = numEntries;
			this._arrAttrs[this._idxLastName].Init(prefix, localName, ns, num2);
		}

		// Token: 0x0600322E RID: 12846 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteEndAttribute()
		{
		}

		// Token: 0x0600322F RID: 12847 RVA: 0x0016FA7B File Offset: 0x0016E67B
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
			this.FlushAttributes();
			this._wrapped.WriteNamespaceDeclaration(prefix, ns);
		}

		// Token: 0x06003230 RID: 12848 RVA: 0x0016FA90 File Offset: 0x0016E690
		public override void WriteString(string text)
		{
			this.EnsureAttributeCache();
			XmlAttributeCache.AttrNameVal[] arrAttrs = this._arrAttrs;
			int numEntries = this._numEntries;
			this._numEntries = numEntries + 1;
			arrAttrs[numEntries].Init(text);
		}

		// Token: 0x06003231 RID: 12849 RVA: 0x0016FAC8 File Offset: 0x0016E6C8
		public override void WriteValue(object value)
		{
			this.EnsureAttributeCache();
			XmlAttributeCache.AttrNameVal[] arrAttrs = this._arrAttrs;
			int numEntries = this._numEntries;
			this._numEntries = numEntries + 1;
			arrAttrs[numEntries].Init((XmlAtomicValue)value);
		}

		// Token: 0x06003232 RID: 12850 RVA: 0x0016FB02 File Offset: 0x0016E702
		public override void WriteValue(string value)
		{
			this.WriteValue(value);
		}

		// Token: 0x06003233 RID: 12851 RVA: 0x0016FB0B File Offset: 0x0016E70B
		internal override void StartElementContent()
		{
			this.FlushAttributes();
			this._wrapped.StartElementContent();
		}

		// Token: 0x06003234 RID: 12852 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06003235 RID: 12853 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06003236 RID: 12854 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteComment(string text)
		{
		}

		// Token: 0x06003237 RID: 12855 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x06003238 RID: 12856 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x06003239 RID: 12857 RVA: 0x0016FB1E File Offset: 0x0016E71E
		public override void Close()
		{
			this._wrapped.Close();
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x0016FB2B File Offset: 0x0016E72B
		public override void Flush()
		{
			this._wrapped.Flush();
		}

		// Token: 0x0600323B RID: 12859 RVA: 0x0016FB38 File Offset: 0x0016E738
		private void FlushAttributes()
		{
			int num = 0;
			while (num != this._numEntries)
			{
				int num2 = this._arrAttrs[num].NextNameIndex;
				if (num2 == 0)
				{
					num2 = this._numEntries;
				}
				string localName = this._arrAttrs[num].LocalName;
				if (localName != null)
				{
					string prefix = this._arrAttrs[num].Prefix;
					string @namespace = this._arrAttrs[num].Namespace;
					this._wrapped.WriteStartAttribute(prefix, localName, @namespace);
					while (++num != num2)
					{
						string text = this._arrAttrs[num].Text;
						if (text != null)
						{
							this._wrapped.WriteString(text);
						}
						else
						{
							this._wrapped.WriteValue(this._arrAttrs[num].Value);
						}
					}
					this._wrapped.WriteEndAttribute();
				}
				else
				{
					num = num2;
				}
			}
			if (this._onRemove != null)
			{
				this._onRemove(this._wrapped);
			}
		}

		// Token: 0x0600323C RID: 12860 RVA: 0x0016FC34 File Offset: 0x0016E834
		private void EnsureAttributeCache()
		{
			if (this._arrAttrs == null)
			{
				this._arrAttrs = new XmlAttributeCache.AttrNameVal[32];
				return;
			}
			if (this._numEntries >= this._arrAttrs.Length)
			{
				XmlAttributeCache.AttrNameVal[] array = new XmlAttributeCache.AttrNameVal[this._numEntries * 2];
				Array.Copy(this._arrAttrs, array, this._numEntries);
				this._arrAttrs = array;
			}
		}

		// Token: 0x04001C96 RID: 7318
		private XmlRawWriter _wrapped;

		// Token: 0x04001C97 RID: 7319
		private OnRemoveWriter _onRemove;

		// Token: 0x04001C98 RID: 7320
		private XmlAttributeCache.AttrNameVal[] _arrAttrs;

		// Token: 0x04001C99 RID: 7321
		private int _numEntries;

		// Token: 0x04001C9A RID: 7322
		private int _idxLastName;

		// Token: 0x04001C9B RID: 7323
		private int _hashCodeUnion;

		// Token: 0x02000500 RID: 1280
		private struct AttrNameVal
		{
			// Token: 0x17000D91 RID: 3473
			// (get) Token: 0x0600323E RID: 12862 RVA: 0x0016FC96 File Offset: 0x0016E896
			public string LocalName
			{
				get
				{
					return this._localName;
				}
			}

			// Token: 0x17000D92 RID: 3474
			// (get) Token: 0x0600323F RID: 12863 RVA: 0x0016FC9E File Offset: 0x0016E89E
			public string Prefix
			{
				get
				{
					return this._prefix;
				}
			}

			// Token: 0x17000D93 RID: 3475
			// (get) Token: 0x06003240 RID: 12864 RVA: 0x0016FCA6 File Offset: 0x0016E8A6
			public string Namespace
			{
				get
				{
					return this._namespaceName;
				}
			}

			// Token: 0x17000D94 RID: 3476
			// (get) Token: 0x06003241 RID: 12865 RVA: 0x0016FCAE File Offset: 0x0016E8AE
			public string Text
			{
				get
				{
					return this._text;
				}
			}

			// Token: 0x17000D95 RID: 3477
			// (get) Token: 0x06003242 RID: 12866 RVA: 0x0016FCB6 File Offset: 0x0016E8B6
			public XmlAtomicValue Value
			{
				get
				{
					return this._value;
				}
			}

			// Token: 0x17000D96 RID: 3478
			// (get) Token: 0x06003243 RID: 12867 RVA: 0x0016FCBE File Offset: 0x0016E8BE
			// (set) Token: 0x06003244 RID: 12868 RVA: 0x0016FCC6 File Offset: 0x0016E8C6
			public int NextNameIndex
			{
				get
				{
					return this._nextNameIndex;
				}
				set
				{
					this._nextNameIndex = value;
				}
			}

			// Token: 0x06003245 RID: 12869 RVA: 0x0016FCCF File Offset: 0x0016E8CF
			public void Init(string prefix, string localName, string ns, int hashCode)
			{
				this._localName = localName;
				this._prefix = prefix;
				this._namespaceName = ns;
				this._hashCode = hashCode;
				this._nextNameIndex = 0;
			}

			// Token: 0x06003246 RID: 12870 RVA: 0x0016FCF5 File Offset: 0x0016E8F5
			public void Init(string text)
			{
				this._text = text;
				this._value = null;
			}

			// Token: 0x06003247 RID: 12871 RVA: 0x0016FD05 File Offset: 0x0016E905
			public void Init(XmlAtomicValue value)
			{
				this._text = null;
				this._value = value;
			}

			// Token: 0x06003248 RID: 12872 RVA: 0x0016FD15 File Offset: 0x0016E915
			public bool IsDuplicate(string localName, string ns, int hashCode)
			{
				if (this._localName != null && this._hashCode == hashCode && this._localName.Equals(localName) && this._namespaceName.Equals(ns))
				{
					this._localName = null;
					return true;
				}
				return false;
			}

			// Token: 0x04001C9C RID: 7324
			private string _localName;

			// Token: 0x04001C9D RID: 7325
			private string _prefix;

			// Token: 0x04001C9E RID: 7326
			private string _namespaceName;

			// Token: 0x04001C9F RID: 7327
			private string _text;

			// Token: 0x04001CA0 RID: 7328
			private XmlAtomicValue _value;

			// Token: 0x04001CA1 RID: 7329
			private int _hashCode;

			// Token: 0x04001CA2 RID: 7330
			private int _nextNameIndex;
		}
	}
}
