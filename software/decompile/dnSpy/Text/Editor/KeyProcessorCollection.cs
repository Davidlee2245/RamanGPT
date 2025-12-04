using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200011D RID: 285
	internal sealed class KeyProcessorCollection
	{
		// Token: 0x06000930 RID: 2352 RVA: 0x00029A1C File Offset: 0x00027C1C
		public KeyProcessorCollection(IWpfTextView wpfTextView, Lazy<IKeyProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>[] keyProcessorProviders)
		{
			this.wpfTextView = wpfTextView;
			this.keyProcessorProviders = keyProcessorProviders;
			this.keyProcessors = Array.Empty<KeyProcessor>();
			wpfTextView.Closed += this.WpfTextView_Closed;
			wpfTextView.TextDataModel.ContentTypeChanged += this.TextDataModel_ContentTypeChanged;
			wpfTextView.VisualElement.AddHandler(UIElement.KeyDownEvent, new KeyEventHandler(this.VisualElement_KeyDown), true);
			wpfTextView.VisualElement.AddHandler(UIElement.KeyUpEvent, new KeyEventHandler(this.VisualElement_KeyUp), true);
			wpfTextView.VisualElement.AddHandler(UIElement.PreviewKeyDownEvent, new KeyEventHandler(this.VisualElement_PreviewKeyDown), true);
			wpfTextView.VisualElement.AddHandler(UIElement.PreviewKeyUpEvent, new KeyEventHandler(this.VisualElement_PreviewKeyUp), true);
			wpfTextView.VisualElement.AddHandler(UIElement.TextInputEvent, new TextCompositionEventHandler(this.VisualElement_TextInput), true);
			wpfTextView.VisualElement.AddHandler(UIElement.PreviewTextInputEvent, new TextCompositionEventHandler(this.VisualElement_PreviewTextInput), true);
			wpfTextView.VisualElement.AddHandler(TextCompositionManager.TextInputStartEvent, new TextCompositionEventHandler(this.VisualElement_TextInputStart), true);
			wpfTextView.VisualElement.AddHandler(TextCompositionManager.PreviewTextInputStartEvent, new TextCompositionEventHandler(this.VisualElement_PreviewTextInputStart), true);
			wpfTextView.VisualElement.AddHandler(TextCompositionManager.TextInputUpdateEvent, new TextCompositionEventHandler(this.VisualElement_TextInputUpdate), true);
			wpfTextView.VisualElement.AddHandler(TextCompositionManager.PreviewTextInputUpdateEvent, new TextCompositionEventHandler(this.VisualElement_PreviewTextInputUpdate), true);
			this.Reinitialize();
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x00029B9C File Offset: 0x00027D9C
		private void VisualElement_KeyDown(object sender, KeyEventArgs e)
		{
			foreach (KeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.KeyDown(e);
				}
			}
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x00029BDC File Offset: 0x00027DDC
		private void VisualElement_KeyUp(object sender, KeyEventArgs e)
		{
			foreach (KeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.KeyUp(e);
				}
			}
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x00029C1C File Offset: 0x00027E1C
		private void VisualElement_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			foreach (KeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.PreviewKeyDown(e);
				}
			}
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00029C5C File Offset: 0x00027E5C
		private void VisualElement_PreviewKeyUp(object sender, KeyEventArgs e)
		{
			foreach (KeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.PreviewKeyUp(e);
				}
			}
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x00029C9C File Offset: 0x00027E9C
		private void VisualElement_TextInput(object sender, TextCompositionEventArgs e)
		{
			foreach (KeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.TextInput(e);
				}
			}
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x00029CDC File Offset: 0x00027EDC
		private void VisualElement_PreviewTextInput(object sender, TextCompositionEventArgs e)
		{
			foreach (KeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.PreviewTextInput(e);
				}
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00029D1C File Offset: 0x00027F1C
		private void VisualElement_TextInputStart(object sender, TextCompositionEventArgs e)
		{
			foreach (KeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.TextInputStart(e);
				}
			}
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x00029D5C File Offset: 0x00027F5C
		private void VisualElement_PreviewTextInputStart(object sender, TextCompositionEventArgs e)
		{
			foreach (KeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.PreviewTextInputStart(e);
				}
			}
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00029D9C File Offset: 0x00027F9C
		private void VisualElement_TextInputUpdate(object sender, TextCompositionEventArgs e)
		{
			foreach (KeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.TextInputUpdate(e);
				}
			}
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00029DDC File Offset: 0x00027FDC
		private void VisualElement_PreviewTextInputUpdate(object sender, TextCompositionEventArgs e)
		{
			foreach (KeyProcessor keyProcessor in this.keyProcessors)
			{
				if (keyProcessor.IsInterestedInHandledEvents || !e.Handled)
				{
					keyProcessor.PreviewTextInputUpdate(e);
				}
			}
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00029E1C File Offset: 0x0002801C
		private void CleanUp()
		{
			KeyProcessor[] array = this.keyProcessors;
			this.keyProcessors = Array.Empty<KeyProcessor>();
			KeyProcessor[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				IDisposable disposable = array2[i] as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
			}
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00029E5C File Offset: 0x0002805C
		private void Reinitialize()
		{
			this.CleanUp();
			List<KeyProcessor> list = new List<KeyProcessor>();
			foreach (Lazy<IKeyProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata> provider in this.keyProcessorProviders)
			{
				if (this.wpfTextView.Roles.ContainsAny(provider.Metadata.TextViewRoles) && this.wpfTextView.TextDataModel.ContentType.IsOfAnyType(provider.Metadata.ContentTypes))
				{
					KeyProcessor keyProcessor = provider.Value.GetAssociatedProcessor(this.wpfTextView);
					if (keyProcessor != null)
					{
						list.Add(keyProcessor);
					}
				}
			}
			this.keyProcessors = list.ToArray();
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00029EF8 File Offset: 0x000280F8
		private void TextDataModel_ContentTypeChanged(object sender, TextDataModelContentTypeChangedEventArgs e)
		{
			this.Reinitialize();
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x00029F00 File Offset: 0x00028100
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.CleanUp();
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.TextDataModel.ContentTypeChanged -= this.TextDataModel_ContentTypeChanged;
			this.wpfTextView.VisualElement.RemoveHandler(UIElement.KeyDownEvent, new KeyEventHandler(this.VisualElement_KeyDown));
			this.wpfTextView.VisualElement.RemoveHandler(UIElement.KeyUpEvent, new KeyEventHandler(this.VisualElement_KeyUp));
			this.wpfTextView.VisualElement.RemoveHandler(UIElement.PreviewKeyDownEvent, new KeyEventHandler(this.VisualElement_PreviewKeyDown));
			this.wpfTextView.VisualElement.RemoveHandler(UIElement.PreviewKeyUpEvent, new KeyEventHandler(this.VisualElement_PreviewKeyUp));
			this.wpfTextView.VisualElement.RemoveHandler(UIElement.TextInputEvent, new TextCompositionEventHandler(this.VisualElement_TextInput));
			this.wpfTextView.VisualElement.RemoveHandler(UIElement.PreviewTextInputEvent, new TextCompositionEventHandler(this.VisualElement_PreviewTextInput));
			this.wpfTextView.VisualElement.RemoveHandler(TextCompositionManager.TextInputStartEvent, new TextCompositionEventHandler(this.VisualElement_TextInputStart));
			this.wpfTextView.VisualElement.RemoveHandler(TextCompositionManager.PreviewTextInputStartEvent, new TextCompositionEventHandler(this.VisualElement_PreviewTextInputStart));
			this.wpfTextView.VisualElement.RemoveHandler(TextCompositionManager.TextInputUpdateEvent, new TextCompositionEventHandler(this.VisualElement_TextInputUpdate));
			this.wpfTextView.VisualElement.RemoveHandler(TextCompositionManager.PreviewTextInputUpdateEvent, new TextCompositionEventHandler(this.VisualElement_PreviewTextInputUpdate));
		}

		// Token: 0x04000305 RID: 773
		private readonly IWpfTextView wpfTextView;

		// Token: 0x04000306 RID: 774
		private readonly Lazy<IKeyProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>[] keyProcessorProviders;

		// Token: 0x04000307 RID: 775
		private KeyProcessor[] keyProcessors;
	}
}
