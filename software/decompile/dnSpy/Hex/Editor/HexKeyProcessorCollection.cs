using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Hex.MEF;

namespace dnSpy.Hex.Editor
{
	// Token: 0x0200043B RID: 1083
	internal sealed class HexKeyProcessorCollection
	{
		// Token: 0x06002446 RID: 9286 RVA: 0x000976E4 File Offset: 0x000958E4
		public HexKeyProcessorCollection(WpfHexView wpfHexView, Lazy<HexKeyProcessorProvider, IOrderableTextViewRoleMetadata>[] keyProcessorProviders)
		{
			this.wpfHexView = wpfHexView;
			this.keyProcessorProviders = keyProcessorProviders;
			this.keyProcessors = Array.Empty<HexKeyProcessor>();
			wpfHexView.Closed += this.WpfHexView_Closed;
			wpfHexView.VisualElement.AddHandler(UIElement.KeyDownEvent, new KeyEventHandler(this.VisualElement_KeyDown), true);
			wpfHexView.VisualElement.AddHandler(UIElement.KeyUpEvent, new KeyEventHandler(this.VisualElement_KeyUp), true);
			wpfHexView.VisualElement.AddHandler(UIElement.PreviewKeyDownEvent, new KeyEventHandler(this.VisualElement_PreviewKeyDown), true);
			wpfHexView.VisualElement.AddHandler(UIElement.PreviewKeyUpEvent, new KeyEventHandler(this.VisualElement_PreviewKeyUp), true);
			wpfHexView.VisualElement.AddHandler(UIElement.TextInputEvent, new TextCompositionEventHandler(this.VisualElement_TextInput), true);
			wpfHexView.VisualElement.AddHandler(UIElement.PreviewTextInputEvent, new TextCompositionEventHandler(this.VisualElement_PreviewTextInput), true);
			wpfHexView.VisualElement.AddHandler(TextCompositionManager.TextInputStartEvent, new TextCompositionEventHandler(this.VisualElement_TextInputStart), true);
			wpfHexView.VisualElement.AddHandler(TextCompositionManager.PreviewTextInputStartEvent, new TextCompositionEventHandler(this.VisualElement_PreviewTextInputStart), true);
			wpfHexView.VisualElement.AddHandler(TextCompositionManager.TextInputUpdateEvent, new TextCompositionEventHandler(this.VisualElement_TextInputUpdate), true);
			wpfHexView.VisualElement.AddHandler(TextCompositionManager.PreviewTextInputUpdateEvent, new TextCompositionEventHandler(this.VisualElement_PreviewTextInputUpdate), true);
			this.Reinitialize();
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x0009784C File Offset: 0x00095A4C
		private void VisualElement_KeyDown(object sender, KeyEventArgs e)
		{
			foreach (HexKeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.KeyDown(e);
				}
			}
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x0009788C File Offset: 0x00095A8C
		private void VisualElement_KeyUp(object sender, KeyEventArgs e)
		{
			foreach (HexKeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.KeyUp(e);
				}
			}
		}

