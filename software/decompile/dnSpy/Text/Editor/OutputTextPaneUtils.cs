using System;
using dnSpy.Contracts.Output;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000137 RID: 311
	internal static class OutputTextPaneUtils
	{
		// Token: 0x060009F8 RID: 2552 RVA: 0x0002DE2F File Offset: 0x0002C02F
		public static void AddInstance(IOutputTextPane outputTextPane, ITextView textView)
		{
			if (outputTextPane == null)
			{
				throw new ArgumentNullException("outputTextPane");
			}
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			textView.Properties.AddProperty(OutputTextPaneUtils.Key, outputTextPane);
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0002DE60 File Offset: 0x0002C060
		public static IOutputTextPane TryGetInstance(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			IOutputTextPane outputTextPane;
			textView.Properties.TryGetProperty<IOutputTextPane>(OutputTextPaneUtils.Key, out outputTextPane);
			return outputTextPane;
		}

		// Token: 0x04000358 RID: 856
		private static readonly object Key = typeof(OutputTextPaneUtils);
	}
}
