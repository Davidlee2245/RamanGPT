using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000647 RID: 1607
	[NullableContext(2)]
	[Nullable(0)]
	public struct XmlDeserializationEvents
	{
		// Token: 0x17001049 RID: 4169
		// (get) Token: 0x06004332 RID: 17202 RVA: 0x001D6F28 File Offset: 0x001D5B28
		// (set) Token: 0x06004333 RID: 17203 RVA: 0x001D6F30 File Offset: 0x001D5B30
		public XmlNodeEventHandler OnUnknownNode
		{
			get
			{
				return this._onUnknownNode;
			}
			set
			{
				this._onUnknownNode = value;
			}
		}

		// Token: 0x1700104A RID: 4170
		// (get) Token: 0x06004334 RID: 17204 RVA: 0x001D6F39 File Offset: 0x001D5B39
		// (set) Token: 0x06004335 RID: 17205 RVA: 0x001D6F41 File Offset: 0x001D5B41
		public XmlAttributeEventHandler OnUnknownAttribute
		{
			get
			{
				return this._onUnknownAttribute;
			}
			set
			{
				this._onUnknownAttribute = value;
			}
		}

		// Token: 0x1700104B RID: 4171
		// (get) Token: 0x06004336 RID: 17206 RVA: 0x001D6F4A File Offset: 0x001D5B4A
		// (set) Token: 0x06004337 RID: 17207 RVA: 0x001D6F52 File Offset: 0x001D5B52
		public XmlElementEventHandler OnUnknownElement
		{
			get
			{
				return this._onUnknownElement;
			}
			set
			{
				this._onUnknownElement = value;
			}
		}

		// Token: 0x1700104C RID: 4172
		// (get) Token: 0x06004338 RID: 17208 RVA: 0x001D6F5B File Offset: 0x001D5B5B
		// (set) Token: 0x06004339 RID: 17209 RVA: 0x001D6F63 File Offset: 0x001D5B63
		public UnreferencedObjectEventHandler OnUnreferencedObject
		{
			get
			{
				return this._onUnreferencedObject;
			}
			set
			{
				this._onUnreferencedObject = value;
			}
		}

		// Token: 0x04002383 RID: 9091
		private XmlNodeEventHandler _onUnknownNode;

		// Token: 0x04002384 RID: 9092
		private XmlAttributeEventHandler _onUnknownAttribute;

		// Token: 0x04002385 RID: 9093
		private XmlElementEventHandler _onUnknownElement;

		// Token: 0x04002386 RID: 9094
		private UnreferencedObjectEventHandler _onUnreferencedObject;

		// Token: 0x04002387 RID: 9095
		internal object sender;
	}
}
