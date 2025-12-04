using System;
using System.Xml.Xsl.Qil;

namespace System.Xml.Xsl.Xslt
{
	// Token: 0x02000420 RID: 1056
	internal class ReferenceReplacer : QilReplaceVisitor
	{
		// Token: 0x06002AFF RID: 11007 RVA: 0x0014A2C5 File Offset: 0x00148EC5
		public ReferenceReplacer(QilFactory f) : base(f)
		{
		}

		// Token: 0x06002B00 RID: 11008 RVA: 0x0014A2CE File Offset: 0x00148ECE
		public QilNode Replace(QilNode expr, QilReference lookFor, QilReference replaceBy)
		{
			QilDepthChecker.Check(expr);
			this._lookFor = lookFor;
			this._replaceBy = replaceBy;
			return this.VisitAssumeReference(expr);
		}

		// Token: 0x06002B01 RID: 11009 RVA: 0x0014A2EB File Offset: 0x00148EEB
		protected override QilNode VisitReference(QilNode n)
		{
			if (n != this._lookFor)
			{
				return n;
			}
			return this._replaceBy;
		}

		// Token: 0x04001843 RID: 6211
		private QilReference _lookFor;

		// Token: 0x04001844 RID: 6212
		private QilReference _replaceBy;
	}
}
