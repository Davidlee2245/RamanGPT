using System;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.XPath;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000412 RID: 1042
	internal struct SingletonFocus : IFocus
	{
		// Token: 0x06002AB8 RID: 10936 RVA: 0x00148703 File Offset: 0x00147303
		public SingletonFocus(XPathQilFactory f)
		{
			this._f = f;
			this._focusType = SingletonFocusType.None;
			this._current = null;
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x0014871A File Offset: 0x0014731A
		public void SetFocus(SingletonFocusType focusType)
		{
			this._focusType = focusType;
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x00148723 File Offset: 0x00147323
		public void SetFocus(QilIterator current)
		{
			if (current != null)
			{
				this._focusType = SingletonFocusType.Iterator;
				this._current = current;
				return;
			}
			this._focusType = SingletonFocusType.None;
			this._current = null;
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x00148748 File Offset: 0x00147348
		public QilNode GetCurrent()
		{
			SingletonFocusType focusType = this._focusType;
			if (focusType == SingletonFocusType.InitialDocumentNode)
			{
				return this._f.Root(this._f.XmlContext());
			}
			if (focusType != SingletonFocusType.InitialContextNode)
			{
				return this._current;
			}
			return this._f.XmlContext();
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x0014878F File Offset: 0x0014738F
		public QilNode GetPosition()
		{
			return this._f.Double(1.0);
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x0014878F File Offset: 0x0014738F
		public QilNode GetLast()
		{
			return this._f.Double(1.0);
		}

		// Token: 0x0400179A RID: 6042
		private readonly XPathQilFactory _f;

		// Token: 0x0400179B RID: 6043
		private SingletonFocusType _focusType;

		// Token: 0x0400179C RID: 6044
		private QilIterator _current;
	}
}
