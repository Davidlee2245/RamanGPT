using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000457 RID: 1111
	internal sealed class Avt
	{
		// Token: 0x06002D6D RID: 11629 RVA: 0x0015B953 File Offset: 0x0015A553
		private Avt(string constAvt)
		{
			this._constAvt = constAvt;
		}

		// Token: 0x06002D6E RID: 11630 RVA: 0x0015B964 File Offset: 0x0015A564
		private Avt(ArrayList eventList)
		{
			this._events = new TextEvent[eventList.Count];
			for (int i = 0; i < eventList.Count; i++)
			{
				this._events[i] = (TextEvent)eventList[i];
			}
		}

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06002D6F RID: 11631 RVA: 0x0015B9AD File Offset: 0x0015A5AD
		[MemberNotNullWhen(false, "_events")]
		public bool IsConstant
		{
			[MemberNotNullWhen(false, "_events")]
			get
			{
				return this._events == null;
			}
		}

		// Token: 0x06002D70 RID: 11632 RVA: 0x0015B9B8 File Offset: 0x0015A5B8
		internal string Evaluate(Processor processor, ActionFrame frame)
		{
			if (this.IsConstant)
			{
				return this._constAvt;
			}
			StringBuilder sharedStringBuilder = processor.GetSharedStringBuilder();
			for (int i = 0; i < this._events.Length; i++)
			{
				sharedStringBuilder.Append(this._events[i].Evaluate(processor, frame));
			}
			processor.ReleaseSharedStringBuilder();
			return sharedStringBuilder.ToString();
		}

		// Token: 0x06002D71 RID: 11633 RVA: 0x0015BA10 File Offset: 0x0015A610
		internal static Avt CompileAvt(Compiler compiler, string avtText)
		{
			bool flag;
			ArrayList eventList = compiler.CompileAvt(avtText, out flag);
			if (!flag)
			{
				return new Avt(eventList);
			}
			return new Avt(avtText);
		}

		// Token: 0x0400197F RID: 6527
		private readonly string _constAvt;

		// Token: 0x04001980 RID: 6528
		private readonly TextEvent[] _events;
	}
}
