using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using dnSpy.Contracts.Language.Intellisense;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Properties;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002FB RID: 763
	internal sealed class SignatureHelpPresenter : IPopupIntellisensePresenter, IIntellisensePresenter, IIntellisenseCommandTarget, INotifyPropertyChanged
	{
		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06001A36 RID: 6710 RVA: 0x00066D14 File Offset: 0x00064F14
		UIElement IPopupIntellisensePresenter.SurfaceElement
		{
			get
			{
				return this.control;
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001A37 RID: 6711 RVA: 0x00066D1C File Offset: 0x00064F1C
		PopupStyles IPopupIntellisensePresenter.PopupStyles
		{
			get
			{
				return PopupStyles.None;
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06001A38 RID: 6712 RVA: 0x00066D1F File Offset: 0x00064F1F
		string IPopupIntellisensePresenter.SpaceReservationManagerName
		{
			get
			{
				return "signaturehelp";
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06001A39 RID: 6713 RVA: 0x00066D26 File Offset: 0x00064F26
		IIntellisenseSession IIntellisensePresenter.Session
		{
			get
			{
				return this.session;
			}
		}

		// Token: 0x14000078 RID: 120
		// (add) Token: 0x06001A3A RID: 6714 RVA: 0x00066D2E File Offset: 0x00064F2E
		// (remove) Token: 0x06001A3B RID: 6715 RVA: 0x00066D30 File Offset: 0x00064F30
		event EventHandler IPopupIntellisensePresenter.SurfaceElementChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x14000079 RID: 121
		// (add) Token: 0x06001A3C RID: 6716 RVA: 0x00066D32 File Offset: 0x00064F32
		// (remove) Token: 0x06001A3D RID: 6717 RVA: 0x00066D34 File Offset: 0x00064F34
		event EventHandler<ValueChangedEventArgs<PopupStyles>> IPopupIntellisensePresenter.PopupStylesChanged
		{
			add
			{
			}
			remove
			{
			}
		}

		// Token: 0x1400007A RID: 122
		// (add) Token: 0x06001A3E RID: 6718 RVA: 0x00066D38 File Offset: 0x00064F38
		// (remove) Token: 0x06001A3F RID: 6719 RVA: 0x00066D70 File Offset: 0x00064F70
		public event EventHandler PresentationSpanChanged;

		// Token: 0x1400007B RID: 123
		// (add) Token: 0x06001A40 RID: 6720 RVA: 0x00066DA8 File Offset: 0x00064FA8
		// (remove) Token: 0x06001A41 RID: 6721 RVA: 0x00066DE0 File Offset: 0x00064FE0
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06001A42 RID: 6722 RVA: 0x00066E15 File Offset: 0x00065015
		public ICommand SelectPreviousSignatureCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.IncrementSelectedSignature(-1);
				}, null);
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06001A43 RID: 6723 RVA: 0x00066E29 File Offset: 0x00065029
		public ICommand SelectNextSignatureCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.IncrementSelectedSignature(1);
				}, null);
			}
		}

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06001A44 RID: 6724 RVA: 0x00066E3D File Offset: 0x0006503D
		public bool HasMoreThanOneSignature
		{
			get
			{
				return this.session.Signatures.Count > 1;
			}
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06001A45 RID: 6725 RVA: 0x00066E52 File Offset: 0x00065052
		public object SignatureCountObject
		{
			get
			{
				return this.CreateSignatureCountObject();
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x06001A46 RID: 6726 RVA: 0x00066E5A File Offset: 0x0006505A
		public bool HasSignatureDocumentationObject
		{
			get
			{
				ISignature signature = this.currentSignature;
				return !string.IsNullOrEmpty((signature != null) ? signature.Documentation : null);
			}
		}

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06001A47 RID: 6727 RVA: 0x00066E76 File Offset: 0x00065076
		public object SignatureDocumentationObject
		{
			get
			{
				return this.CreateSignatureDocumentationObject();
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06001A48 RID: 6728 RVA: 0x00066E7E File Offset: 0x0006507E
		public object SignatureObject
		{
			get
			{
				return this.CreateSignatureObject();
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06001A49 RID: 6729 RVA: 0x00066E86 File Offset: 0x00065086
		public object ParameterNameObject
		{
			get
			{
				return this.CreateParameterNameObject();
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06001A4A RID: 6730 RVA: 0x00066E8E File Offset: 0x0006508E
		public object ParameterDocumentationObject
		{
			get
			{
				return this.CreateParameterDocumentationObject();
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06001A4B RID: 6731 RVA: 0x00066E98 File Offset: 0x00065098
		public bool HasParameter
		{
			get
			{
				ISignature selectedSignature = this.session.SelectedSignature;
				IParameter parameter = (selectedSignature != null) ? selectedSignature.CurrentParameter : null;
				return parameter != null && !string.IsNullOrEmpty(parameter.Documentation) && !string.IsNullOrEmpty(parameter.Name);
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x00066EDD File Offset: 0x000650DD
		// (set) Token: 0x06001A4D RID: 6733 RVA: 0x00066EE5 File Offset: 0x000650E5
		public ITrackingSpan PresentationSpan
		{
			get
			{
				return this.presentationSpan;
			}
			private set
			{
				if (!TrackingSpanHelpers.IsSameTrackingSpan(this.presentationSpan, value))
				{
					this.presentationSpan = value;
					EventHandler presentationSpanChanged = this.PresentationSpanChanged;
					if (presentationSpanChanged == null)
					{
						return;
					}
					presentationSpanChanged(this, EventArgs.Empty);
				}
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06001A4E RID: 6734 RVA: 0x00066F12 File Offset: 0x00065112
		// (set) Token: 0x06001A4F RID: 6735 RVA: 0x00066F1F File Offset: 0x0006511F
		public double Opacity
		{
			get
			{
				return this.control.Opacity;
			}
			set
			{
				this.control.Opacity = value;
			}
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x00066F30 File Offset: 0x00065130
		public SignatureHelpPresenter(ISignatureHelpSession session, ITextBufferFactoryService textBufferFactoryService, IContentTypeRegistryService contentTypeRegistryService, IClassifierAggregatorService classifierAggregatorService, IClassificationFormatMap classificationFormatMap)
		{
			if (textBufferFactoryService == null)
			{
				throw new ArgumentNullException("textBufferFactoryService");
			}
			if (session == null)
			{
				throw new ArgumentNullException("session");
			}
			this.session = session;
			this.control = new SignatureHelpPresenterControl
			{
				DataContext = this
			};
			this.signatureTextBuffer = textBufferFactoryService.CreateTextBuffer();
			this.otherTextBuffer = textBufferFactoryService.CreateTextBuffer();
			this.signatureTextBuffer.Properties[SignatureHelpConstants.SessionBufferKey] = session;
			this.otherTextBuffer.Properties[SignatureHelpConstants.SessionBufferKey] = session;
			if (contentTypeRegistryService == null)
			{
				throw new ArgumentNullException("contentTypeRegistryService");
			}
			this.contentTypeRegistryService = contentTypeRegistryService;
			if (classifierAggregatorService == null)
			{
				throw new ArgumentNullException("classifierAggregatorService");
			}
			this.classifierAggregatorService = classifierAggregatorService;
			if (classificationFormatMap == null)
			{
				throw new ArgumentNullException("classificationFormatMap");
			}
			this.classificationFormatMap = classificationFormatMap;
			this.defaultExtendedContentType = contentTypeRegistryService.GetContentType(" default  Signature Help Ex");
			classificationFormatMap.ClassificationFormatMappingChanged += this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			session.Dismissed += this.Session_Dismissed;
			session.SelectedSignatureChanged += this.Session_SelectedSignatureChanged;
			this.control.MouseDown += this.Control_MouseDown;
			((INotifyCollectionChanged)session.Signatures).CollectionChanged += this.Signatures_CollectionChanged;
			this.UpdateSelectedSignature();
			this.UpdatePresentationSpan();
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x00067084 File Offset: 0x00065284
		private void ClassificationFormatMap_ClassificationFormatMappingChanged(object sender, EventArgs e)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs("SignatureDocumentationObject"));
			}
			PropertyChangedEventHandler propertyChanged2 = this.PropertyChanged;
			if (propertyChanged2 != null)
			{
				propertyChanged2(this, new PropertyChangedEventArgs("SignatureObject"));
			}
			PropertyChangedEventHandler propertyChanged3 = this.PropertyChanged;
			if (propertyChanged3 != null)
			{
				propertyChanged3(this, new PropertyChangedEventArgs("ParameterNameObject"));
			}
			PropertyChangedEventHandler propertyChanged4 = this.PropertyChanged;
			if (propertyChanged4 == null)
			{
				return;
			}
			propertyChanged4(this, new PropertyChangedEventArgs("ParameterDocumentationObject"));
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x00067100 File Offset: 0x00065300
		private void UnregisterCurrentSignature()
		{
			if (this.currentSignature == null)
			{
				return;
			}
			this.currentSignature.CurrentParameterChanged -= this.Signature_CurrentParameterChanged;
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x00067124 File Offset: 0x00065324
		private void UpdateSelectedSignature()
		{
			if (this.session.IsDismissed)
			{
				return;
			}
			this.UnregisterCurrentSignature();
			ISignature signature = this.session.SelectedSignature;
			if (signature == null)
			{
				return;
			}
			if (!this.session.Signatures.Contains(signature))
			{
				return;
			}
			this.currentSignature = signature;
			signature.CurrentParameterChanged += this.Signature_CurrentParameterChanged;
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs("SignatureCountObject"));
			}
			PropertyChangedEventHandler propertyChanged2 = this.PropertyChanged;
			if (propertyChanged2 != null)
			{
				propertyChanged2(this, new PropertyChangedEventArgs("HasSignatureDocumentationObject"));
			}
			PropertyChangedEventHandler propertyChanged3 = this.PropertyChanged;
			if (propertyChanged3 != null)
			{
				propertyChanged3(this, new PropertyChangedEventArgs("SignatureDocumentationObject"));
			}
			this.UpdateCurrentParameter();
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x000671DC File Offset: 0x000653DC
		private void UpdateCurrentParameter()
		{
			if (this.session.IsDismissed)
			{
				return;
			}
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs("SignatureObject"));
			}
			PropertyChangedEventHandler propertyChanged2 = this.PropertyChanged;
			if (propertyChanged2 != null)
			{
				propertyChanged2(this, new PropertyChangedEventArgs("ParameterNameObject"));
			}
			PropertyChangedEventHandler propertyChanged3 = this.PropertyChanged;
			if (propertyChanged3 != null)
			{
				propertyChanged3(this, new PropertyChangedEventArgs("ParameterDocumentationObject"));
			}
			PropertyChangedEventHandler propertyChanged4 = this.PropertyChanged;
			if (propertyChanged4 == null)
			{
				return;
			}
			propertyChanged4(this, new PropertyChangedEventArgs("HasParameter"));
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x00067266 File Offset: 0x00065466
		private void Signature_CurrentParameterChanged(object sender, CurrentParameterChangedEventArgs e)
		{
			this.UpdateCurrentParameter();
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x0006726E File Offset: 0x0006546E
		private void Session_SelectedSignatureChanged(object sender, SelectedSignatureChangedEventArgs e)
		{
			this.UpdateSelectedSignature();
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x00067276 File Offset: 0x00065476
		private void Signatures_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
		{
			if (this.session.IsDismissed)
			{
				return;
			}
			if (this.inCollectionChangedUpdate)
			{
				return;
			}
			this.inCollectionChangedUpdate = true;
			this.control.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				if (this.session.IsDismissed)
				{
					return;
				}
				this.inCollectionChangedUpdate = false;
				PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
				if (propertyChanged != null)
				{
					propertyChanged(this, new PropertyChangedEventArgs("HasMoreThanOneSignature"));
				}
				this.UpdateSelectedSignature();
				this.UpdatePresentationSpan();
			}));
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x000672B4 File Offset: 0x000654B4
		private void UpdatePresentationSpan()
		{
			this.PresentationSpan = this.CalculatePresentationSpan();
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x000672C4 File Offset: 0x000654C4
		private ITrackingSpan CalculatePresentationSpan()
		{
			SnapshotSpan? currSpan = null;
			SpanTrackingMode? spanTrackingMode = null;
			ITextSnapshot snapshot = this.session.TextView.TextSnapshot;
			foreach (ISignature signature in this.session.Signatures)
			{
				ITrackingSpan atSpan = signature.ApplicableToSpan;
				if (atSpan != null)
				{
					if (spanTrackingMode == null)
					{
						spanTrackingMode = new SpanTrackingMode?(atSpan.TrackingMode);
					}
					SnapshotSpan span = atSpan.GetSpan(snapshot);
					if (currSpan == null)
					{
						currSpan = new SnapshotSpan?(span);
					}
					else
					{
						currSpan = new SnapshotSpan?(new SnapshotSpan(snapshot, Span.FromBounds(Math.Min(currSpan.Value.Start.Position, span.Start.Position), Math.Max(currSpan.Value.End.Position, span.End.Position))));
					}
				}
			}
			if (currSpan == null)
			{
				return null;
			}
			return currSpan.GetValueOrDefault().Snapshot.CreateTrackingSpan(currSpan.Value.Span, spanTrackingMode ?? SpanTrackingMode.EdgeInclusive);
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x0006742C File Offset: 0x0006562C
		private void Control_MouseDown(object sender, MouseButtonEventArgs e)
		{
			this.IncrementSelectedSignature(1);
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x00067438 File Offset: 0x00065638
		private object CreateSignatureCountObject()
		{
			if (this.session.IsDismissed)
			{
				return null;
			}
			int sigIndex = this.session.Signatures.IndexOf(this.currentSignature);
			if (sigIndex < 0)
			{
				return null;
			}
			string text = string.Format(dnSpy_Resources.SignatureHelp_Signature_N_of_TotalCount, sigIndex + 1, this.session.Signatures.Count);
			TextRunPropertiesAndSpan[] propsSpans = Array.Empty<TextRunPropertiesAndSpan>();
			return TextBlockFactory.Create(text, this.classificationFormatMap.DefaultTextProperties, propsSpans, TextBlockFactory.Flags.DisableSetTextBlockFontFamily | TextBlockFactory.Flags.DisableFontSize);
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x000674B0 File Offset: 0x000656B0
		private object CreateSignatureDocumentationObject()
		{
			if (this.session.IsDismissed)
			{
				return null;
			}
			ISignature signature = this.currentSignature;
			string doc = (signature != null) ? signature.Documentation : null;
			if (string2.IsNullOrEmpty(doc))
			{
				return null;
			}
			return this.CreateUIObject(doc, this.GetExtendedClassifierContentType(), new SignatureDocumentationSignatureHelpClassifierContext(this.session, signature));
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x00067504 File Offset: 0x00065704
		private object CreateSignatureObject()
		{
			if (this.session.IsDismissed)
			{
				return null;
			}
			ISignature signature = this.session.SelectedSignature;
			if (signature == null)
			{
				return null;
			}
			bool prettyPrintedContent = false;
			string text = signature.Content;
			if (text == null)
			{
				prettyPrintedContent = true;
				text = signature.PrettyPrintedContent;
			}
			if (text == null)
			{
				return null;
			}
			this.signatureTextBuffer.Properties["UsePrettyPrintedContent"] = prettyPrintedContent;
			this.signatureTextBuffer.Replace(new Span(0, this.signatureTextBuffer.CurrentSnapshot.Length), text);
			IContentType oldContentType = this.signatureTextBuffer.ContentType;
			ITrackingSpan atSpan = signature.ApplicableToSpan;
			if (atSpan != null)
			{
				SnapshotPoint span = atSpan.GetStartPoint(atSpan.TextBuffer.CurrentSnapshot);
				this.signatureTextBuffer.ChangeContentType(this.GetSigHelpContentType(span.Snapshot.ContentType), null);
			}
			if (this.signatureClassifier == null || oldContentType != this.signatureTextBuffer.ContentType)
			{
				this.UnregisterSignatureClassifierEvents();
				this.signatureClassifier = this.classifierAggregatorService.GetClassifier(this.signatureTextBuffer);
				this.RegisterSignatureClassifierEvents();
			}
			IEnumerable<TextRunPropertiesAndSpan> propsSpans = from a in this.signatureClassifier.GetClassificationSpans(new SnapshotSpan(this.signatureTextBuffer.CurrentSnapshot, 0, this.signatureTextBuffer.CurrentSnapshot.Length))
			select new TextRunPropertiesAndSpan(a.Span.Span, this.classificationFormatMap.GetTextProperties(a.ClassificationType));
			return TextBlockFactory.Create(text, this.classificationFormatMap.DefaultTextProperties, propsSpans, TextBlockFactory.Flags.DisableSetTextBlockFontFamily | TextBlockFactory.Flags.DisableFontSize);
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x00067660 File Offset: 0x00065860
		private void RegisterSignatureClassifierEvents()
		{
			if (this.signatureClassifier == null)
			{
				return;
			}
			this.signatureClassifier.ClassificationChanged += this.SignatureClassifier_ClassificationChanged;
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x00067682 File Offset: 0x00065882
		private void UnregisterSignatureClassifierEvents()
		{
			if (this.signatureClassifier == null)
			{
				return;
			}
			this.signatureClassifier.ClassificationChanged -= this.SignatureClassifier_ClassificationChanged;
			IDisposable disposable = this.signatureClassifier as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
			this.signatureClassifier = null;
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x000676C1 File Offset: 0x000658C1
		private void SignatureClassifier_ClassificationChanged(object sender, ClassificationChangedEventArgs e)
		{
			this.DelayReclassifySignature();
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x000676C9 File Offset: 0x000658C9
		private void DelayReclassifySignature()
		{
			if (this.session.IsDismissed)
			{
				return;
			}
			if (this.delayReclassifySignatureActive)
			{
				return;
			}
			this.delayReclassifySignatureActive = true;
			this.control.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(delegate()
			{
				if (this.session.IsDismissed)
				{
					return;
				}
				this.delayReclassifySignatureActive = false;
				PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
				if (propertyChanged == null)
				{
					return;
				}
				propertyChanged(this, new PropertyChangedEventArgs("SignatureObject"));
			}));
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x00067708 File Offset: 0x00065908
		private IContentType GetSigHelpContentType(IContentType contentType)
		{
			string sigHelpContentTypeString = contentType.TypeName + " Signature Help";
			IContentType sigHelpContentType = this.contentTypeRegistryService.GetContentType(sigHelpContentTypeString);
			if (sigHelpContentType == null)
			{
				sigHelpContentType = this.contentTypeRegistryService.AddContentType(sigHelpContentTypeString, new string[]
				{
					"sighelp"
				});
			}
			return sigHelpContentType;
		}

		// Token: 0x06001A63 RID: 6755 RVA: 0x00067754 File Offset: 0x00065954
		private object CreateUIObject(string text, IContentType contentType, SignatureHelpClassifierContext context)
		{
			this.otherTextBuffer.Properties[SignatureHelpConstants.SignatureHelpClassifierContextBufferKey] = context;
			this.otherTextBuffer.Replace(new Span(0, this.otherTextBuffer.CurrentSnapshot.Length), text);
			IContentType oldContentType = this.otherTextBuffer.ContentType;
			this.otherTextBuffer.ChangeContentType(contentType, null);
			if (this.otherClassifier == null || oldContentType != contentType)
			{
				IDisposable disposable = this.otherClassifier as IDisposable;
				if (disposable != null)
				{
					disposable.Dispose();
				}
				this.otherClassifier = this.classifierAggregatorService.GetClassifier(this.otherTextBuffer);
			}
			IEnumerable<TextRunPropertiesAndSpan> propsSpans = from a in this.otherClassifier.GetClassificationSpans(new SnapshotSpan(this.otherTextBuffer.CurrentSnapshot, 0, this.otherTextBuffer.CurrentSnapshot.Length))
			select new TextRunPropertiesAndSpan(a.Span.Span, this.classificationFormatMap.GetTextProperties(a.ClassificationType));
			object result = TextBlockFactory.Create(text, this.classificationFormatMap.DefaultTextProperties, propsSpans, TextBlockFactory.Flags.DisableSetTextBlockFontFamily | TextBlockFactory.Flags.DisableFontSize);
			this.otherTextBuffer.Properties.RemoveProperty(SignatureHelpConstants.SignatureHelpClassifierContextBufferKey);
			return result;
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x00067853 File Offset: 0x00065A53
		private IContentType GetExtendedClassifierContentType()
		{
			return this.TryGetExtendedClassifierContentTypeCore() ?? this.defaultExtendedContentType;
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x00067868 File Offset: 0x00065A68
		private IContentType TryGetExtendedClassifierContentTypeCore()
		{
			ISignature signature = this.session.SelectedSignature;
			if (signature == null)
			{
				return null;
			}
			ITrackingSpan atSpan = signature.ApplicableToSpan;
			if (atSpan == null)
			{
				return null;
			}
			IContentType bufferContentType = atSpan.TextBuffer.CurrentSnapshot.ContentType;
			return this.contentTypeRegistryService.GetContentType(bufferContentType.TypeName + " Signature Help Ex");
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x000678C0 File Offset: 0x00065AC0
		private object CreateParameterNameObject()
		{
			if (this.session.IsDismissed)
			{
				return null;
			}
			ISignature selectedSignature = this.session.SelectedSignature;
			IParameter parameter = (selectedSignature != null) ? selectedSignature.CurrentParameter : null;
			if (parameter == null)
			{
				return null;
			}
			string name = parameter.Name;
			if (string2.IsNullOrEmpty(name))
			{
				return null;
			}
			int nameOffset = 0;
			name += ":";
			return this.CreateUIObject(name, this.GetExtendedClassifierContentType(), new ParameterNameSignatureHelpClassifierContext(this.session, parameter, nameOffset));
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x00067934 File Offset: 0x00065B34
		private object CreateParameterDocumentationObject()
		{
			if (this.session.IsDismissed)
			{
				return null;
			}
			ISignature selectedSignature = this.session.SelectedSignature;
			IParameter parameter = (selectedSignature != null) ? selectedSignature.CurrentParameter : null;
			if (parameter == null)
			{
				return null;
			}
			string text = parameter.Documentation;
			if (string2.IsNullOrEmpty(text))
			{
				return null;
			}
			return this.CreateUIObject(text, this.GetExtendedClassifierContentType(), new ParameterDocumentationSignatureHelpClassifierContext(this.session, parameter));
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x00067998 File Offset: 0x00065B98
		bool IIntellisenseCommandTarget.ExecuteKeyboardCommand(IntellisenseKeyboardCommand command)
		{
			switch (command)
			{
			case IntellisenseKeyboardCommand.Up:
				if (this.session.Signatures.Count > 1)
				{
					this.IncrementSelectedSignature(-1);
					return true;
				}
				return false;
			case IntellisenseKeyboardCommand.Down:
				if (this.session.Signatures.Count > 1)
				{
					this.IncrementSelectedSignature(1);
					return true;
				}
				return false;
			case IntellisenseKeyboardCommand.Escape:
				this.session.Dismiss();
				return true;
			}
			return false;
		}

		// Token: 0x06001A69 RID: 6761 RVA: 0x00067A28 File Offset: 0x00065C28
		private void IncrementSelectedSignature(int count)
		{
			ReadOnlyObservableCollection<ISignature> sigs = this.session.Signatures;
			int sigCount = sigs.Count;
			if (sigCount == 0)
			{
				return;
			}
			int index = sigs.IndexOf(this.session.SelectedSignature);
			if (index < 0)
			{
				index = 0;
			}
			else
			{
				index += count;
			}
			index %= sigCount;
			if (index < 0)
			{
				index += sigCount;
			}
			this.session.SelectedSignature = sigs[index];
		}

		// Token: 0x06001A6A RID: 6762 RVA: 0x00067A88 File Offset: 0x00065C88
		private void Session_Dismissed(object sender, EventArgs e)
		{
			this.signatureTextBuffer.Properties.RemoveProperty(SignatureHelpConstants.SessionBufferKey);
			this.otherTextBuffer.Properties.RemoveProperty(SignatureHelpConstants.SessionBufferKey);
			this.otherTextBuffer.Properties.RemoveProperty(SignatureHelpConstants.SignatureHelpClassifierContextBufferKey);
			this.classificationFormatMap.ClassificationFormatMappingChanged -= this.ClassificationFormatMap_ClassificationFormatMappingChanged;
			this.session.Dismissed -= this.Session_Dismissed;
			this.session.SelectedSignatureChanged -= this.Session_SelectedSignatureChanged;
			this.control.MouseDown -= this.Control_MouseDown;
			((INotifyCollectionChanged)this.session.Signatures).CollectionChanged -= this.Signatures_CollectionChanged;
			IDisposable disposable = this.otherClassifier as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
			this.UnregisterCurrentSignature();
			this.UnregisterSignatureClassifierEvents();
		}

		// Token: 0x040009D8 RID: 2520
		private ITrackingSpan presentationSpan;

		// Token: 0x040009D9 RID: 2521
		private readonly SignatureHelpPresenterControl control;

		// Token: 0x040009DA RID: 2522
		private readonly ISignatureHelpSession session;

		// Token: 0x040009DB RID: 2523
		private readonly ITextBuffer signatureTextBuffer;

		// Token: 0x040009DC RID: 2524
		private readonly ITextBuffer otherTextBuffer;

		// Token: 0x040009DD RID: 2525
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x040009DE RID: 2526
		private readonly IClassifierAggregatorService classifierAggregatorService;

		// Token: 0x040009DF RID: 2527
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x040009E0 RID: 2528
		private readonly IContentType defaultExtendedContentType;

		// Token: 0x040009E1 RID: 2529
		private ISignature currentSignature;

		// Token: 0x040009E2 RID: 2530
		private IClassifier signatureClassifier;

		// Token: 0x040009E3 RID: 2531
		private IClassifier otherClassifier;

		// Token: 0x040009E4 RID: 2532
		private const string DefaultExtendedContentTypeName = " default  Signature Help Ex";

		// Token: 0x040009E5 RID: 2533
		[Export]
		[Name(" default  Signature Help Ex")]
		[BaseDefinition("sighelp")]
		private static readonly ContentTypeDefinition defaultContentTypeDefinition;

		// Token: 0x040009E6 RID: 2534
		private bool inCollectionChangedUpdate;

		// Token: 0x040009E7 RID: 2535
		private bool delayReclassifySignatureActive;
	}
}
