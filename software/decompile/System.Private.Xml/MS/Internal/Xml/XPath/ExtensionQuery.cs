using System;
using System.Xml.XPath;
using System.Xml.Xsl;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x0200001E RID: 30
	internal abstract class ExtensionQuery : Query
	{
		// Token: 0x060000A6 RID: 166 RVA: 0x00071418 File Offset: 0x00070018
		public ExtensionQuery(string prefix, string name)
		{
			this.prefix = prefix;
			this.name = name;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00071430 File Offset: 0x00070030
		protected ExtensionQuery(ExtensionQuery other) : base(other)
		{
			this.prefix = other.prefix;
			this.name = other.name;
			this.xsltContext = other.xsltContext;
			this._queryIterator = (ResetableIterator)Query.Clone(other._queryIterator);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0007147E File Offset: 0x0007007E
		public override void Reset()
		{
			if (this._queryIterator != null)
			{
				this._queryIterator.Reset();
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00071493 File Offset: 0x00070093
		public override XPathNavigator Current
		{
			get
			{
				if (this._queryIterator == null)
				{
					throw XPathException.Create(SR.Xp_NodeSetExpected);
				}
				if (this._queryIterator.CurrentPosition == 0)
				{
					this.Advance();
				}
				return this._queryIterator.Current;
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000714C7 File Offset: 0x000700C7
		public override XPathNavigator Advance()
		{
			if (this._queryIterator == null)
			{
				throw XPathException.Create(SR.Xp_NodeSetExpected);
			}
			if (this._queryIterator.MoveNext())
			{
				return this._queryIterator.Current;
			}
			return null;
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000AB RID: 171 RVA: 0x000714F6 File Offset: 0x000700F6
		public override int CurrentPosition
		{
			get
			{
				if (this._queryIterator != null)
				{
					return this._queryIterator.CurrentPosition;
				}
				return 0;
			}
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00071510 File Offset: 0x00070110
		protected object ProcessResult(object value)
		{
			if (value is string)
			{
				return value;
			}
			if (value is double)
			{
				return value;
			}
			if (value is bool)
			{
				return value;
			}
			if (value is XPathNavigator)
			{
				return value;
			}
			if (value is int)
			{
				return (double)((int)value);
			}
			if (value == null)
			{
				this._queryIterator = XPathEmptyIterator.Instance;
				return this;
			}
			ResetableIterator resetableIterator = value as ResetableIterator;
			if (resetableIterator != null)
			{
				this._queryIterator = (ResetableIterator)resetableIterator.Clone();
				return this;
			}
			XPathNodeIterator xpathNodeIterator = value as XPathNodeIterator;
			if (xpathNodeIterator != null)
			{
				this._queryIterator = new XPathArrayIterator(xpathNodeIterator);
				return this;
			}
			IXPathNavigable ixpathNavigable = value as IXPathNavigable;
			if (ixpathNavigable != null)
			{
				return ixpathNavigable.CreateNavigator();
			}
			if (value is short)
			{
				return (double)((short)value);
			}
			if (value is long)
			{
				return (double)((long)value);
			}
			if (value is uint)
			{
				return (uint)value;
			}
			if (value is ushort)
			{
				return (double)((ushort)value);
			}
			if (value is ulong)
			{
				return (ulong)value;
			}
			if (value is float)
			{
				return (double)((float)value);
			}
			if (value is decimal)
			{
				return (double)((decimal)value);
			}
			return value.ToString();
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00071650 File Offset: 0x00070250
		protected string QName
		{
			get
			{
				if (this.prefix.Length == 0)
				{
					return this.name;
				}
				return this.prefix + ":" + this.name;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000AE RID: 174 RVA: 0x0007167C File Offset: 0x0007027C
		public override int Count
		{
			get
			{
				if (this._queryIterator != null)
				{
					return this._queryIterator.Count;
				}
				return 1;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00071693 File Offset: 0x00070293
		public override XPathResultType StaticType
		{
			get
			{
				return XPathResultType.Any;
			}
		}

		// Token: 0x04000047 RID: 71
		protected string prefix;

		// Token: 0x04000048 RID: 72
		protected string name;

		// Token: 0x04000049 RID: 73
		protected XsltContext xsltContext;

		// Token: 0x0400004A RID: 74
		private ResetableIterator _queryIterator;
	}
}
