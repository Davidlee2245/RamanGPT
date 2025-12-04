using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Editor.OptionsExtensionMethods;
using Microsoft.VisualStudio.Text.Formatting;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000CC RID: 204
	internal sealed class CurrentLineHighlighter
	{
		// Token: 0x06000754 RID: 1876 RVA: 0x00021970 File Offset: 0x0001FB70
		public CurrentLineHighlighter(IWpfTextView wpfTextView, IEditorFormatMap editorFormatMap)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			if (editorFormatMap == null)
			{
				throw new ArgumentNullException("editorFormatMap");
			}
			this.editorFormatMap = editorFormatMap;
			this.currentLineHighlighterElement = new CurrentLineHighlighterElement();
			wpfTextView.Closed += this.WpfTextView_Closed;
			wpfTextView.Options.OptionChanged += this.Options_OptionChanged;
			this.UpdateEnableState();
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x000219E9 File Offset: 0x0001FBE9
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "Adornments/HighlightCurrentLine/Enable")
			{
				this.UpdateEnableState();
			}
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00021A04 File Offset: 0x0001FC04
		private void UpdateEnableState()
		{
			this.enabled = this.wpfTextView.Options.IsHighlightCurrentLineEnabled();
			if (this.enabled)
			{
				if (this.adornmentLayer == null)
				{
					this.adornmentLayer = this.wpfTextView.GetAdornmentLayer("CurrentLineHighlighter");
				}
				if (!this.hasHookedEvents)
				{
					this.RegisterEnabledEvents();
					this.isActive = this.wpfTextView.HasAggregateFocus;
					this.selectionIsEmpty = this.wpfTextView.Selection.IsEmpty;
					this.isActive = this.wpfTextView.HasAggregateFocus;
					this.UpdateLineElementBrushes();
					this.PositionLineElement();
					return;
				}
			}
			else
			{
				IAdornmentLayer adornmentLayer = this.adornmentLayer;
				if (adornmentLayer != null)
				{
					adornmentLayer.RemoveAllAdornments();
				}
				if (this.hasHookedEvents)
				{
					this.UnregisterEnabledEvents();
				}
			}
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00021AC0 File Offset: 0x0001FCC0
		private void RegisterEnabledEvents()
		{
			if (this.hasHookedEvents)
			{
				return;
			}
			this.editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
			this.wpfTextView.GotAggregateFocus += this.WpfTextView_GotAggregateFocus;
			this.wpfTextView.LostAggregateFocus += this.WpfTextView_LostAggregateFocus;
			this.wpfTextView.Selection.SelectionChanged += this.Selection_SelectionChanged;
			this.wpfTextView.Caret.PositionChanged += this.Caret_PositionChanged;
			this.wpfTextView.LayoutChanged += this.WpfTextView_LayoutChanged;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00021B6C File Offset: 0x0001FD6C
		private void UnregisterEnabledEvents()
		{
			this.hasHookedEvents = false;
			this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
			this.wpfTextView.GotAggregateFocus -= this.WpfTextView_GotAggregateFocus;
			this.wpfTextView.LostAggregateFocus -= this.WpfTextView_LostAggregateFocus;
			this.wpfTextView.Selection.SelectionChanged -= this.Selection_SelectionChanged;
			this.wpfTextView.Caret.PositionChanged -= this.Caret_PositionChanged;
			this.wpfTextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00021C14 File Offset: 0x0001FE14
		private void PositionLineElement()
		{
			if (!this.selectionIsEmpty || !this.enabled)
			{
				IAdornmentLayer adornmentLayer = this.adornmentLayer;
				if (adornmentLayer == null)
				{
					return;
				}
				adornmentLayer.RemoveAllAdornments();
				return;
			}
			else
			{
				ITextViewLine line = this.wpfTextView.Caret.ContainingTextViewLine;
				if (line.IsVisible())
				{
					if (this.adornmentLayer.IsEmpty)
					{
						this.adornmentLayer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, null, this.currentLineHighlighterElement, null);
					}
					Canvas.SetLeft(this.currentLineHighlighterElement, this.wpfTextView.ViewportLeft);
					Canvas.SetTop(this.currentLineHighlighterElement, line.TextTop);
					this.currentLineHighlighterElement.SetLine(line, this.wpfTextView.ViewportWidth);
					return;
				}
				this.adornmentLayer.RemoveAllAdornments();
				return;
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00021CD0 File Offset: 0x0001FED0
		private void WpfTextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			this.PositionLineElement();
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x00021CD8 File Offset: 0x0001FED8
		private void Caret_PositionChanged(object sender, CaretPositionChangedEventArgs e)
		{
			this.PositionLineElement();
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00021CE0 File Offset: 0x0001FEE0
		private void Selection_SelectionChanged(object sender, EventArgs e)
		{
			bool newSelectionIsEmpty = this.wpfTextView.Selection.IsEmpty;
			if (this.selectionIsEmpty == newSelectionIsEmpty)
			{
				return;
			}
			this.selectionIsEmpty = newSelectionIsEmpty;
			this.PositionLineElement();
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00021D15 File Offset: 0x0001FF15
		private void WpfTextView_GotAggregateFocus(object sender, EventArgs e)
		{
			this.UpdateFocus();
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x00021D1D File Offset: 0x0001FF1D
		private void WpfTextView_LostAggregateFocus(object sender, EventArgs e)
		{
			this.UpdateFocus();
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00021D28 File Offset: 0x0001FF28
		private void UpdateFocus()
		{
			bool newIsActive = this.wpfTextView.HasAggregateFocus;
			if (newIsActive == this.isActive)
			{
				return;
			}
			this.isActive = newIsActive;
			this.UpdateLineElementBrushes();
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00021D58 File Offset: 0x0001FF58
		private void UpdateLineElementBrushes()
		{
			ResourceDictionary props = this.editorFormatMap.GetProperties(this.isActive ? "CurrentLine" : "CurrentLineNoFocus");
			this.currentLineHighlighterElement.ForegroundBrush = ResourceDictionaryUtilities.GetForegroundBrush(props, null);
			this.currentLineHighlighterElement.BackgroundBrush = ResourceDictionaryUtilities.GetBackgroundBrush(props, null);
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00021DA9 File Offset: 0x0001FFA9
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if ((this.isActive && e.ChangedItems.Contains("CurrentLine")) || (!this.isActive && e.ChangedItems.Contains("CurrentLineNoFocus")))
			{
				this.UpdateLineElementBrushes();
			}
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00021DE8 File Offset: 0x0001FFE8
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.Options.OptionChanged -= this.Options_OptionChanged;
			this.UnregisterEnabledEvents();
			CurrentLineHighlighterWpfTextViewCreationListener.RemoveFromProperties(this.wpfTextView);
		}

		// Token: 0x04000273 RID: 627
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("CurrentLineHighlighter")]
		[Order(After = "dnSpy-BottomLayer", Before = "dnSpy-TopLayer")]
		[Order(Before = "Caret")]
		[Order(Before = "SelectionAndProvisionHighlight")]
		[Order(Before = "Text")]
		[Order(Before = "TextMarker")]
		[Order(Before = "dnSpy-GlyphTextMarker")]
		[Order(After = "Outlining")]
		private static AdornmentLayerDefinition theAdornmentLayerDefinition;

		// Token: 0x04000274 RID: 628
		private readonly IWpfTextView wpfTextView;

		// Token: 0x04000275 RID: 629
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x04000276 RID: 630
		private readonly CurrentLineHighlighterElement currentLineHighlighterElement;

		// Token: 0x04000277 RID: 631
		private IAdornmentLayer adornmentLayer;

		// Token: 0x04000278 RID: 632
		private bool isActive;

		// Token: 0x04000279 RID: 633
		private bool selectionIsEmpty;

		// Token: 0x0400027A RID: 634
		private bool enabled;

		// Token: 0x0400027B RID: 635
		private bool hasHookedEvents;
	}
}
