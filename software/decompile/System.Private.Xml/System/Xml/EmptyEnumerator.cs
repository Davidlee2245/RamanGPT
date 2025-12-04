using System;
using System.Collections;

namespace System.Xml
{
	// Token: 0x020000DE RID: 222
	internal sealed class EmptyEnumerator : IEnumerator
	{
		// Token: 0x06000B15 RID: 2837 RVA: 0x00070238 File Offset: 0x0006EE38
		bool IEnumerator.MoveNext()
		{
			return false;
		}

		// Token: 0x06000B16 RID: 2838 RVA: 0x00070D8A File Offset: 0x0006F98A
		void IEnumerator.Reset()
		{
		}

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x000877AA File Offset: 0x000863AA
		object IEnumerator.Current
		{
			get
			{
				throw new InvalidOperationException(SR.Xml_InvalidOperation);
			}
		}
	}
}
