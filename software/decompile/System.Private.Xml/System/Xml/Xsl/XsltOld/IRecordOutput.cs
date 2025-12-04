using System;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000476 RID: 1142
	internal interface IRecordOutput
	{
		// Token: 0x06002E90 RID: 11920
		Processor.OutputResult RecordDone(RecordBuilder record);

		// Token: 0x06002E91 RID: 11921
		void TheEnd();
	}
}
