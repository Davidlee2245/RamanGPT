using System;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000177 RID: 375
	internal interface IDsWpfTextViewImpl : IDsWpfTextView, IWpfTextView, ITextView, IPropertyOwner, IDsTextView, ICommandTargetCollectionProvider
	{
		// Token: 0x06000C3F RID: 3135
		bool IsMouseOverOverlayLayerElement(MouseEventArgs e);
	}
}
