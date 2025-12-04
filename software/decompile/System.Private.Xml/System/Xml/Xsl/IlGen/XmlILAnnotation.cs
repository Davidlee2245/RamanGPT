using System;
using System.Reflection;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.IlGen
{
	// Token: 0x02000561 RID: 1377
	internal class XmlILAnnotation : ListBase<object>
	{
		// Token: 0x06003806 RID: 14342 RVA: 0x0017F99C File Offset: 0x0017E59C
		public static XmlILAnnotation Write(QilNode nd)
		{
			XmlILAnnotation xmlILAnnotation = nd.Annotation as XmlILAnnotation;
			if (xmlILAnnotation == null)
			{
				xmlILAnnotation = new XmlILAnnotation(nd.Annotation);
				nd.Annotation = xmlILAnnotation;
			}
			return xmlILAnnotation;
		}

		// Token: 0x06003807 RID: 14343 RVA: 0x0017F9CC File Offset: 0x0017E5CC
		private XmlILAnnotation(object annPrev)
		{
			this._annPrev = annPrev;
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06003808 RID: 14344 RVA: 0x0017F9DB File Offset: 0x0017E5DB
		// (set) Token: 0x06003809 RID: 14345 RVA: 0x0017F9E3 File Offset: 0x0017E5E3
		public MethodInfo FunctionBinding
		{
			get
			{
				return this._funcMethod;
			}
			set
			{
				this._funcMethod = value;
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x0600380A RID: 14346 RVA: 0x0017F9EC File Offset: 0x0017E5EC
		// (set) Token: 0x0600380B RID: 14347 RVA: 0x0017F9F4 File Offset: 0x0017E5F4
		public int ArgumentPosition
		{
			get
			{
				return this._argPos;
			}
			set
			{
				this._argPos = value;
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x0600380C RID: 14348 RVA: 0x0017F9FD File Offset: 0x0017E5FD
		// (set) Token: 0x0600380D RID: 14349 RVA: 0x0017FA05 File Offset: 0x0017E605
		public IteratorDescriptor CachedIteratorDescriptor
		{
			get
			{
				return this._iterInfo;
			}
			set
			{
				this._iterInfo = value;
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x0600380E RID: 14350 RVA: 0x0017FA0E File Offset: 0x0017E60E
		// (set) Token: 0x0600380F RID: 14351 RVA: 0x0017FA16 File Offset: 0x0017E616
		public XmlILConstructInfo ConstructInfo
		{
			get
			{
				return this._constrInfo;
			}
			set
			{
				this._constrInfo = value;
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06003810 RID: 14352 RVA: 0x0017FA1F File Offset: 0x0017E61F
		// (set) Token: 0x06003811 RID: 14353 RVA: 0x0017FA27 File Offset: 0x0017E627
		public OptimizerPatterns Patterns
		{
			get
			{
				return this._optPatt;
			}
			set
			{
				this._optPatt = value;
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06003812 RID: 14354 RVA: 0x0017FA30 File Offset: 0x0017E630
		public override int Count
		{
			get
			{
				if (this._annPrev == null)
				{
					return 2;
				}
				return 3;
			}
		}

		// Token: 0x17000E39 RID: 3641
		public override object this[int index]
		{
			get
			{
				if (this._annPrev != null)
				{
					if (index == 0)
					{
						return this._annPrev;
					}
					index--;
				}
				object result;
				if (index != 0)
				{
					if (index != 1)
					{
						throw new IndexOutOfRangeException();
					}
					result = this._optPatt;
				}
				else
				{
					result = this._constrInfo;
				}
				return result;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x04001F57 RID: 8023
		private readonly object _annPrev;

		// Token: 0x04001F58 RID: 8024
		private MethodInfo _funcMethod;

		// Token: 0x04001F59 RID: 8025
		private int _argPos;

		// Token: 0x04001F5A RID: 8026
		private IteratorDescriptor _iterInfo;

		// Token: 0x04001F5B RID: 8027
		private XmlILConstructInfo _constrInfo;

		// Token: 0x04001F5C RID: 8028
		private OptimizerPatterns _optPatt;
	}
}
