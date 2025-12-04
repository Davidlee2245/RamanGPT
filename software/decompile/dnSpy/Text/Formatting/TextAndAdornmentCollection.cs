using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Formatting
{
	// Token: 0x020000B3 RID: 179
	internal sealed class TextAndAdornmentCollection : ReadOnlyCollection<ISequenceElement>, ITextAndAdornmentCollection, IList<ISequenceElement>, ICollection<ISequenceElement>, IEnumerable<ISequenceElement>, IEnumerable
	{
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0001D9EB File Offset: 0x0001BBEB
		public ITextAndAdornmentSequencer Sequencer { get; }

		// Token: 0x06000686 RID: 1670 RVA: 0x0001D9F3 File Offset: 0x0001BBF3
		public TextAndAdornmentCollection(ITextAndAdornmentSequencer textAndAdornmentSequencer, IList<ISequenceElement> list) : base(list)
		{
			if (textAndAdornmentSequencer == null)
			{
				throw new ArgumentNullException("textAndAdornmentSequencer");
			}
			this.Sequencer = textAndAdornmentSequencer;
		}
	}
}
