using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.OptionsExtensionMethods;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Text.Editor;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000419 RID: 1049
	internal sealed class CurrentLineHighlighter
	{
		// Token: 0x060022D3 RID: 8915 RVA: 0x0008FAF0 File Offset: 0x0008DCF0
		public CurrentLineHighlighter(WpfHexView wpfHexView, IEditorFormatMap editorFormatMap)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
			if (editorFormatMap == null)
			{
				throw new ArgumentNullException("editorFormatMap");
			}
			this.editorFormatMap = editorFormatMap;
			this.currentLineHighlighterElement = new CurrentLineHighlighterElement();
			wpfHexView.Closed += this.WpfHexView_Closed;
			wpfHexView.Options.OptionChanged += this.Options_OptionChanged;
			this.UpdateEnableState();
		}

		// Token: 0x060022D4 RID: 8916 RVA: 0x0008FB69 File Offset: 0x0008DD69
		private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
		{
			if (e.OptionId == "WpfHexView/EnableHighlightCurrentLine")
			{
				this.UpdateEnableState();
			}
		}

		// Token: 0x060022D5 RID: 8917 RVA: 0x0008FB84 File Offset: 0x0008DD84
		private void UpdateEnableState()
		{
			this.enabled = this.wpfHexView.Options.IsHighlightCurrentLineEnabled();
			if (this.enabled)
			{
				if (this.adornmentLayer == null)
				{
					this.adornmentLayer = this.wpfHexView.GetAdornmentLayer("hex-CurrentLineHighlighter");
				}
				if (!this.hasHookedEvents)
				{
					this.RegisterEnabledEvents();
					this.isActive = this.wpfHexView.HasAggregateFocus;
					this.selectionIsEmpty = this.wpfHexView.Selection.IsEmpty;
					this.isActive = this.wpfHexView.HasAggregateFocus;
					this.UpdateLineElementBrushes();
					this.PositionLineElement();
					return;
				}
			}
			else
			{
				HexAdornmentLayer hexAdornmentLayer = this.adornmentLayer;
				if (hexAdornmentLayer != null)
				{
					hexAdornmentLayer.RemoveAllAdornments();
				}
				if (this.hasHookedEvents)
				{
					this.UnregisterEnabledEvents();
				}
			}
		}

		// Token: 0x060022D6 RID: 8918 RVA: 0x0008FC40 File Offset: 0x0008DE40
		private void RegisterEnabledEvents()
		{
			if (this.hasHookedEvents)
			{
				return;
			}
			this.editorFormatMap.FormatMappingChanged += this.EditorFormatMap_FormatMappingChanged;
			this.wpfHexView.GotAggregateFocus += this.WpfHexView_GotAggregateFocus;
			this.wpfHexView.LostAggregateFocus += this.WpfHexView_LostAggregateFocus;
			this.wpfHexView.Selection.SelectionChanged += this.Selection_SelectionChanged;
			this.wpfHexView.Caret.PositionChanged += this.Caret_PositionChanged;
			this.wpfHexView.LayoutChanged += this.WpfHexView_LayoutChanged;
		}

		// Token: 0x060022D7 RID: 8919 RVA: 0x0008FCEC File Offset: 0x0008DEEC
		private void UnregisterEnabledEvents()
		{
			this.hasHookedEvents = false;
			this.editorFormatMap.FormatMappingChanged -= this.EditorFormatMap_FormatMappingChanged;
			this.wpfHexView.GotAggregateFocus -= this.WpfHexView_GotAggregateFocus;
			this.wpfHexView.LostAggregateFocus -= this.WpfHexView_LostAggregateFocus;
			this.wpfHexView.Selection.SelectionChanged -= this.Selection_SelectionChanged;
			this.wpfHexView.Caret.PositionChanged -= this.Caret_PositionChanged;
			this.wpfHexView.LayoutChanged -= this.WpfHexView_LayoutChanged;
		}

		// Token: 0x060022D8 RID: 8920 RVA: 0x0008FD94 File Offset: 0x0008DF94
		private void PositionLineElement()
		{
			if (!this.selectionIsEmpty || !this.enabled)
			{
				HexAdornmentLayer hexAdornmentLayer = this.adornmentLayer;
				if (hexAdornmentLayer == null)
				{
					return;
				}
				hexAdornmentLayer.RemoveAllAdornments();
				return;
			}
			else
			{
				HexViewLine line = this.wpfHexView.Caret.ContainingHexViewLine;
				if (line.IsVisible())
				{
					if (this.adornmentLayer.IsEmpty)
					{
						this.adornmentLayer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, null, this.currentLineHighlighterElement, null);
					}
					Canvas.SetLeft(this.currentLineHighlighterElement, this.wpfHexView.ViewportLeft);
					Canvas.SetTop(this.currentLineHighlighterElement, line.TextTop);
					this.currentLineHighlighterElement.SetLine(line, this.wpfHexView.ViewportWidth);
					return;
				}
				this.adornmentLayer.RemoveAllAdornments();
				return;
			}
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x0008FE50 File Offset: 0x0008E050
		private void WpfHexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			this.PositionLineElement();
		}

		// Token: 0x060022DA RID: 8922 RVA: 0x0008FE58 File Offset: 0x0008E058
		private void Caret_PositionChanged(object sender, HexCaretPositionChangedEventArgs e)
		{
			this.PositionLineElement();
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x0008FE60 File Offset: 0x0008E060
		private void Selection_SelectionChanged(object sender, EventArgs e)
		{
			bool newSelectionIsEmpty = this.wpfHexView.Selection.IsEmpty;
			if (this.selectionIsEmpty == newSelectionIsEmpty)
			{
				return;
			}
			this.selectionIsEmpty = newSelectionIsEmpty;
			this.PositionLineElement();
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x0008FE95 File Offset: 0x0008E095
		private void WpfHexView_GotAggregateFocus(object sender, EventArgs e)
		{
			this.UpdateFocus();
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x0008FE9D File Offset: 0x0008E09D
		private void WpfHexView_LostAggregateFocus(object sender, EventArgs e)
		{
			this.UpdateFocus();
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x0008FEA8 File Offset: 0x0008E0A8
		private void UpdateFocus()
		{
			bool newIsActive = this.wpfHexView.HasAggregateFocus;
			if (newIsActive == this.isActive)
			{
				return;
			}
			this.isActive = newIsActive;
			this.UpdateLineElementBrushes();
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x0008FED8 File Offset: 0x0008E0D8
		private void UpdateLineElementBrushes()
		{
			ResourceDictionary props = this.editorFormatMap.GetProperties(this.isActive ? "HexCurrentLine" : "HexCurrentLineNoFocus");
			this.currentLineHighlighterElement.ForegroundBrush = ResourceDictionaryUtilities.GetForegroundBrush(props, null);
			this.currentLineHighlighterElement.BackgroundBrush = ResourceDictionaryUtilities.GetBackgroundBrush(props, null);
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x0008FF29 File Offset: 0x0008E129
		private void EditorFormatMap_FormatMappingChanged(object sender, FormatItemsEventArgs e)
		{
			if ((this.isActive && e.ChangedItems.Contains("HexCurrentLine")) || (!this.isActive && e.ChangedItems.Contains("HexCurrentLineNoFocus")))
			{
				this.UpdateLineElementBrushes();
			}
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x0008FF68 File Offset: 0x0008E168
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			this.wpfHexView.Options.OptionChanged -= this.Options_OptionChanged;
			this.UnregisterEnabledEvents();
			CurrentLineHighlighterWpfHexViewCreationListener.RemoveFromProperties(this.wpfHexView);
		}

		// Token: 0x04000D8B RID: 3467
		[Export(typeof(HexAdornmentLayerDefinition))]
		[Name("hex-CurrentLineHighlighter")]
		[Order(After = "hex-BottomLayer", Before = "hex-TopLayer")]
		[Order(Before = "hex-Caret")]
		[Order(Before = "hex-Selection")]
		[Order(Before = "hex-Text")]
		[Order(Before = "hex-TextMarker")]
		[Order(Before = "hex-GlyphTextMarker")]
		[Order(After = "hex-Outlining")]
		private static HexAdornmentLayerDefinition theAdornmentLayerDefinition;

		// Token: 0x04000D8C RID: 3468
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000D8D RID: 3469
		private readonly IEditorFormatMap editorFormatMap;

		// Token: 0x04000D8E RID: 3470
		private readonly CurrentLineHighlighterElement currentLineHighlighterElement;

		// Token: 0x04000D8F RID: 3471
		private HexAdornmentLayer adornmentLayer;

		// Token: 0x04000D90 RID: 3472
		private bool isActive;

		// Token: 0x04000D91 RID: 3473
		private bool selectionIsEmpty;

		// Token: 0x04000D92 RID: 3474
		private bool enabled;

		// Token: 0x04000D93 RID: 3475
		private bool hasHookedEvents;
	}
}
