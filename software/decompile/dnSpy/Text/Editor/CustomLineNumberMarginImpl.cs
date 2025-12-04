using System;
using System.Windows;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.Formatting;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Formatting;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000CF RID: 207
	internal sealed class CustomLineNumberMarginImpl : LineNumberMarginBase, ICustomLineNumberMargin
	{
		// Token: 0x0600076C RID: 1900 RVA: 0x00022032 File Offset: 0x00020232
		public CustomLineNumberMarginImpl(IWpfTextViewHost wpfTextViewHost, IClassificationFormatMapService classificationFormatMapService, ITextFormatterProvider textFormatterProvider) : base("dnSpy-CustomLineNumber", wpfTextViewHost, classificationFormatMapService, textFormatterProvider)
		{
			CustomLineNumberMargin.SetMargin(wpfTextViewHost.TextView, this);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x0002204E File Offset: 0x0002024E
		void ICustomLineNumberMargin.SetOwner(ICustomLineNumberMarginOwner owner)
		{
			if (this.owner != null)
			{
				throw new InvalidOperationException();
			}
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this.owner = owner;
			if (base.Visibility == Visibility.Visible)
			{
				owner.OnVisible();
			}
			base.RefreshMargin();
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x00022088 File Offset: 0x00020288
		protected override int? GetLineNumber(ITextViewLine viewLine, ref LineNumberMarginBase.LineNumberState state)
		{
			if (this.owner == null)
			{
				return null;
			}
			CustomLineNumberMarginImpl.CustomLineNumberState customState;
			if (state == null)
			{
				state = (customState = new CustomLineNumberMarginImpl.CustomLineNumberState());
			}
			else
			{
				customState = (CustomLineNumberMarginImpl.CustomLineNumberState)state;
			}
			if (state.SnapshotLine == null || state.SnapshotLine.EndIncludingLineBreak != viewLine.Start)
			{
				state.SnapshotLine = viewLine.Start.GetContainingLine();
			}
			else
			{
				state.SnapshotLine = state.SnapshotLine.Snapshot.GetLineFromLineNumber(state.SnapshotLine.LineNumber + 1);
			}
			return this.owner.GetLineNumber(viewLine, state.SnapshotLine, ref customState.State);
		}

		// Token: 0x0600076F RID: 1903 RVA: 0x00022138 File Offset: 0x00020338
		protected override int? GetMaxLineDigitsCore()
		{
			ICustomLineNumberMarginOwner customLineNumberMarginOwner = this.owner;
			if (customLineNumberMarginOwner == null)
			{
				return null;
			}
			return customLineNumberMarginOwner.GetMaxLineNumberDigits();
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00022160 File Offset: 0x00020360
		protected override TextFormattingRunProperties GetLineNumberTextFormattingRunProperties(ITextViewLine viewLine, LineNumberMarginBase.LineNumberState state, int lineNumber)
		{
			if (this.owner == null)
			{
				throw new InvalidOperationException();
			}
			CustomLineNumberMarginImpl.CustomLineNumberState customState = (CustomLineNumberMarginImpl.CustomLineNumberState)state;
			return this.owner.GetLineNumberTextFormattingRunProperties(viewLine, customState.SnapshotLine, lineNumber, customState.State);
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x0002219B File Offset: 0x0002039B
		protected override TextFormattingRunProperties GetDefaultTextFormattingRunProperties()
		{
			ICustomLineNumberMarginOwner customLineNumberMarginOwner = this.owner;
			if (customLineNumberMarginOwner == null)
			{
				return null;
			}
			return customLineNumberMarginOwner.GetDefaultTextFormattingRunProperties();
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x000221AE File Offset: 0x000203AE
		protected override void OnTextPropertiesChangedCore()
		{
			ICustomLineNumberMarginOwner customLineNumberMarginOwner = this.owner;
			if (customLineNumberMarginOwner == null)
			{
				return;
			}
			customLineNumberMarginOwner.OnTextPropertiesChanged(this.classificationFormatMap);
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x000221C6 File Offset: 0x000203C6
		protected override void RegisterEventsCore()
		{
			ICustomLineNumberMarginOwner customLineNumberMarginOwner = this.owner;
			if (customLineNumberMarginOwner == null)
			{
				return;
			}
			customLineNumberMarginOwner.OnVisible();
		}

		// Token: 0x06000774 RID: 1908 RVA: 0x000221D8 File Offset: 0x000203D8
		protected override void UnregisterEventsCore()
		{
			ICustomLineNumberMarginOwner customLineNumberMarginOwner = this.owner;
			if (customLineNumberMarginOwner == null)
			{
				return;
			}
			customLineNumberMarginOwner.OnInvisible();
		}

		// Token: 0x04000284 RID: 644
		private ICustomLineNumberMarginOwner owner;

		// Token: 0x020007C7 RID: 1991
		private sealed class CustomLineNumberState : LineNumberMarginBase.LineNumberState
		{
			// Token: 0x04001801 RID: 6145
			public object State;
		}
	}
}