		// Token: 0x06002449 RID: 9289 RVA: 0x000978CC File Offset: 0x00095ACC
		private void VisualElement_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			foreach (HexKeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.PreviewKeyDown(e);
				}
			}
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x0009790C File Offset: 0x00095B0C
		private void VisualElement_PreviewKeyUp(object sender, KeyEventArgs e)
		{
			foreach (HexKeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.PreviewKeyUp(e);
				}
			}
		}

		// Token: 0x0600244B RID: 9291 RVA: 0x0009794C File Offset: 0x00095B4C
		private void VisualElement_TextInput(object sender, TextCompositionEventArgs e)
		{
			foreach (HexKeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.TextInput(e);
				}
			}
		}

		// Token: 0x0600244C RID: 9292 RVA: 0x0009798C File Offset: 0x00095B8C
		private void VisualElement_PreviewTextInput(object sender, TextCompositionEventArgs e)
		{
			foreach (HexKeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.PreviewTextInput(e);
				}
			}
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x000979CC File Offset: 0x00095BCC
		private void VisualElement_TextInputStart(object sender, TextCompositionEventArgs e)
		{
			foreach (HexKeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.TextInputStart(e);
				}
			}
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x00097A0C File Offset: 0x00095C0C
		private void VisualElement_PreviewTextInputStart(object sender, TextCompositionEventArgs e)
		{
			foreach (HexKeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.PreviewTextInputStart(e);
				}
			}
		}

		// Token: 0x0600244F RID: 9295 RVA: 0x00097A4C File Offset: 0x00095C4C
		private void VisualElement_TextInputUpdate(object sender, TextCompositionEventArgs e)
		{
			foreach (HexKeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.TextInputUpdate(e);
				}
			}
		}

		// Token: 0x06002450 RID: 9296 RVA: 0x00097A8C File Offset: 0x00095C8C
		private void VisualElement_PreviewTextInputUpdate(object sender, TextCompositionEventArgs e)
		{
			foreach (HexKeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.PreviewTextInputUpdate(e);
				}
			}
		}

		// Token: 0x06002451 RID: 9297 RVA: 0x00097ACC File Offset: 0x00095CCC
		private void CleanUp()
		{
			HexKeyProcessor[] array = this.keyProcessors;
			this.keyProcessors = Array.Empty<HexKeyProcessor>();
			HexKeyProcessor[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				IDisposable disposable = array2[i] as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x06002452 RID: 9298 RVA: 0x00097B0C File Offset: 0x00095D0C
		private void Reinitialize()
		{
			this.CleanUp();
			List<HexKeyProcessor> list = new List<HexKeyProcessor>();
			foreach (Lazy<HexKeyProcessorProvider, IOrderableTextViewRoleMetadata> provider in this.keyProcessorProviders)
			{
				if (this.wpfHexView.Roles.ContainsAny(provider.Metadata.TextViewRoles))
				{
					HexKeyProcessor keyProcessor = provider.Value.GetAssociatedProcessor(this.wpfHexView);
					if (keyProcessor != null)
					{
						list.Add(keyProcessor);
					}
				}
			}
			this.keyProcessors = list.ToArray();
		}

		// Token: 0x06002453 RID: 9299 RVA: 0x00097B88 File Offset: 0x00095D88
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			this.CleanUp();
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			this.wpfHexView.VisualElement.RemoveHandler(UIElement.KeyDownEvent, new KeyEventHandler(this.VisualElement_KeyDown));
			this.wpfHexView.VisualElement.RemoveHandler(UIElement.KeyUpEvent, new KeyEventHandler(this.VisualElement_KeyUp));
			this.wpfHexView.VisualElement.RemoveHandler(UIElement.PreviewKeyDownEvent, new KeyEventHandler(this.VisualElement_PreviewKeyDown));
			this.wpfHexView.VisualElement.RemoveHandler(UIElement.PreviewKeyUpEvent, new KeyEventHandler(this.VisualElement_PreviewKeyUp));
			this.wpfHexView.VisualElement.RemoveHandler(UIElement.TextInputEvent, new TextCompositionEventHandler(this.VisualElement_TextInput));
			this.wpfHexView.VisualElement.RemoveHandler(UIElement.PreviewTextInputEvent, new TextCompositionEventHandler(this.VisualElement_PreviewTextInput));
			this.wpfHexView.VisualElement.RemoveHandler(TextCompositionManager.TextInputStartEvent, new TextCompositionEventHandler(this.VisualElement_TextInputStart));
			this.wpfHexView.VisualElement.RemoveHandler(TextCompositionManager.PreviewTextInputStartEvent, new TextCompositionEventHandler(this.VisualElement_PreviewTextInputStart));
			this.wpfHexView.VisualElement.RemoveHandler(TextCompositionManager.TextInputUpdateEvent, new TextCompositionEventHandler(this.VisualElement_TextInputUpdate));
			this.wpfHexView.VisualElement.RemoveHandler(TextCompositionManager.PreviewTextInputUpdateEvent, new TextCompositionEventHandler(this.VisualElement_PreviewTextInputUpdate));
		}

		// Token: 0x04000E1D RID: 3613
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000E1E RID: 3614
		private readonly Lazy<HexKeyProcessorProvider, IOrderableTextViewRoleMetadata>[] keyProcessorProviders;

		// Token: 0x04000E1F RID: 3615
		private HexKeyProcessor[] keyProcessors;
	}
}
