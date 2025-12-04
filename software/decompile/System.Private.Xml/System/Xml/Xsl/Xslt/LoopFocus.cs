using System;
using System.Xml.Xsl.Qil;
using System.Xml.Xsl.XPath;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000414 RID: 1044
	internal struct LoopFocus : IFocus
	{
		// Token: 0x06002AC4 RID: 10948 RVA: 0x0014886C File Offset: 0x0014746C
		public LoopFocus(XPathQilFactory f)
		{
			this._f = f;
			this._current = (this._cached = (this._last = null));
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x0014889C File Offset: 0x0014749C
		public void SetFocus(QilIterator current)
		{
			this._current = current;
			this._cached = (this._last = null);
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x06002AC6 RID: 10950 RVA: 0x001488C0 File Offset: 0x001474C0
		public bool IsFocusSet
		{
			get
			{
				return this._current != null;
			}
		}

		// Token: 0x06002AC7 RID: 10951 RVA: 0x001488CB File Offset: 0x001474CB
		public QilNode GetCurrent()
		{
			return this._current;
		}

		// Token: 0x06002AC8 RID: 10952 RVA: 0x001488D3 File Offset: 0x001474D3
		public QilNode GetPosition()
		{
			return this._f.XsltConvert(this._f.PositionOf(this._current), XmlQueryTypeFactory.DoubleX);
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x001488F6 File Offset: 0x001474F6
		public QilNode GetLast()
		{
			if (this._last == null)
			{
				this._last = this._f.Let(this._f.Double(0.0));
			}
			return this._last;
		}

		// Token: 0x06002ACA RID: 10954 RVA: 0x0014892B File Offset: 0x0014752B
		public void EnsureCache()
		{
			if (this._cached == null)
			{
				this._cached = this._f.Let(this._current.Binding);
				this._current.Binding = this._cached;
			}
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x00148962 File Offset: 0x00147562
		public void Sort(QilNode sortKeys)
		{
			if (sortKeys != null)
			{
				this.EnsureCache();
				this._current = this._f.For(this._f.Sort(this._current, sortKeys));
			}
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x00148990 File Offset: 0x00147590
		public QilLoop ConstructLoop(QilNode body)
		{
			if (this._last != null)
			{
				this.EnsureCache();
				this._last.Binding = this._f.XsltConvert(this._f.Length(this._cached), XmlQueryTypeFactory.DoubleX);
			}
			QilLoop qilLoop = this._f.BaseFactory.Loop(this._current, body);
			if (this._last != null)
			{
				qilLoop = this._f.BaseFactory.Loop(this._last, qilLoop);
			}
			if (this._cached != null)
			{
				qilLoop = this._f.BaseFactory.Loop(this._cached, qilLoop);
			}
			return qilLoop;
		}

		// Token: 0x040017A1 RID: 6049
		private readonly XPathQilFactory _f;

		// Token: 0x040017A2 RID: 6050
		private QilIterator _current;

		// Token: 0x040017A3 RID: 6051
		private QilIterator _cached;

		// Token: 0x040017A4 RID: 6052
		private QilIterator _last;
	}
}
