using System;
using System.ComponentModel.Composition;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Projection;

namespace dnSpy.Text.Projection
{
	// Token: 0x02000076 RID: 118
	[Export(typeof(IBufferGraphFactoryService))]
	internal sealed class BufferGraphFactoryService : IBufferGraphFactoryService
	{
		// Token: 0x06000428 RID: 1064 RVA: 0x000133AC File Offset: 0x000115AC
		public IBufferGraph CreateBufferGraph(ITextBuffer textBuffer)
		{
			if (textBuffer == null)
			{
				throw new ArgumentNullException("textBuffer");
			}
			return textBuffer.Properties.GetOrCreateSingletonProperty<BufferGraph>(typeof(BufferGraph), () => new BufferGraph(textBuffer));
		}
	}
}
