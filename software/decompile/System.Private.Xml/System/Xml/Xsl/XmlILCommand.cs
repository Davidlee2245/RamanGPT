using System;
using System.Xml.Xsl.Runtime;

namespace System.Xml.Xsl
{
	// Token: 0x020003E7 RID: 999
	internal class XmlILCommand
	{
		// Token: 0x06002937 RID: 10551 RVA: 0x00140FF1 File Offset: 0x0013FBF1
		public XmlILCommand(ExecuteDelegate delExec, XmlQueryStaticData staticData)
		{
			this._delExec = delExec;
			this._staticData = staticData;
		}

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x06002938 RID: 10552 RVA: 0x00141007 File Offset: 0x0013FC07
		public XmlQueryStaticData StaticData
		{
			get
			{
				return this._staticData;
			}
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x00141010 File Offset: 0x0013FC10
		public void Execute(object defaultDocument, XmlResolver dataSources, XsltArgumentList argumentList, XmlWriter writer)
		{
			try
			{
				if (writer is XmlAsyncCheckWriter)
				{
					writer = ((XmlAsyncCheckWriter)writer).CoreWriter;
				}
				XmlWellFormedWriter xmlWellFormedWriter = writer as XmlWellFormedWriter;
				if (xmlWellFormedWriter != null && xmlWellFormedWriter.RawWriter != null && xmlWellFormedWriter.WriteState == WriteState.Start && xmlWellFormedWriter.Settings.ConformanceLevel != ConformanceLevel.Document)
				{
					this.Execute(defaultDocument, dataSources, argumentList, new XmlMergeSequenceWriter(xmlWellFormedWriter.RawWriter));
				}
				else
				{
					this.Execute(defaultDocument, dataSources, argumentList, new XmlMergeSequenceWriter(new XmlRawWriterWrapper(writer)));
				}
			}
			finally
			{
				writer.Flush();
			}
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x001410A4 File Offset: 0x0013FCA4
		private void Execute(object defaultDocument, XmlResolver dataSources, XsltArgumentList argumentList, XmlSequenceWriter results)
		{
			if (dataSources == null)
			{
				dataSources = XmlNullResolver.Singleton;
			}
			this._delExec(new XmlQueryRuntime(this._staticData, defaultDocument, dataSources, argumentList, results));
		}

		// Token: 0x04001699 RID: 5785
		private readonly ExecuteDelegate _delExec;

		// Token: 0x0400169A RID: 5786
		private readonly XmlQueryStaticData _staticData;
	}
}
