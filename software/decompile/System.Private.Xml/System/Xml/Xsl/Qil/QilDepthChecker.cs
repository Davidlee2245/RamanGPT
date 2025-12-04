using System;
using System.Collections.Generic;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x0200054D RID: 1357
	internal class QilDepthChecker
	{
		// Token: 0x06003752 RID: 14162 RVA: 0x0017B834 File Offset: 0x0017A434
		public static void Check(QilNode input)
		{
			if (LocalAppContextSwitches.LimitXPathComplexity)
			{
				new QilDepthChecker().Check(input, 0);
			}
		}

		// Token: 0x06003753 RID: 14163 RVA: 0x0017B84C File Offset: 0x0017A44C
		private void Check(QilNode input, int depth)
		{
			if (depth > 800)
			{
				throw XsltException.Create(SR.Xslt_InputTooComplex, Array.Empty<string>());
			}
			if (input is QilReference)
			{
				if (this._visitedRef.ContainsKey(input))
				{
					return;
				}
				this._visitedRef[input] = true;
			}
			int depth2 = depth + 1;
			for (int i = 0; i < input.Count; i++)
			{
				QilNode qilNode = input[i];
				if (qilNode != null)
				{
					this.Check(qilNode, depth2);
				}
			}
		}

		// Token: 0x04001E08 RID: 7688
		private readonly Dictionary<QilNode, bool> _visitedRef = new Dictionary<QilNode, bool>();
	}
}
