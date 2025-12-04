using System;
using System.Xml.XPath;

namespace System.Xml.Xsl.Runtime
{
	// Token: 0x020004D9 RID: 1241
	internal sealed class RtfTreeNavigator : RtfNavigator
	{
		// Token: 0x06003199 RID: 12697 RVA: 0x0016DFD4 File Offset: 0x0016CBD4
		public RtfTreeNavigator(XmlEventCache events, XmlNameTable nameTable)
		{
			this._events = events;
			this._constr = new NavigatorConstructor();
			this._nameTable = nameTable;
		}

		// Token: 0x0600319A RID: 12698 RVA: 0x0016DFF5 File Offset: 0x0016CBF5
		public RtfTreeNavigator(RtfTreeNavigator that)
		{
			this._events = that._events;
			this._constr = that._constr;
			this._nameTable = that._nameTable;
		}

		// Token: 0x0600319B RID: 12699 RVA: 0x0016E021 File Offset: 0x0016CC21
		public override void CopyToWriter(XmlWriter writer)
		{
			this._events.EventsToWriter(writer);
		}

		// Token: 0x0600319C RID: 12700 RVA: 0x0016E02F File Offset: 0x0016CC2F
		public override XPathNavigator ToNavigator()
		{
			return this._constr.GetNavigator(this._events, this._nameTable);
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x0600319D RID: 12701 RVA: 0x0016E048 File Offset: 0x0016CC48
		public override string Value
		{
			get
			{
				return this._events.EventsToString();
			}
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x0600319E RID: 12702 RVA: 0x0016E055 File Offset: 0x0016CC55
		public override string BaseURI
		{
			get
			{
				return this._events.BaseUri;
			}
		}

		// Token: 0x0600319F RID: 12703 RVA: 0x0016E062 File Offset: 0x0016CC62
		public override XPathNavigator Clone()
		{
			return new RtfTreeNavigator(this);
		}

		// Token: 0x060031A0 RID: 12704 RVA: 0x0016E06C File Offset: 0x0016CC6C
		public override bool MoveTo(XPathNavigator other)
		{
			RtfTreeNavigator rtfTreeNavigator = other as RtfTreeNavigator;
			if (rtfTreeNavigator != null)
			{
				this._events = rtfTreeNavigator._events;
				this._constr = rtfTreeNavigator._constr;
				this._nameTable = rtfTreeNavigator._nameTable;
				return true;
			}
			return false;
		}

		// Token: 0x04001C0B RID: 7179
		private XmlEventCache _events;

		// Token: 0x04001C0C RID: 7180
		private NavigatorConstructor _constr;

		// Token: 0x04001C0D RID: 7181
		private XmlNameTable _nameTable;
	}
}
