using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Windows.Markup;
using System.Xaml.MS.Impl;
using System.Xaml.Schema;
using MS.Internal.Xaml.Context;
using MS.Internal.Xaml.Parser;
using MS.Internal.Xaml.Runtime;

namespace System.Xaml
{
	// Token: 0x0200001A RID: 26
	public class XamlObjectWriter : XamlWriter, IXamlLineInfoConsumer, IAddLineInfo, ICheckIfInitialized
	{
		// Token: 0x06000089 RID: 137 RVA: 0x0001AD52 File Offset: 0x00019B52
		public XamlObjectWriter(XamlSchemaContext schemaContext)
		{
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this.Initialize(schemaContext, null, null);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x0001AD71 File Offset: 0x00019B71
		public XamlObjectWriter(XamlSchemaContext schemaContext, XamlObjectWriterSettings settings)
		{
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			this.Initialize(schemaContext, null, settings);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0001AD90 File Offset: 0x00019B90
		internal XamlObjectWriter(XamlSavedContext savedContext, XamlObjectWriterSettings settings)
		{
			if (savedContext == null)
			{
				throw new ArgumentNullException("savedContext");
			}
			if (savedContext.SchemaContext == null)
			{
				throw new ArgumentException(SR.Get("SavedContextSchemaContextNull"), "savedContext");
			}
			this.Initialize(savedContext.SchemaContext, savedContext, settings);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0001ADDC File Offset: 0x00019BDC
		private void Initialize(XamlSchemaContext schemaContext, XamlSavedContext savedContext, XamlObjectWriterSettings settings)
		{
			this._inDispose = false;
			if (schemaContext == null)
			{
				throw new ArgumentNullException("schemaContext");
			}
			if (savedContext != null && schemaContext != savedContext.SchemaContext)
			{
				throw new ArgumentException(SR.Get("SavedContextSchemaContextMismatch"), "schemaContext");
			}
			if (settings != null)
			{
				this._afterBeginInitHandler = settings.AfterBeginInitHandler;
				this._beforePropertiesHandler = settings.BeforePropertiesHandler;
				this._afterPropertiesHandler = settings.AfterPropertiesHandler;
				this._afterEndInitHandler = settings.AfterEndInitHandler;
				this._xamlSetValueHandler = settings.XamlSetValueHandler;
				this._rootObjectInstance = settings.RootObjectInstance;
				this._skipDuplicatePropertyCheck = settings.SkipDuplicatePropertyCheck;
				this._skipProvideValueOnRoot = settings.SkipProvideValueOnRoot;
				this._preferUnconvertedDictionaryKeys = settings.PreferUnconvertedDictionaryKeys;
			}
			INameScope rootNameScope = (settings != null) ? settings.ExternalNameScope : null;
			XamlRuntime runtime = this.CreateRuntime(settings, schemaContext);
			if (savedContext != null)
			{
				this._context = new ObjectWriterContext(savedContext, settings, rootNameScope, runtime);
			}
			else
			{
				if (schemaContext == null)
				{
					throw this._context.WithLineInfo(new XamlInternalException());
				}
				this._context = new ObjectWriterContext(schemaContext, settings, rootNameScope, runtime);
				this._context.AddNamespacePrefix("xml", "http://www.w3.org/XML/1998/namespace");
			}
			this._context.IsInitializedCallback = this;
			this._deferringWriter = new DeferringWriter(this._context);
			this._rootNamescope = null;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x0001AF18 File Offset: 0x00019D18
		private XamlRuntime CreateRuntime(XamlObjectWriterSettings settings, XamlSchemaContext schemaContext)
		{
			XamlRuntime xamlRuntime = null;
			XamlRuntimeSettings xamlRuntimeSettings = null;
			if (settings != null)
			{
				xamlRuntimeSettings = new XamlRuntimeSettings
				{
					IgnoreCanConvert = settings.IgnoreCanConvert
				};
				if (settings.AccessLevel != null)
				{
					xamlRuntime = new PartialTrustTolerantRuntime(xamlRuntimeSettings, settings.AccessLevel, schemaContext);
				}
			}
			if (xamlRuntime == null)
			{
				xamlRuntime = new ClrObjectRuntime(xamlRuntimeSettings, true);
			}
			xamlRuntime.LineInfo = this;
			return xamlRuntime;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x0001AF68 File Offset: 0x00019D68
		protected virtual void OnAfterBeginInit(object value)
		{
			if (this._afterBeginInitHandler != null)
			{
				this._afterBeginInitHandler(this, new XamlObjectEventArgs(value, this._context.BaseUri ?? this._context.SourceBamlUri, this._context.LineNumber_StartObject, this._context.LinePosition_StartObject));
			}
		}

		// Token: 0x0600008F RID: 143 RVA: 0x0001AFBF File Offset: 0x00019DBF
		protected virtual void OnBeforeProperties(object value)
		{
			if (this._beforePropertiesHandler != null)
			{
				this._beforePropertiesHandler(this, new XamlObjectEventArgs(value));
			}
		}

		// Token: 0x06000090 RID: 144 RVA: 0x0001AFDB File Offset: 0x00019DDB
		protected virtual void OnAfterProperties(object value)
		{
			if (this._afterPropertiesHandler != null)
			{
				this._afterPropertiesHandler(this, new XamlObjectEventArgs(value));
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x0001AFF7 File Offset: 0x00019DF7
		protected virtual void OnAfterEndInit(object value)
		{
			if (this._afterEndInitHandler != null)
			{
				this._afterEndInitHandler(this, new XamlObjectEventArgs(value));
			}
		}

		// Token: 0x06000092 RID: 146 RVA: 0x0001B014 File Offset: 0x00019E14
		protected virtual bool OnSetValue(object eventSender, XamlMember member, object value)
		{
			if (this._xamlSetValueHandler != null)
			{
				XamlSetValueEventArgs xamlSetValueEventArgs = new XamlSetValueEventArgs(member, value);
				this._xamlSetValueHandler(eventSender, xamlSetValueEventArgs);
				return xamlSetValueEventArgs.Handled;
			}
			return false;
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000093 RID: 147 RVA: 0x0001B046 File Offset: 0x00019E46
		private NameFixupGraph NameFixupGraph
		{
			get
			{
				if (this._nameFixupGraph == null)
				{
					this._nameFixupGraph = new NameFixupGraph();
				}
				return this._nameFixupGraph;
			}
		}

		// Token: 0x06000094 RID: 148 RVA: 0x0001B061 File Offset: 0x00019E61
		private bool HasUnresolvedChildren(object parent)
		{
			return this._nameFixupGraph != null && this._nameFixupGraph.HasUnresolvedChildren(parent);
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000095 RID: 149 RVA: 0x0001B079 File Offset: 0x00019E79
		private Dictionary<object, List<XamlObjectWriter.PendingCollectionAdd>> PendingCollectionAdds
		{
			get
			{
				if (this._pendingCollectionAdds == null)
				{
					this._pendingCollectionAdds = new Dictionary<object, List<XamlObjectWriter.PendingCollectionAdd>>();
				}
				return this._pendingCollectionAdds;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000096 RID: 150 RVA: 0x0001B094 File Offset: 0x00019E94
		private Dictionary<object, ObjectWriterContext> PendingKeyConversionContexts
		{
			get
			{
				if (this._pendingKeyConversionContexts == null)
				{
					this._pendingKeyConversionContexts = new Dictionary<object, ObjectWriterContext>();
				}
				return this._pendingKeyConversionContexts;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000097 RID: 151 RVA: 0x0001B0AF File Offset: 0x00019EAF
		private XamlRuntime Runtime
		{
			get
			{
				return this._context.Runtime;
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x0001B0BC File Offset: 0x00019EBC
		private void TryCreateParentInstance(ObjectWriterContext ctx)
		{
			if (ctx.ParentInstance == null && ctx.ParentProperty != XamlLanguage.Arguments)
			{
				ctx.LiftScope();
				this.Logic_CreateAndAssignToParentStart(ctx);
				ctx.UnLiftScope();
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0001B0EC File Offset: 0x00019EEC
		public override void WriteGetObject()
		{
			this.ThrowIfDisposed();
			this._deferringWriter.WriteGetObject();
			if (this._deferringWriter.Handled)
			{
				return;
			}
			if (this._nextNodeMustBeEndMember)
			{
				string message = SR.Get("ValueMustBeFollowedByEndMember");
				throw this._context.WithLineInfo(new XamlObjectWriterException(message));
			}
			XamlMember xamlMember = (this._context.CurrentType == null && this._context.Depth > 1) ? this._context.ParentProperty : this._context.CurrentProperty;
			if (xamlMember == null)
			{
				XamlType xamlType = (this._context.CurrentType == null && this._context.Depth > 1) ? this._context.ParentType : this._context.CurrentType;
				string message2 = (xamlType != null) ? SR.Get("NoPropertyInCurrentFrame_GO", new object[]
				{
					xamlType.ToString()
				}) : SR.Get("NoPropertyInCurrentFrame_GO_noType");
				throw this._context.WithLineInfo(new XamlObjectWriterException(message2));
			}
			this._lastInstance = null;
			if (this._context.CurrentType != null)
			{
				this._context.PushScope();
			}
			this.TryCreateParentInstance(this._context);
			this._context.CurrentIsObjectFromMember = true;
			object parentInstance = this._context.ParentInstance;
			this._context.CurrentType = xamlMember.Type;
			object value = this.Runtime.GetValue(parentInstance, xamlMember);
			ObjectWriterContext context = this._context;
			object obj = value;
			if (obj == null)
			{
				throw this._context.WithLineInfo(new XamlObjectWriterException(SR.Get("GetObjectNull", new object[]
				{
					parentInstance.GetType(),
					xamlMember.Name
				})));
			}
			context.CurrentInstance = obj;
			if (xamlMember.Type.IsCollection || xamlMember.Type.IsDictionary)
			{
				this._context.CurrentCollection = value;
			}
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0001B2D4 File Offset: 0x0001A0D4
		public override void WriteStartObject(XamlType xamlType)
		{
			this.ThrowIfDisposed();
			if (xamlType == null)
			{
				throw new ArgumentNullException("xamlType");
			}
			this._deferringWriter.WriteStartObject(xamlType);
			if (this._deferringWriter.Handled)
			{
				return;
			}
			this._context.LineNumber_StartObject = this._context.LineNumber;
			this._context.LinePosition_StartObject = this._context.LinePosition;
			if (this._nextNodeMustBeEndMember)
			{
				string message = SR.Get("ValueMustBeFollowedByEndMember");
				throw this._context.WithLineInfo(new XamlObjectWriterException(message));
			}
			if (xamlType.IsUnknown)
			{
				string message2 = SR.Get("CantCreateUnknownType", new object[]
				{
					xamlType.GetQualifiedName()
				});
				throw this._context.WithLineInfo(new XamlObjectWriterException(message2));
			}
			if (this._context.CurrentType != null && this._context.CurrentProperty == null)
			{
				string message3 = SR.Get("NoPropertyInCurrentFrame_SO", new object[]
				{
					xamlType.ToString(),
					this._context.CurrentType.ToString()
				});
				throw this._context.WithLineInfo(new XamlObjectWriterException(message3));
			}
			this._lastInstance = null;
			if (this._context.CurrentType != null)
			{
				this._context.PushScope();
			}
			this._context.CurrentType = xamlType;
			if (this._context.LiveDepth == 1 && this._rootObjectInstance != null)
			{
				XamlType xamlType2 = this.GetXamlType(this._rootObjectInstance.GetType());
				if (!xamlType2.CanAssignTo(this._context.CurrentType))
				{
					throw new XamlParseException(SR.Get("CantAssignRootInstance", new object[]
					{
						xamlType2.GetQualifiedName(),
						xamlType.GetQualifiedName()
					}));
				}
				this._context.CurrentInstance = this._rootObjectInstance;
				if (this._context.CurrentType.IsCollection || this._context.CurrentType.IsDictionary)
				{
					this._context.CurrentCollection = this._rootObjectInstance;
				}
				this.Logic_BeginInit(this._context);
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0001B4EC File Offset: 0x0001A2EC
		public override void WriteEndObject()
		{
			this.ThrowIfDisposed();
			this._deferringWriter.WriteEndObject();
			if (this._deferringWriter.Handled)
			{
				if (this._deferringWriter.Mode == DeferringMode.TemplateReady)
				{
					XamlNodeList xamlNodeList = this._deferringWriter.CollectTemplateList();
					this._context.PushScope();
					this._context.CurrentInstance = xamlNodeList.GetReader();
				}
				return;
			}
			if (this._nextNodeMustBeEndMember)
			{
				string message = SR.Get("ValueMustBeFollowedByEndMember");
				throw this._context.WithLineInfo(new XamlObjectWriterException(message));
			}
			if (this._context.CurrentType == null)
			{
				string message2 = SR.Get("NoTypeInCurrentFrame_EO");
				throw this._context.WithLineInfo(new XamlObjectWriterException(message2));
			}
			if (this._context.CurrentProperty != null)
			{
				string message3 = SR.Get("OpenPropertyInCurrentFrame_EO", new object[]
				{
					this._context.CurrentType.ToString(),
					this._context.CurrentProperty.ToString()
				});
				throw this._context.WithLineInfo(new XamlObjectWriterException(message3));
			}
			bool flag = this.HasUnresolvedChildren(this._context.CurrentInstance);
			bool flag2 = this._context.CurrentInstance is NameFixupToken;
			if (!this._context.CurrentIsObjectFromMember)
			{
				if (this._context.CurrentInstance == null)
				{
					this.Logic_CreateAndAssignToParentStart(this._context);
				}
				XamlType currentType = this._context.CurrentType;
				object currentInstance = this._context.CurrentInstance;
				this.OnAfterProperties(currentInstance);
				if (this._context.CurrentType.IsMarkupExtension)
				{
					if (flag)
					{
						this.Logic_DeferProvideValue(this._context);
					}
					else
					{
						this.ExecutePendingAdds(this._context.CurrentType, this._context.CurrentInstance);
						this.Logic_EndInit(this._context);
						currentInstance = this._context.CurrentInstance;
						this.Logic_AssignProvidedValue(this._context);
						if (this._context.CurrentInstanceRegisteredName != null)
						{
							if (this._nameFixupGraph != null)
							{
								this.TriggerNameResolution(currentInstance, this._context.CurrentInstanceRegisteredName);
							}
							this._context.CurrentInstanceRegisteredName = null;
						}
						currentInstance = this._context.CurrentInstance;
						flag2 = (currentInstance is NameFixupToken);
						flag = (!flag2 && this.HasUnresolvedChildren(currentInstance));
					}
				}
				else
				{
					if (this._context.LiveDepth > 1 && !this._context.CurrentWasAssignedAtCreation)
					{
						this.Logic_DoAssignmentToParentProperty(this._context);
					}
					if (flag)
					{
						if (this._context.LiveDepth > 1)
						{
							this.Logic_AddDependencyForUnresolvedChildren(this._context, null);
						}
					}
					else if (!flag2)
					{
						this.ExecutePendingAdds(this._context.CurrentType, this._context.CurrentInstance);
						this.Logic_EndInit(this._context);
					}
				}
			}
			else
			{
				if (flag)
				{
					this.Logic_AddDependencyForUnresolvedChildren(this._context, null);
				}
				else
				{
					this.ExecutePendingAdds(this._context.CurrentType, this._context.CurrentInstance);
				}
				if (this._context.ParentIsPropertyValueSet)
				{
					throw this._context.WithLineInfo(new XamlDuplicateMemberException(this._context.ParentProperty, this._context.ParentType));
				}
			}
			this._lastInstance = this._context.CurrentInstance;
			string currentInstanceRegisteredName = this._context.CurrentInstanceRegisteredName;
			if (this._context.LiveDepth == 1)
			{
				this._rootNamescope = this._context.RootNameScope;
			}
			this._context.PopScope();
			if (flag)
			{
				this._nameFixupGraph.IsOffTheStack(this._lastInstance, currentInstanceRegisteredName, this._context.LineNumber, this._context.LinePosition);
			}
			else if (flag2)
			{
				if (currentInstanceRegisteredName != null)
				{
					NameFixupToken nameFixupToken = (NameFixupToken)this._lastInstance;
					if (nameFixupToken.FixupType == FixupType.ObjectInitializationValue && !nameFixupToken.CanAssignDirectly)
					{
						nameFixupToken.SavedContext.Stack.PreviousFrame.InstanceRegisteredName = currentInstanceRegisteredName;
					}
				}
			}
			else if (this._nameFixupGraph != null)
			{
				this.TriggerNameResolution(this._lastInstance, currentInstanceRegisteredName);
			}
			if (this._context.LiveDepth == 0 && !this._inDispose)
			{
				this.CompleteNameReferences();
				this._context.RaiseNameScopeInitializationCompleteEvent();
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0001B90C File Offset: 0x0001A70C
		public override void WriteStartMember(XamlMember property)
		{
			this.ThrowIfDisposed();
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			this._deferringWriter.WriteStartMember(property);
			if (this._deferringWriter.Handled)
			{
				return;
			}
			string text = null;
			if (this._nextNodeMustBeEndMember)
			{
				text = SR.Get("ValueMustBeFollowedByEndMember");
			}
			else if (property == XamlLanguage.UnknownContent)
			{
				text = SR.Get("TypeHasNoContentProperty", new object[]
				{
					this._context.CurrentType
				});
			}
			else if (property.IsUnknown)
			{
				text = SR.Get("CantSetUnknownProperty", new object[]
				{
					property.ToString()
				});
			}
			else if (this._context.CurrentProperty != null)
			{
				text = SR.Get("OpenPropertyInCurrentFrame_SM", new object[]
				{
					this._context.CurrentType.ToString(),
					this._context.CurrentProperty.ToString(),
					property.ToString()
				});
			}
			else if (this._context.CurrentType == null)
			{
				text = SR.Get("NoTypeInCurrentFrame_SM", new object[]
				{
					property.ToString()
				});
			}
			if (text != null)
			{
				throw this._context.WithLineInfo(new XamlObjectWriterException(text));
			}
			this._context.CurrentProperty = property;
			this.Logic_DuplicatePropertyCheck(this._context, property, false);
			if (this._context.CurrentInstance == null)
			{
				if (!this.IsConstructionDirective(this._context.CurrentProperty) && !this.IsDirectiveAllowedOnNullInstance(this._context.CurrentProperty, this._context.CurrentType))
				{
					this.Logic_CreateAndAssignToParentStart(this._context);
				}
				if (property == XamlLanguage.PositionalParameters)
				{
					this._context.CurrentCollection = new List<PositionalParameterDescriptor>();
				}
			}
			else
			{
				if (this.IsTextConstructionDirective(property))
				{
					throw this._context.WithLineInfo(new XamlObjectWriterException(SR.Get("LateConstructionDirective", new object[]
					{
						property.Name
					})));
				}
				if (this._context.CurrentIsTypeConvertedObject)
				{
					if (!property.IsDirective && !property.IsAttachable)
					{
						throw this._context.WithLineInfo(new XamlObjectWriterException(SR.Get("SettingPropertiesIsNotAllowed", new object[]
						{
							property.Name
						})));
					}
					if (property.IsAttachable && this._context.CurrentInstance is NameFixupToken)
					{
						NameFixupToken nameFixupToken = (NameFixupToken)this._context.CurrentInstance;
						throw this._context.WithLineInfo(new XamlObjectWriterException(SR.Get("AttachedPropOnFwdRefTC", new object[]
						{
							property,
							this._context.CurrentType,
							string.Join(", ", nameFixupToken.NeededNames.ToArray())
						})));
					}
				}
			}
			if (property.IsDirective && property != XamlLanguage.Items && property != XamlLanguage.PositionalParameters)
			{
				XamlType type = property.Type;
				if (type.IsCollection || type.IsDictionary)
				{
					this._context.CurrentCollection = this.Runtime.CreateInstance(property.Type, null);
				}
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x0001BC28 File Offset: 0x0001AA28
		public override void WriteEndMember()
		{
			this.ThrowIfDisposed();
			this._deferringWriter.WriteEndMember();
			if (this._deferringWriter.Handled)
			{
				return;
			}
			XamlMember xamlMember;
			if (this._context.CurrentType == null)
			{
				xamlMember = this._context.ParentProperty;
			}
			else
			{
				xamlMember = this._context.CurrentProperty;
			}
			if (xamlMember == null)
			{
				string message = (this._context.CurrentType != null) ? SR.Get("NoPropertyInCurrentFrame_EM", new object[]
				{
					this._context.CurrentType.ToString()
				}) : SR.Get("NoPropertyInCurrentFrame_EM_noType");
				throw this._context.WithLineInfo(new XamlObjectWriterException(message));
			}
			this._nextNodeMustBeEndMember = false;
			this._lastInstance = null;
			if (xamlMember == XamlLanguage.Arguments)
			{
				this._context.CurrentCtorArgs = ((List<object>)this._context.CurrentCollection).ToArray();
			}
			else if (xamlMember == XamlLanguage.Initialization)
			{
				this.Logic_CreateFromInitializationValue(this._context);
			}
			else if (xamlMember == XamlLanguage.Items)
			{
				this._context.CurrentCollection = null;
			}
			else if (xamlMember == XamlLanguage.PositionalParameters)
			{
				this.Logic_ConvertPositionalParamsToArgs(this._context);
			}
			else if (xamlMember == XamlLanguage.Class)
			{
				object value = null;
				if (this._context.CurrentType == null)
				{
					value = this._context.CurrentInstance;
					this._context.PopScope();
				}
				this.Logic_ValidateXClass(this._context, value);
			}
			else if (this._context.CurrentType == null)
			{
				object currentInstance = this._context.CurrentInstance;
				bool flag = true;
				if (currentInstance != null)
				{
					MarkupExtension markupExtension = currentInstance as MarkupExtension;
					if (markupExtension != null)
					{
						this._context.CurrentInstance = markupExtension;
						XamlType xamlType = this.GetXamlType(currentInstance.GetType());
						if (!xamlMember.Type.IsMarkupExtension || !xamlType.CanAssignTo(xamlMember.Type))
						{
							this.Logic_AssignProvidedValue(this._context);
							flag = false;
						}
					}
					else
					{
						XamlType xamlType2 = this.GetXamlType(currentInstance.GetType());
						if (xamlType2 == XamlLanguage.String || !xamlType2.CanAssignTo(xamlMember.Type))
						{
							if (xamlMember.IsDirective && xamlMember == XamlLanguage.Key && !this.Logic_ShouldConvertKey(this._context))
							{
								flag = true;
								this._context.ParentKeyIsUnconverted = true;
							}
							else
							{
								flag = this.Logic_CreatePropertyValueFromValue(this._context);
							}
						}
					}
				}
				this._lastInstance = this._context.CurrentInstance;
				if (flag)
				{
					this.Logic_DoAssignmentToParentProperty(this._context);
				}
				this._context.PopScope();
			}
			this._context.CurrentProperty = null;
			this._context.CurrentIsPropertyValueSet = false;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0001BEF4 File Offset: 0x0001ACF4
		public override void WriteValue(object value)
		{
			this.ThrowIfDisposed();
			this._deferringWriter.WriteValue(value);
			if (this._deferringWriter.Handled)
			{
				if (this._deferringWriter.Mode == DeferringMode.TemplateReady)
				{
					XamlNodeList xamlNodeList = this._deferringWriter.CollectTemplateList();
					this._context.PushScope();
					this._context.CurrentInstance = xamlNodeList.GetReader();
				}
				return;
			}
			XamlMember currentProperty = this._context.CurrentProperty;
			if (currentProperty == null)
			{
				string message = (this._context.CurrentType != null) ? SR.Get("NoPropertyInCurrentFrame_V", new object[]
				{
					value,
					this._context.CurrentType.ToString()
				}) : SR.Get("NoPropertyInCurrentFrame_V_noType", new object[]
				{
					value
				});
				throw this._context.WithLineInfo(new XamlObjectWriterException(message));
			}
			this._lastInstance = null;
			this._context.PushScope();
			this._context.CurrentInstance = value;
			XamlMember xamlMember = currentProperty;
			this._nextNodeMustBeEndMember = true;
			if (xamlMember.IsDirective)
			{
				XamlType type = xamlMember.Type;
				if (type.IsCollection || type.IsDictionary)
				{
					this._nextNodeMustBeEndMember = false;
					if (xamlMember == XamlLanguage.PositionalParameters)
					{
						this._context.CurrentType = XamlLanguage.PositionalParameterDescriptor;
						this._context.CurrentInstance = new PositionalParameterDescriptor(value, true);
						this.Logic_DoAssignmentToParentCollection(this._context);
						this._context.PopScope();
						return;
					}
					this._context.CurrentInstance = value;
					this.Logic_DoAssignmentToParentCollection(this._context);
					this._context.PopScope();
				}
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x0001C090 File Offset: 0x0001AE90
		public override void WriteNamespace(NamespaceDeclaration namespaceDeclaration)
		{
			this.ThrowIfDisposed();
			if (namespaceDeclaration == null)
			{
				throw new ArgumentNullException("namespaceDeclaration");
			}
			if (namespaceDeclaration.Prefix == null)
			{
				throw new ArgumentException(SR.Get("NamespaceDeclarationPrefixCannotBeNull"));
			}
			if (namespaceDeclaration.Namespace == null)
			{
				throw new ArgumentException(SR.Get("NamespaceDeclarationNamespaceCannotBeNull"));
			}
			this._deferringWriter.WriteNamespace(namespaceDeclaration);
			if (this._deferringWriter.Handled)
			{
				return;
			}
			if (this._nextNodeMustBeEndMember)
			{
				string message = SR.Get("ValueMustBeFollowedByEndMember");
				throw this._context.WithLineInfo(new XamlObjectWriterException(message));
			}
			if (this._context.CurrentType != null && this._context.CurrentProperty == null)
			{
				string message2 = SR.Get("NoPropertyInCurrentFrame_NS", new object[]
				{
					namespaceDeclaration.Prefix,
					namespaceDeclaration.Namespace,
					this._context.CurrentType.ToString()
				});
				throw this._context.WithLineInfo(new XamlObjectWriterException(message2));
			}
			if (this._context.CurrentType != null)
			{
				this._context.PushScope();
			}
			this._context.AddNamespacePrefix(namespaceDeclaration.Prefix, namespaceDeclaration.Namespace);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0001C1C4 File Offset: 0x0001AFC4
		public void Clear()
		{
			this.ThrowIfDisposed();
			while (this._context.LiveDepth > 0)
			{
				this._context.PopScope();
			}
			this._rootNamescope = null;
			this._nextNodeMustBeEndMember = false;
			this._deferringWriter.Clear();
			this._context.PushScope();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0001C218 File Offset: 0x0001B018
		protected override void Dispose(bool disposing)
		{
			try
			{
				this._inDispose = true;
				if (disposing && !base.IsDisposed)
				{
					if (this._context.LiveDepth > 1 || this._context.CurrentType != null)
					{
						while (this._context.LiveDepth > 0)
						{
							if (this._context.CurrentProperty != null)
							{
								this.WriteEndMember();
							}
							this.WriteEndObject();
						}
					}
					this._deferringWriter.Close();
					this._deferringWriter = null;
					this._context = null;
					this._afterBeginInitHandler = null;
					this._beforePropertiesHandler = null;
					this._afterPropertiesHandler = null;
					this._afterEndInitHandler = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
				this._inDispose = false;
			}
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x0001C2E8 File Offset: 0x0001B0E8
		private void ThrowIfDisposed()
		{
			if (base.IsDisposed)
			{
				throw new ObjectDisposedException("XamlObjectWriter");
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x0001C2FD File Offset: 0x0001B0FD
		public INameScope RootNameScope
		{
			get
			{
				if (this._rootNamescope != null)
				{
					return this._rootNamescope;
				}
				return this._context.RootNameScope;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x0001C319 File Offset: 0x0001B119
		public virtual object Result
		{
			get
			{
				return this._lastInstance;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x0001C321 File Offset: 0x0001B121
		public override XamlSchemaContext SchemaContext
		{
			get
			{
				this.ThrowIfDisposed();
				return this._context.SchemaContext;
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x0001C334 File Offset: 0x0001B134
		public void SetLineInfo(int lineNumber, int linePosition)
		{
			this.ThrowIfDisposed();
			this._context.LineNumber = lineNumber;
			this._context.LinePosition = linePosition;
			this._deferringWriter.SetLineInfo(lineNumber, linePosition);
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x0001C361 File Offset: 0x0001B161
		public bool ShouldProvideLineInfo
		{
			get
			{
				this.ThrowIfDisposed();
				return true;
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0001C36A File Offset: 0x0001B16A
		XamlException IAddLineInfo.WithLineInfo(XamlException ex)
		{
			return this._context.WithLineInfo(ex);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x0001C378 File Offset: 0x0001B178
		private object GetKeyFromInstance(object instance, XamlType instanceType, IAddLineInfo lineInfo)
		{
			XamlMember aliasedProperty = instanceType.GetAliasedProperty(XamlLanguage.Key);
			if (aliasedProperty == null || instance == null)
			{
				throw lineInfo.WithLineInfo(new XamlObjectWriterException(SR.Get("MissingKey", new object[]
				{
					instanceType.Name
				})));
			}
			return this.Runtime.GetValue(instance, aliasedProperty);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x0001C3D0 File Offset: 0x0001B1D0
		private XamlType GetXamlType(Type clrType)
		{
			XamlType xamlType = this.SchemaContext.GetXamlType(clrType);
			if (xamlType == null)
			{
				throw new InvalidOperationException(SR.Get("ObjectWriterTypeNotAllowed", new object[]
				{
					this.SchemaContext.GetType(),
					clrType
				}));
			}
			return xamlType;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0001C41C File Offset: 0x0001B21C
		private bool IsConstructionDirective(XamlMember xamlMember)
		{
			return xamlMember == XamlLanguage.Arguments || xamlMember == XamlLanguage.Base || xamlMember == XamlLanguage.FactoryMethod || xamlMember == XamlLanguage.Initialization || xamlMember == XamlLanguage.PositionalParameters || xamlMember == XamlLanguage.TypeArguments;
		}

		// Token: 0x060000AC RID: 172 RVA: 0x0001C477 File Offset: 0x0001B277
		private bool IsTextConstructionDirective(XamlMember xamlMember)
		{
			return xamlMember == XamlLanguage.Arguments || xamlMember == XamlLanguage.FactoryMethod || xamlMember == XamlLanguage.PositionalParameters || xamlMember == XamlLanguage.TypeArguments;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0001C4AD File Offset: 0x0001B2AD
		private bool IsDirectiveAllowedOnNullInstance(XamlMember xamlMember, XamlType xamlType)
		{
			return xamlMember == XamlLanguage.Key || (xamlMember == XamlLanguage.Uid && null == xamlType.GetAliasedProperty(XamlLanguage.Uid));
		}

		// Token: 0x060000AE RID: 174 RVA: 0x0001C4E4 File Offset: 0x0001B2E4
		private void Logic_CreateAndAssignToParentStart(ObjectWriterContext ctx)
		{
			XamlType currentType = ctx.CurrentType;
			if (ctx.CurrentIsObjectFromMember)
			{
				throw ctx.WithLineInfo(new XamlInternalException(SR.Get("ConstructImplicitType")));
			}
			if (currentType.IsMarkupExtension && ctx.CurrentCtorArgs != null)
			{
				object[] currentCtorArgs = ctx.CurrentCtorArgs;
				for (int i = 0; i < currentCtorArgs.Length; i++)
				{
					MarkupExtension markupExtension = currentCtorArgs[i] as MarkupExtension;
					if (markupExtension != null)
					{
						currentCtorArgs[i] = this.Logic_PushAndPopAProvideValueStackFrame(ctx, XamlLanguage.PositionalParameters, markupExtension, false);
					}
				}
			}
			object obj;
			object obj2;
			if (!ctx.CurrentHasPreconstructionPropertyValuesDictionary || !ctx.CurrentPreconstructionPropertyValues.TryGetValue(XamlLanguage.FactoryMethod, out obj))
			{
				obj2 = this.Runtime.CreateInstance(currentType, ctx.CurrentCtorArgs);
			}
			else
			{
				XamlPropertyName xamlPropertyName = XamlPropertyName.Parse((string)obj);
				if (xamlPropertyName == null)
				{
					string message = string.Format(TypeConverterHelper.InvariantEnglishUS, SR.Get("InvalidExpression"), obj);
					throw ctx.WithLineInfo(new XamlInternalException(message));
				}
				XamlType xamlType;
				if (xamlPropertyName.Owner == null)
				{
					xamlType = currentType;
				}
				else
				{
					xamlType = ctx.GetXamlType(xamlPropertyName.Owner);
					if (xamlType == null)
					{
						XamlTypeName xamlTypeName = ctx.GetXamlTypeName(xamlPropertyName.Owner);
						throw ctx.WithLineInfo(new XamlObjectWriterException(SR.Get("CannotResolveTypeForFactoryMethod", new object[]
						{
							xamlTypeName,
							xamlPropertyName.Name
						})));
					}
				}
				obj2 = this.Runtime.CreateWithFactoryMethod(xamlType, xamlPropertyName.Name, ctx.CurrentCtorArgs);
				XamlType xamlType2 = this.GetXamlType(obj2.GetType());
				if (!xamlType2.CanAssignTo(currentType))
				{
					throw ctx.WithLineInfo(new XamlObjectWriterException(SR.Get("NotAssignableFrom", new object[]
					{
						currentType.GetQualifiedName(),
						xamlType2.GetQualifiedName()
					})));
				}
			}
			ctx.CurrentCtorArgs = null;
			ctx.CurrentInstance = obj2;
			if (currentType.IsCollection || currentType.IsDictionary)
			{
				ctx.CurrentCollection = obj2;
			}
			this.Logic_BeginInit(ctx);
			if (ctx.LiveDepth > 1 && !(obj2 is MarkupExtension) && ctx.LiveDepth > 1)
			{
				this.Logic_CheckAssignmentToParentStart(ctx);
			}
			this.OnBeforeProperties(obj2);
			this.Logic_ApplyCurrentPreconstructionPropertyValues(ctx);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0001C6EC File Offset: 0x0001B4EC
		private void Logic_ConvertPositionalParamsToArgs(ObjectWriterContext ctx)
		{
			XamlType currentType = ctx.CurrentType;
			if (!currentType.IsMarkupExtension)
			{
				throw ctx.WithLineInfo(new XamlInternalException(SR.Get("NonMEWithPositionalParameters")));
			}
			List<PositionalParameterDescriptor> list = (List<PositionalParameterDescriptor>)ctx.CurrentCollection;
			object[] array = new object[list.Count];
			IEnumerable<XamlType> positionalParameters = currentType.GetPositionalParameters(list.Count);
			if (positionalParameters == null)
			{
				string message = string.Format(TypeConverterHelper.InvariantEnglishUS, SR.Get("NoSuchConstructor"), list.Count, currentType.Name);
				throw ctx.WithLineInfo(new XamlObjectWriterException(message));
			}
			int num = 0;
			foreach (XamlType xamlType in positionalParameters)
			{
				if (num >= list.Count)
				{
					throw ctx.WithLineInfo(new XamlInternalException(SR.Get("PositionalParamsWrongLength")));
				}
				PositionalParameterDescriptor positionalParameterDescriptor = list[num];
				object obj;
				if (positionalParameterDescriptor.WasText)
				{
					XamlValueConverter<TypeConverter> typeConverter = xamlType.TypeConverter;
					object value = positionalParameterDescriptor.Value;
					obj = this.Logic_CreateFromValue(ctx, typeConverter, value, null, xamlType.Name);
				}
				else
				{
					obj = list[num].Value;
				}
				array[num++] = obj;
				ctx.CurrentCtorArgs = array;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x0001C840 File Offset: 0x0001B640
		private void Logic_CreateFromInitializationValue(ObjectWriterContext ctx)
		{
			XamlType parentType = ctx.ParentType;
			XamlValueConverter<TypeConverter> typeConverter = parentType.TypeConverter;
			object currentInstance = ctx.CurrentInstance;
			if (parentType.IsUnknown)
			{
				string message = SR.Get("CantCreateUnknownType", new object[]
				{
					parentType.GetQualifiedName()
				});
				throw ctx.WithLineInfo(new XamlObjectWriterException(message));
			}
			if (typeConverter == null)
			{
				throw ctx.WithLineInfo(new XamlObjectWriterException(SR.Get("InitializationSyntaxWithoutTypeConverter", new object[]
				{
					parentType.GetQualifiedName()
				})));
			}
			object obj = this.Logic_CreateFromValue(ctx, typeConverter, currentInstance, null, parentType.Name);
			ctx.PopScope();
			ctx.CurrentInstance = obj;
			ctx.CurrentIsTypeConvertedObject = true;
			if (!(obj is NameFixupToken))
			{
				if (parentType.IsCollection || parentType.IsDictionary)
				{
					ctx.CurrentCollection = obj;
				}
				this.Logic_ApplyCurrentPreconstructionPropertyValues(ctx, true);
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0001C90F File Offset: 0x0001B70F
		private object Logic_CreateFromValue(ObjectWriterContext ctx, XamlValueConverter<TypeConverter> typeConverter, object value, XamlMember property, string targetName)
		{
			return this.Logic_CreateFromValue(ctx, typeConverter, value, property, targetName, this);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0001C920 File Offset: 0x0001B720
		private object Logic_CreateFromValue(ObjectWriterContext ctx, XamlValueConverter<TypeConverter> typeConverter, object value, XamlMember property, string targetName, IAddLineInfo lineInfo)
		{
			object result;
			try
			{
				result = this.Runtime.CreateFromValue(ctx.ServiceProviderContext, typeConverter, value, property);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				string message = SR.Get("TypeConverterFailed", new object[]
				{
					targetName,
					value
				});
				throw lineInfo.WithLineInfo(new XamlObjectWriterException(message, ex));
			}
			return result;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0001C98C File Offset: 0x0001B78C
		private bool Logic_CreatePropertyValueFromValue(ObjectWriterContext ctx)
		{
			XamlMember parentProperty = ctx.ParentProperty;
			XamlType type = parentProperty.Type;
			object currentInstance = ctx.CurrentInstance;
			XamlReader xamlReader = currentInstance as XamlReader;
			if (xamlReader != null)
			{
				XamlValueConverter<XamlDeferringLoader> deferringLoader = parentProperty.DeferringLoader;
				if (deferringLoader != null)
				{
					ctx.CurrentInstance = this.Runtime.DeferredLoad(ctx.ServiceProviderContext, deferringLoader, xamlReader);
					return true;
				}
			}
			XamlValueConverter<TypeConverter> typeConverter = parentProperty.TypeConverter;
			XamlType xamlType;
			if (parentProperty.IsAttachable)
			{
				xamlType = parentProperty.DeclaringType;
			}
			else
			{
				xamlType = ctx.ParentType;
			}
			if (parentProperty != null && !parentProperty.IsUnknown && xamlType != null)
			{
				XamlType grandParentType = ctx.GrandParentType;
				if (parentProperty.IsDirective && parentProperty == XamlLanguage.Key && grandParentType != null && grandParentType.IsDictionary)
				{
					typeConverter = grandParentType.KeyType.TypeConverter;
				}
				if (typeConverter != null && typeConverter.ConverterType != null && typeConverter != BuiltInValueConverter.String)
				{
					TypeConverter converterInstance = this.Runtime.GetConverterInstance<TypeConverter>(typeConverter);
					if (converterInstance != null && xamlType.SetTypeConverterHandler != null)
					{
						XamlSetTypeConverterEventArgs xamlSetTypeConverterEventArgs = new XamlSetTypeConverterEventArgs(parentProperty, converterInstance, currentInstance, ctx.ServiceProviderContext, TypeConverterHelper.InvariantEnglishUS, ctx.ParentInstance);
						xamlSetTypeConverterEventArgs.CurrentType = xamlType;
						xamlType.SetTypeConverterHandler(ctx.ParentInstance, xamlSetTypeConverterEventArgs);
						if (xamlSetTypeConverterEventArgs.Handled)
						{
							return false;
						}
					}
				}
			}
			object currentInstance2;
			if (typeConverter != null)
			{
				currentInstance2 = this.Logic_CreateFromValue(ctx, typeConverter, currentInstance, parentProperty, parentProperty.Name);
			}
			else
			{
				currentInstance2 = currentInstance;
			}
			ctx.CurrentInstance = currentInstance2;
			return true;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0001CB1C File Offset: 0x0001B91C
		private bool Logic_ShouldConvertKey(ObjectWriterContext ctx)
		{
			if (!this._preferUnconvertedDictionaryKeys || ctx.GrandParentShouldConvertChildKeys)
			{
				return true;
			}
			if (ctx.GrandParentShouldNotConvertChildKeys)
			{
				return false;
			}
			XamlType grandParentType = ctx.GrandParentType;
			if (grandParentType != null && grandParentType.IsDictionary && typeof(IDictionary).IsAssignableFrom(grandParentType.UnderlyingType) && !XamlObjectWriter.IsBuiltInGenericDictionary(grandParentType.UnderlyingType))
			{
				return false;
			}
			ctx.GrandParentShouldConvertChildKeys = true;
			return true;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0001CB8C File Offset: 0x0001B98C
		private static bool IsBuiltInGenericDictionary(Type type)
		{
			if (type == null || !type.IsGenericType)
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(Dictionary<, >) || genericTypeDefinition == typeof(SortedDictionary<, >) || genericTypeDefinition == typeof(SortedList<, >) || genericTypeDefinition == typeof(ConcurrentDictionary<, >);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x0001CBFC File Offset: 0x0001B9FC
		private void Logic_BeginInit(ObjectWriterContext ctx)
		{
			object currentInstance = ctx.CurrentInstance;
			XamlType currentType = ctx.CurrentType;
			this.Runtime.InitializationGuard(currentType, currentInstance, true);
			if (ctx.BaseUri != null)
			{
				this.Runtime.SetUriBase(currentType, currentInstance, ctx.BaseUri);
			}
			if (currentInstance == ctx.RootInstance)
			{
				this.Logic_SetConnectionId(ctx, 0, currentInstance);
			}
			this.OnAfterBeginInit(currentInstance);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x0001CC60 File Offset: 0x0001BA60
		private void Logic_EndInit(ObjectWriterContext ctx)
		{
			XamlType currentType = ctx.CurrentType;
			object currentInstance = ctx.CurrentInstance;
			this.Runtime.InitializationGuard(currentType, currentInstance, false);
			this.OnAfterEndInit(currentInstance);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x0001CC90 File Offset: 0x0001BA90
		private void Logic_DeferProvideValue(ObjectWriterContext ctx)
		{
			XamlSavedContext savedContext = ctx.GetSavedContext(SavedContextType.ReparseMarkupExtension);
			if (ctx.LiveDepth > 2 && ctx.ParentProperty == XamlLanguage.Key && ctx.GrandParentType.IsDictionary)
			{
				NameFixupToken tokenForUnresolvedChildren = this.GetTokenForUnresolvedChildren(ctx.CurrentInstance, XamlLanguage.Key, savedContext);
				this.Logic_PendKeyFixupToken(ctx, tokenForUnresolvedChildren);
				return;
			}
			this.Logic_AddDependencyForUnresolvedChildren(ctx, savedContext);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0001CCF4 File Offset: 0x0001BAF4
		private void Logic_DuplicatePropertyCheck(ObjectWriterContext ctx, XamlMember property, bool onParent)
		{
			if (!this._skipDuplicatePropertyCheck)
			{
				HashSet<XamlMember> hashSet = onParent ? ctx.ParentAssignedProperties : ctx.CurrentAssignedProperties;
				if (hashSet.Contains(property))
				{
					if (property != XamlLanguage.Space)
					{
						XamlType type = onParent ? ctx.ParentType : ctx.CurrentType;
						throw ctx.WithLineInfo(new XamlDuplicateMemberException(property, type));
					}
				}
				else
				{
					hashSet.Add(property);
				}
			}
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0001CD59 File Offset: 0x0001BB59
		private void Logic_ApplyCurrentPreconstructionPropertyValues(ObjectWriterContext ctx)
		{
			this.Logic_ApplyCurrentPreconstructionPropertyValues(ctx, false);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x0001CD64 File Offset: 0x0001BB64
		private void Logic_ApplyCurrentPreconstructionPropertyValues(ObjectWriterContext ctx, bool skipDirectives)
		{
			if (ctx.CurrentHasPreconstructionPropertyValuesDictionary)
			{
				Dictionary<XamlMember, object> currentPreconstructionPropertyValues = ctx.CurrentPreconstructionPropertyValues;
				foreach (XamlMember xamlMember in currentPreconstructionPropertyValues.Keys)
				{
					if (!skipDirectives || !xamlMember.IsDirective)
					{
						object obj = currentPreconstructionPropertyValues[xamlMember];
						MarkupExtension markupExtension = obj as MarkupExtension;
						if (markupExtension != null && !xamlMember.IsDirective)
						{
							this.Logic_PushAndPopAProvideValueStackFrame(ctx, xamlMember, markupExtension, true);
						}
						else
						{
							this.Logic_ApplyPropertyValue(ctx, xamlMember, obj, false);
						}
					}
				}
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x0001CE00 File Offset: 0x0001BC00
		private object Logic_PushAndPopAProvideValueStackFrame(ObjectWriterContext ctx, XamlMember prop, MarkupExtension me, bool useIRME)
		{
			XamlMember currentProperty = ctx.CurrentProperty;
			ctx.CurrentProperty = prop;
			ctx.PushScope();
			ctx.CurrentInstance = me;
			object result = null;
			if (useIRME)
			{
				this.Logic_AssignProvidedValue(ctx);
			}
			else
			{
				result = this.Runtime.CallProvideValue(me, ctx.ServiceProviderContext);
			}
			ctx.PopScope();
			ctx.CurrentProperty = currentProperty;
			return result;
		}

		// Token: 0x060000BD RID: 189 RVA: 0x0001CE58 File Offset: 0x0001BC58
		private void Logic_ApplyPropertyValue(ObjectWriterContext ctx, XamlMember prop, object value, bool onParent)
		{
			object obj = onParent ? ctx.ParentInstance : ctx.CurrentInstance;
			if (value is XData)
			{
				XData xdata = value as XData;
				if (prop.Type.IsXData)
				{
					this.Runtime.SetXmlInstance(obj, prop, xdata);
					return;
				}
				value = xdata.Text;
			}
			this.SetValue(obj, prop, value);
			if (prop.IsDirective)
			{
				XamlMember aliasedProperty = (onParent ? ctx.ParentType : ctx.CurrentType).GetAliasedProperty(prop as XamlDirective);
				if (prop != XamlLanguage.Key && aliasedProperty != null)
				{
					this.Logic_DuplicatePropertyCheck(ctx, aliasedProperty, onParent);
					object value2 = this.Logic_CreateFromValue(ctx, aliasedProperty.TypeConverter, value, aliasedProperty, aliasedProperty.Name);
					this.SetValue(obj, aliasedProperty, value2);
				}
				if (prop == XamlLanguage.Name)
				{
					if (obj == ctx.CurrentInstance)
					{
						this.Logic_RegisterName_OnCurrent(ctx, (string)value);
						return;
					}
					this.Logic_RegisterName_OnParent(ctx, (string)value);
					return;
				}
				else
				{
					if (prop == XamlLanguage.ConnectionId)
					{
						this.Logic_SetConnectionId(ctx, (int)value, obj);
						return;
					}
					if (prop == XamlLanguage.Base)
					{
						this.Logic_CheckBaseUri(ctx, (string)value);
						ctx.BaseUri = new Uri((string)value);
						if (ctx.ParentInstance != null)
						{
							this.Runtime.SetUriBase(ctx.ParentType, ctx.ParentInstance, ctx.BaseUri);
						}
					}
				}
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x0001CFBA File Offset: 0x0001BDBA
		private void Logic_CheckBaseUri(ObjectWriterContext ctx, string value)
		{
			if (ctx.BaseUri != null || ctx.Depth > 2)
			{
				throw new XamlObjectWriterException(SR.Get("CannotSetBaseUri"));
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x0001CFE3 File Offset: 0x0001BDE3
		private void Logic_AssignProvidedValue(ObjectWriterContext ctx)
		{
			if (!this.Logic_ProvideValue(ctx) && ctx.ParentProperty != null)
			{
				this.Logic_DoAssignmentToParentProperty(ctx);
			}
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x0001D004 File Offset: 0x0001BE04
		private bool Logic_ProvideValue(ObjectWriterContext ctx)
		{
			MarkupExtension markupExtension = (MarkupExtension)ctx.CurrentInstance;
			object parentInstance = ctx.ParentInstance;
			XamlMember parentProperty = ctx.ParentProperty;
			if (parentProperty != null && !parentProperty.IsUnknown)
			{
				XamlType xamlType;
				if (parentProperty.IsAttachable)
				{
					xamlType = parentProperty.DeclaringType;
				}
				else
				{
					xamlType = ctx.ParentType;
				}
				if (xamlType != null && xamlType.SetMarkupExtensionHandler != null)
				{
					XamlSetMarkupExtensionEventArgs xamlSetMarkupExtensionEventArgs = new XamlSetMarkupExtensionEventArgs(parentProperty, markupExtension, ctx.ServiceProviderContext, parentInstance);
					xamlSetMarkupExtensionEventArgs.CurrentType = xamlType;
					xamlType.SetMarkupExtensionHandler(parentInstance, xamlSetMarkupExtensionEventArgs);
					if (xamlSetMarkupExtensionEventArgs.Handled)
					{
						return true;
					}
				}
			}
			object obj = markupExtension;
			if (ctx.LiveDepth != 1 || !this._skipProvideValueOnRoot)
			{
				obj = this.Runtime.CallProvideValue(markupExtension, ctx.ServiceProviderContext);
			}
			if (ctx.ParentProperty != null)
			{
				if (obj != null)
				{
					if (!(obj is NameFixupToken))
					{
						ctx.CurrentType = this.GetXamlType(obj.GetType());
					}
				}
				else if (ctx.ParentProperty == XamlLanguage.Items)
				{
					ctx.CurrentType = ctx.ParentType.ItemType;
				}
				else
				{
					ctx.CurrentType = ctx.ParentProperty.Type;
				}
				ctx.CurrentInstance = obj;
			}
			else
			{
				ctx.CurrentInstance = obj;
			}
			return false;
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x0001D139 File Offset: 0x0001BF39
		private void Logic_PendCurrentFixupToken_SetValue(ObjectWriterContext ctx, NameFixupToken token)
		{
			token.LineNumber = ctx.LineNumber;
			token.LinePosition = ctx.LinePosition;
			token.Runtime = this.Runtime;
			this.NameFixupGraph.AddDependency(token);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x0001D16C File Offset: 0x0001BF6C
		private void Logic_CheckAssignmentToParentStart(ObjectWriterContext ctx)
		{
			bool flag = ctx.ParentProperty == XamlLanguage.Items && ctx.ParentType.IsDictionary;
			if (ctx.CurrentType.IsUsableDuringInitialization && !flag)
			{
				ctx.CurrentWasAssignedAtCreation = true;
				this.Logic_DoAssignmentToParentProperty(ctx);
				return;
			}
			ctx.CurrentWasAssignedAtCreation = false;
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0001D1C0 File Offset: 0x0001BFC0
		private void Logic_DoAssignmentToParentCollection(ObjectWriterContext ctx)
		{
			object parentCollection = ctx.ParentCollection;
			XamlType parentType = ctx.ParentType;
			XamlType xamlType = ctx.CurrentType;
			object obj = ctx.CurrentInstance;
			if (!parentType.IsDictionary)
			{
				if (!this.Logic_PendAssignmentToParentCollection(ctx, null, false))
				{
					MarkupExtension markupExtension = obj as MarkupExtension;
					if (markupExtension != null && !this.Logic_WillParentCollectionAdd(ctx, obj.GetType(), true))
					{
						obj = this.Runtime.CallProvideValue(markupExtension, ctx.ServiceProviderContext);
					}
					this.Runtime.Add(parentCollection, parentType, obj, xamlType);
					return;
				}
			}
			else
			{
				if (xamlType == null)
				{
					xamlType = ((obj == null) ? parentType.ItemType : this.GetXamlType(obj.GetType()));
				}
				object key = ctx.CurrentKey;
				bool currentIsKeySet = ctx.CurrentIsKeySet;
				if (!this.Logic_PendAssignmentToParentCollection(ctx, key, currentIsKeySet))
				{
					if (!currentIsKeySet)
					{
						key = this.GetKeyFromInstance(obj, xamlType, this);
					}
					this.Logic_AddToParentDictionary(ctx, key, obj);
				}
			}
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x0001D298 File Offset: 0x0001C098
		private bool Logic_WillParentCollectionAdd(ObjectWriterContext ctx, Type type, bool excludeObjectType)
		{
			XamlType itemType = ctx.ParentType.ItemType;
			return (!excludeObjectType || !(itemType == XamlLanguage.Object)) && itemType.UnderlyingType.IsAssignableFrom(type);
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x0001D2D4 File Offset: 0x0001C0D4
		private void Logic_AddToParentDictionary(ObjectWriterContext ctx, object key, object value)
		{
			if (ctx.CurrentKeyIsUnconverted && !ctx.ParentShouldNotConvertChildKeys)
			{
				if (!ctx.ParentShouldConvertChildKeys)
				{
					try
					{
						this.Runtime.AddToDictionary(ctx.ParentCollection, ctx.ParentType, value, ctx.CurrentType, key);
						ctx.ParentShouldNotConvertChildKeys = true;
						return;
					}
					catch (XamlObjectWriterException ex)
					{
						if (!(ex.InnerException is ArgumentException) && !(ex.InnerException is InvalidCastException))
						{
							throw;
						}
						Debugger.IsLogging();
					}
					ctx.ParentShouldConvertChildKeys = true;
				}
				ctx.CurrentProperty = XamlLanguage.Key;
				ctx.PushScope();
				ctx.CurrentInstance = key;
				this.Logic_CreatePropertyValueFromValue(ctx);
				key = ctx.CurrentInstance;
				ctx.PopScope();
				ctx.CurrentProperty = null;
			}
			this.Runtime.AddToDictionary(ctx.ParentCollection, ctx.ParentType, value, ctx.CurrentType, key);
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0001D3BC File Offset: 0x0001C1BC
		private bool Logic_PendAssignmentToParentCollection(ObjectWriterContext ctx, object key, bool keyIsSet)
		{
			object parentCollection = ctx.ParentCollection;
			object currentInstance = ctx.CurrentInstance;
			NameFixupToken nameFixupToken = key as NameFixupToken;
			NameFixupToken nameFixupToken2 = currentInstance as NameFixupToken;
			List<XamlObjectWriter.PendingCollectionAdd> list = null;
			if (this._pendingCollectionAdds != null)
			{
				this.PendingCollectionAdds.TryGetValue(parentCollection, out list);
			}
			if (list == null && (nameFixupToken != null || nameFixupToken2 != null || this.HasUnresolvedChildren(key) || this.HasUnresolvedChildren(currentInstance)))
			{
				list = new List<XamlObjectWriter.PendingCollectionAdd>();
				this.PendingCollectionAdds.Add(parentCollection, list);
			}
			if (nameFixupToken != null)
			{
				nameFixupToken.Target.KeyHolder = null;
				nameFixupToken.Target.TemporaryCollectionIndex = list.Count;
			}
			if (nameFixupToken2 != null)
			{
				this.Logic_PendCurrentFixupToken_SetValue(ctx, nameFixupToken2);
				nameFixupToken2.Target.TemporaryCollectionIndex = list.Count;
			}
			if (list != null)
			{
				XamlObjectWriter.PendingCollectionAdd pendingCollectionAdd = new XamlObjectWriter.PendingCollectionAdd
				{
					Key = key,
					KeyIsSet = keyIsSet,
					KeyIsUnconverted = ctx.CurrentKeyIsUnconverted,
					Item = currentInstance,
					ItemType = ctx.CurrentType,
					LineNumber = ctx.LineNumber,
					LinePosition = ctx.LinePosition
				};
				list.Add(pendingCollectionAdd);
				if (pendingCollectionAdd.KeyIsUnconverted && !this.PendingKeyConversionContexts.ContainsKey(parentCollection))
				{
					XamlSavedContext savedContext = ctx.GetSavedContext(SavedContextType.ReparseMarkupExtension);
					this.PendingKeyConversionContexts.Add(parentCollection, new ObjectWriterContext(savedContext, null, null, this.Runtime));
				}
				return true;
			}
			return false;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0001D508 File Offset: 0x0001C308
		private void Logic_DoAssignmentToParentProperty(ObjectWriterContext ctx)
		{
			XamlMember parentProperty = ctx.ParentProperty;
			object currentInstance = ctx.CurrentInstance;
			XamlType type = parentProperty.Type;
			if (parentProperty.IsDirective && (type.IsCollection || type.IsDictionary))
			{
				if (currentInstance is NameFixupToken && parentProperty != XamlLanguage.Items)
				{
					NameFixupToken nameFixupToken = currentInstance as NameFixupToken;
					string text = string.Join(",", nameFixupToken.NeededNames.ToArray());
					string message = SR.Get("ForwardRefDirectives", new object[]
					{
						text
					});
					throw ctx.WithLineInfo(new XamlObjectWriterException(message));
				}
				if (parentProperty == XamlLanguage.PositionalParameters)
				{
					ctx.CurrentType = XamlLanguage.PositionalParameterDescriptor;
					ctx.CurrentInstance = new PositionalParameterDescriptor(currentInstance, false);
				}
				this.Logic_DoAssignmentToParentCollection(ctx);
				return;
			}
			else if (ctx.ParentInstance != null)
			{
				if (ctx.ParentIsPropertyValueSet)
				{
					throw ctx.WithLineInfo(new XamlDuplicateMemberException(ctx.ParentProperty, ctx.ParentType));
				}
				ctx.ParentIsPropertyValueSet = true;
				if (!(currentInstance is NameFixupToken))
				{
					XamlType parentType = ctx.ParentType;
					if (!ctx.CurrentIsObjectFromMember)
					{
						this.Logic_ApplyPropertyValue(ctx, parentProperty, currentInstance, true);
						if (parentProperty == parentType.GetAliasedProperty(XamlLanguage.Name))
						{
							this.Logic_RegisterName_OnParent(ctx, (string)currentInstance);
						}
						if (parentProperty == XamlLanguage.Key)
						{
							ctx.ParentKey = currentInstance;
							return;
						}
					}
					return;
				}
				NameFixupToken nameFixupToken2 = (NameFixupToken)currentInstance;
				if (!parentProperty.IsDirective)
				{
					this.Logic_PendCurrentFixupToken_SetValue(ctx, nameFixupToken2);
					return;
				}
				if (parentProperty != XamlLanguage.Key)
				{
					string text2 = string.Join(",", nameFixupToken2.NeededNames.ToArray());
					string message2 = SR.Get("ForwardRefDirectives", new object[]
					{
						text2
					});
					throw ctx.WithLineInfo(new XamlObjectWriterException(message2));
				}
				this.Logic_PendKeyFixupToken(ctx, nameFixupToken2);
				return;
			}
			else
			{
				if (!parentProperty.IsDirective)
				{
					throw new XamlInternalException(SR.Get("BadStateObjectWriter"));
				}
				if (parentProperty == XamlLanguage.Base)
				{
					this.Logic_CheckBaseUri(ctx, (string)currentInstance);
					ctx.BaseUri = new Uri((string)currentInstance);
					return;
				}
				if (currentInstance is NameFixupToken)
				{
					if (parentProperty != XamlLanguage.Key)
					{
						NameFixupToken nameFixupToken3 = (NameFixupToken)currentInstance;
						string text3 = string.Join(",", nameFixupToken3.NeededNames.ToArray());
						string message3 = SR.Get("ForwardRefDirectives", new object[]
						{
							text3
						});
						throw ctx.WithLineInfo(new XamlObjectWriterException(message3));
					}
					this.Logic_PendKeyFixupToken(ctx, (NameFixupToken)currentInstance);
					return;
				}
				else
				{
					if (parentProperty == XamlLanguage.Key)
					{
						ctx.ParentKey = currentInstance;
						return;
					}
					ctx.ParentPreconstructionPropertyValues.Add(parentProperty, currentInstance);
					return;
				}
			}
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x0001D7A0 File Offset: 0x0001C5A0
		private void Logic_PendKeyFixupToken(ObjectWriterContext ctx, NameFixupToken token)
		{
			token.Target.Instance = ctx.GrandParentInstance;
			token.Target.InstanceType = ctx.GrandParentType;
			token.Target.InstanceWasGotten = ctx.GrandParentIsObjectFromMember;
			FixupTargetKeyHolder fixupTargetKeyHolder = new FixupTargetKeyHolder(token);
			token.Target.KeyHolder = fixupTargetKeyHolder;
			ctx.ParentKey = fixupTargetKeyHolder;
			if (token.Target.Instance != null)
			{
				this.Logic_PendCurrentFixupToken_SetValue(ctx, token);
			}
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0001D810 File Offset: 0x0001C610
		private void Logic_RegisterName_OnCurrent(ObjectWriterContext ctx, string name)
		{
			bool isRoot = ctx.LiveDepth == 1;
			this.RegisterName(ctx, name, ctx.CurrentInstance, ctx.CurrentType, ctx.CurrentNameScope, ctx.ParentNameScope, isRoot);
			ctx.CurrentInstanceRegisteredName = name;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x0001D84F File Offset: 0x0001C64F
		private void Logic_RegisterName_OnParent(ObjectWriterContext ctx, string name)
		{
			this.RegisterName(ctx, name, ctx.ParentInstance, ctx.ParentType, ctx.ParentNameScope, ctx.GrandParentNameScope, false);
			ctx.ParentInstanceRegisteredName = name;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x0001D87C File Offset: 0x0001C67C
		private void RegisterName(ObjectWriterContext ctx, string name, object inst, XamlType xamlType, INameScope nameScope, INameScope parentNameScope, bool isRoot)
		{
			INameScope nameScope2 = nameScope;
			NameScopeDictionary nameScopeDictionary = nameScope as NameScopeDictionary;
			if (nameScopeDictionary != null)
			{
				nameScope2 = nameScopeDictionary.UnderlyingNameScope;
			}
			if (nameScope2 == inst && !isRoot)
			{
				nameScope = parentNameScope;
			}
			if (!(inst is NameFixupToken))
			{
				try
				{
					nameScope.RegisterName(name, inst);
				}
				catch (Exception ex)
				{
					if (CriticalExceptions.IsCriticalException(ex))
					{
						throw;
					}
					throw ctx.WithLineInfo(new XamlObjectWriterException(SR.Get("NameScopeException", new object[]
					{
						ex.Message
					}), ex));
				}
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x0001D900 File Offset: 0x0001C700
		private void Logic_SetConnectionId(ObjectWriterContext ctx, int connectionId, object instance)
		{
			object rootInstance = ctx.RootInstance;
			this.Runtime.SetConnectionId(rootInstance, connectionId, instance);
		}

		// Token: 0x060000CD RID: 205 RVA: 0x0001D922 File Offset: 0x0001C722
		private void SetValue(object inst, XamlMember property, object value)
		{
			if (!property.IsDirective && this.OnSetValue(inst, property, value))
			{
				return;
			}
			this.Runtime.SetValue(inst, property, value);
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0001D948 File Offset: 0x0001C748
		private void Logic_ValidateXClass(ObjectWriterContext ctx, object value)
		{
			if (ctx.Depth > 1)
			{
				throw ctx.WithLineInfo(new XamlObjectWriterException(SR.Get("DirectiveNotAtRoot", new object[]
				{
					XamlLanguage.Class
				})));
			}
			string text = value as string;
			if (text == null)
			{
				throw ctx.WithLineInfo(new XamlObjectWriterException(SR.Get("DirectiveMustBeString", new object[]
				{
					XamlLanguage.Class
				})));
			}
			object currentInstance = ctx.CurrentInstance;
			Type type = (currentInstance != null) ? currentInstance.GetType() : ctx.CurrentType.UnderlyingType;
			if (type.FullName != text)
			{
				string rootNamespace = this.SchemaContext.GetRootNamespace(type.Assembly);
				if (!string.IsNullOrEmpty(rootNamespace))
				{
					text = rootNamespace + "." + text;
				}
				if (type.FullName != text)
				{
					throw ctx.WithLineInfo(new XamlObjectWriterException(SR.Get("XClassMustMatchRootInstance", new object[]
					{
						text,
						type.FullName
					})));
				}
			}
		}

		// Token: 0x060000CF RID: 207 RVA: 0x0001DA3C File Offset: 0x0001C83C
		private void Logic_AddDependencyForUnresolvedChildren(ObjectWriterContext ctx, XamlSavedContext deferredMarkupExtensionContext)
		{
			object currentInstance = ctx.CurrentInstance;
			XamlMember parentProperty = ctx.ParentProperty;
			if (parentProperty != null && parentProperty.IsDirective && ctx.ParentInstance == null && parentProperty != XamlLanguage.Key)
			{
				List<string> list = new List<string>();
				this._nameFixupGraph.GetDependentNames(currentInstance, list);
				string text = string.Join(", ", list.ToArray());
				throw ctx.WithLineInfo(new XamlObjectWriterException(SR.Get("TransitiveForwardRefDirectives", new object[]
				{
					currentInstance.GetType(),
					parentProperty,
					text
				})));
			}
			NameFixupToken tokenForUnresolvedChildren = this.GetTokenForUnresolvedChildren(currentInstance, parentProperty, deferredMarkupExtensionContext);
			tokenForUnresolvedChildren.Target.Instance = ctx.ParentInstance;
			tokenForUnresolvedChildren.Target.InstanceType = ctx.ParentType;
			tokenForUnresolvedChildren.Target.InstanceWasGotten = ctx.ParentIsObjectFromMember;
			this.Logic_PendCurrentFixupToken_SetValue(ctx, tokenForUnresolvedChildren);
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x0001DB18 File Offset: 0x0001C918
		private NameFixupToken GetTokenForUnresolvedChildren(object childThatHasUnresolvedChildren, XamlMember property, XamlSavedContext deferredMarkupExtensionContext)
		{
			NameFixupToken nameFixupToken = new NameFixupToken();
			if (deferredMarkupExtensionContext != null)
			{
				nameFixupToken.FixupType = FixupType.MarkupExtensionFirstRun;
				nameFixupToken.SavedContext = deferredMarkupExtensionContext;
			}
			else
			{
				nameFixupToken.FixupType = FixupType.UnresolvedChildren;
			}
			nameFixupToken.ReferencedObject = childThatHasUnresolvedChildren;
			nameFixupToken.Target.Property = property;
			return nameFixupToken;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0001DB5C File Offset: 0x0001C95C
		private void CompleteNameReferences()
		{
			if (this._nameFixupGraph == null)
			{
				return;
			}
			List<NameFixupToken> list = null;
			foreach (NameFixupToken nameFixupToken in this._nameFixupGraph.GetRemainingSimpleFixups())
			{
				object obj = nameFixupToken.ResolveName(nameFixupToken.NeededNames[0]);
				if (obj == null)
				{
					if (list == null)
					{
						list = new List<NameFixupToken>();
					}
					list.Add(nameFixupToken);
				}
				else if (list == null)
				{
					nameFixupToken.ReferencedObject = obj;
					nameFixupToken.NeededNames.RemoveAt(0);
					this.ProcessNameFixup(nameFixupToken, true);
					this._nameFixupGraph.AddEndOfParseDependency(nameFixupToken.ReferencedObject, nameFixupToken.Target);
				}
			}
			if (list != null)
			{
				this.ThrowUnresolvedRefs(list);
			}
			foreach (NameFixupToken nameFixupToken2 in this._nameFixupGraph.GetRemainingReparses())
			{
				this.ProcessNameFixup(nameFixupToken2, true);
				this._nameFixupGraph.AddEndOfParseDependency(nameFixupToken2.TargetContext.CurrentInstance, nameFixupToken2.Target);
			}
			foreach (NameFixupToken nameFixupToken3 in this._nameFixupGraph.GetRemainingObjectDependencies())
			{
				this.ProcessNameFixup(nameFixupToken3, true);
				if (nameFixupToken3.Target.Instance != null && !this._nameFixupGraph.HasUnresolvedChildren(nameFixupToken3.Target.Instance))
				{
					this.CompleteDeferredInitialization(nameFixupToken3.Target);
				}
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0001DCF4 File Offset: 0x0001CAF4
		private void ThrowUnresolvedRefs(IEnumerable<NameFixupToken> unresolvedRefs)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			foreach (NameFixupToken nameFixupToken in unresolvedRefs)
			{
				if (!flag)
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.Append(SR.Get("UnresolvedForwardReferences", new object[]
				{
					nameFixupToken.NeededNames[0]
				}));
				if (nameFixupToken.LineNumber != 0)
				{
					if (nameFixupToken.LinePosition != 0)
					{
						stringBuilder.Append(SR.Get("LineNumberAndPosition", new object[]
						{
							string.Empty,
							nameFixupToken.LineNumber,
							nameFixupToken.LinePosition
						}));
					}
					stringBuilder.Append(SR.Get("LineNumberOnly", new object[]
					{
						string.Empty,
						nameFixupToken.LineNumber
					}));
				}
				flag = false;
			}
			throw new XamlObjectWriterException(stringBuilder.ToString());
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x0001DDF8 File Offset: 0x0001CBF8
		private void TriggerNameResolution(object instance, string name)
		{
			this._nameFixupGraph.ResolveDependenciesTo(instance, name);
			while (this._nameFixupGraph.HasResolvedTokensPendingProcessing)
			{
				NameFixupToken nextResolvedTokenPendingProcessing = this._nameFixupGraph.GetNextResolvedTokenPendingProcessing();
				this.ProcessNameFixup(nextResolvedTokenPendingProcessing, false);
				if (nextResolvedTokenPendingProcessing.FixupType == FixupType.ObjectInitializationValue && !nextResolvedTokenPendingProcessing.CanAssignDirectly && nextResolvedTokenPendingProcessing.TargetContext.CurrentInstanceRegisteredName != null && !this._context.IsOnTheLiveStack(nextResolvedTokenPendingProcessing.TargetContext.CurrentInstance))
				{
					string currentInstanceRegisteredName = nextResolvedTokenPendingProcessing.TargetContext.CurrentInstanceRegisteredName;
					object currentInstance = nextResolvedTokenPendingProcessing.TargetContext.CurrentInstance;
					this._nameFixupGraph.ResolveDependenciesTo(currentInstance, currentInstanceRegisteredName);
				}
				if (!nextResolvedTokenPendingProcessing.Target.InstanceIsOnTheStack && !this._nameFixupGraph.HasUnresolvedOrPendingChildren(nextResolvedTokenPendingProcessing.Target.Instance))
				{
					this.CompleteDeferredInitialization(nextResolvedTokenPendingProcessing.Target);
					object instance2 = nextResolvedTokenPendingProcessing.Target.Instance;
					string instanceName = nextResolvedTokenPendingProcessing.Target.InstanceName;
					this._nameFixupGraph.ResolveDependenciesTo(instance2, instanceName);
				}
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x0001DEF4 File Offset: 0x0001CCF4
		bool ICheckIfInitialized.IsFullyInitialized(object instance)
		{
			if (instance == null)
			{
				return true;
			}
			if (this._context.LiveDepth > 0)
			{
				return !this._context.IsOnTheLiveStack(instance) && (this._nameFixupGraph == null || !this._nameFixupGraph.HasUnresolvedOrPendingChildren(instance));
			}
			return this._nameFixupGraph == null || !this._nameFixupGraph.WasUninitializedAtEndOfParse(instance);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x0001DF58 File Offset: 0x0001CD58
		private void CompleteDeferredInitialization(FixupTarget target)
		{
			this.ExecutePendingAdds(target.InstanceType, target.Instance);
			if (!target.InstanceWasGotten)
			{
				IAddLineInfo lineInfo = this.Runtime.LineInfo;
				this.Runtime.LineInfo = target;
				try
				{
					this.Runtime.InitializationGuard(target.InstanceType, target.Instance, false);
				}
				finally
				{
					this.Runtime.LineInfo = lineInfo;
				}
				this.OnAfterEndInit(target.Instance);
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0001DFDC File Offset: 0x0001CDDC
		private void ProcessNameFixup(NameFixupToken token, bool nameResolutionIsComplete)
		{
			IAddLineInfo lineInfo = this.Runtime.LineInfo;
			try
			{
				this.Runtime.LineInfo = token;
				if (token.CanAssignDirectly)
				{
					this.ProcessNameFixup_Simple(token);
				}
				else if (token.FixupType != FixupType.UnresolvedChildren)
				{
					this.ProcessNameFixup_Reparse(token, nameResolutionIsComplete);
				}
			}
			finally
			{
				this.Runtime.LineInfo = lineInfo;
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0001E044 File Offset: 0x0001CE44
		private void ProcessNameFixup_Simple(NameFixupToken token)
		{
			object referencedObject = token.ReferencedObject;
			if (token.Target.Property == XamlLanguage.Key)
			{
				this.ProcessNameFixup_UpdatePendingAddKey(token, referencedObject);
				return;
			}
			if (token.Target.Property == XamlLanguage.Items)
			{
				this.ProcessNameFixup_UpdatePendingAddItem(token, referencedObject);
				return;
			}
			this.SetValue(token.Target.Instance, token.Target.Property, referencedObject);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0001E0B8 File Offset: 0x0001CEB8
		private void ProcessNameFixup_Reparse(NameFixupToken token, bool nameResolutionIsComplete)
		{
			ObjectWriterContext targetContext = token.TargetContext;
			targetContext.NameResolutionComplete = nameResolutionIsComplete;
			targetContext.IsInitializedCallback = this;
			switch (token.FixupType)
			{
			case FixupType.MarkupExtensionFirstRun:
				if (this.Logic_ProvideValue(targetContext))
				{
					return;
				}
				break;
			case FixupType.MarkupExtensionRerun:
			{
				object currentInstance = this.Runtime.CallProvideValue((MarkupExtension)targetContext.CurrentInstance, targetContext.ServiceProviderContext);
				targetContext.CurrentInstance = currentInstance;
				break;
			}
			case FixupType.PropertyValue:
			{
				object currentInstance = this.Logic_CreateFromValue(targetContext, targetContext.ParentProperty.TypeConverter, targetContext.CurrentInstance, targetContext.ParentProperty, targetContext.ParentProperty.Name, token);
				token.TargetContext.CurrentInstance = currentInstance;
				break;
			}
			case FixupType.ObjectInitializationValue:
				this.Logic_CreateFromInitializationValue(targetContext);
				if (token.TargetContext.CurrentInstanceRegisteredName != null)
				{
					this.Logic_RegisterName_OnCurrent(token.TargetContext, token.TargetContext.CurrentInstanceRegisteredName);
				}
				break;
			}
			if (token.Target.Property == XamlLanguage.Key)
			{
				this.ProcessNameFixup_UpdatePendingAddKey(token, targetContext.CurrentInstance);
			}
			else if (token.Target.Property == XamlLanguage.Items)
			{
				this.ProcessNameFixup_UpdatePendingAddItem(token, targetContext.CurrentInstance);
			}
			else if (token.Target.Property != null)
			{
				this.Logic_DoAssignmentToParentProperty(targetContext);
			}
			else
			{
				this._lastInstance = targetContext.CurrentInstance;
			}
			NameFixupToken nameFixupToken = targetContext.CurrentInstance as NameFixupToken;
			if (nameFixupToken != null)
			{
				nameFixupToken.Target = token.Target;
				nameFixupToken.LineNumber = token.LineNumber;
				nameFixupToken.LinePosition = token.LinePosition;
				if (token.Target.Property == XamlLanguage.Key || token.Target.Property == XamlLanguage.Items)
				{
					this._nameFixupGraph.AddDependency(nameFixupToken);
				}
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0001E278 File Offset: 0x0001D078
		private void ProcessNameFixup_UpdatePendingAddKey(NameFixupToken token, object key)
		{
			if (token.Target.KeyHolder != null)
			{
				token.Target.KeyHolder.Key = key;
				return;
			}
			if (token.Target.TemporaryCollectionIndex >= 0)
			{
				XamlObjectWriter.PendingCollectionAdd pendingCollectionAdd = this.PendingCollectionAdds[token.Target.Instance][token.Target.TemporaryCollectionIndex];
				pendingCollectionAdd.Key = key;
				pendingCollectionAdd.KeyIsSet = true;
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0001E2E8 File Offset: 0x0001D0E8
		private void ProcessNameFixup_UpdatePendingAddItem(NameFixupToken token, object item)
		{
			XamlObjectWriter.PendingCollectionAdd pendingCollectionAdd = this.PendingCollectionAdds[token.Target.Instance][token.Target.TemporaryCollectionIndex];
			pendingCollectionAdd.Item = item;
			if (!(item is NameFixupToken))
			{
				pendingCollectionAdd.ItemType = ((item != null) ? this.GetXamlType(item.GetType()) : null);
			}
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0001E344 File Offset: 0x0001D144
		private void ExecutePendingAdds(XamlType instanceType, object instance)
		{
			List<XamlObjectWriter.PendingCollectionAdd> list;
			if (this._pendingCollectionAdds != null && this.PendingCollectionAdds.TryGetValue(instance, out list))
			{
				foreach (XamlObjectWriter.PendingCollectionAdd pendingCollectionAdd in list)
				{
					XamlType xamlType = pendingCollectionAdd.ItemType ?? instanceType.ItemType;
					IAddLineInfo lineInfo = this.Runtime.LineInfo;
					this.Runtime.LineInfo = pendingCollectionAdd;
					try
					{
						if (instanceType.IsDictionary)
						{
							if (!pendingCollectionAdd.KeyIsSet)
							{
								pendingCollectionAdd.Key = this.GetKeyFromInstance(pendingCollectionAdd.Item, xamlType, pendingCollectionAdd);
								pendingCollectionAdd.KeyIsSet = true;
							}
							if (pendingCollectionAdd.KeyIsUnconverted)
							{
								ObjectWriterContext objectWriterContext = this.PendingKeyConversionContexts[instance];
								objectWriterContext.PopScope();
								objectWriterContext.PushScope();
								objectWriterContext.CurrentType = xamlType;
								objectWriterContext.CurrentInstance = pendingCollectionAdd.Item;
								objectWriterContext.CurrentKeyIsUnconverted = pendingCollectionAdd.KeyIsUnconverted;
								this.Logic_AddToParentDictionary(objectWriterContext, pendingCollectionAdd.Key, pendingCollectionAdd.Item);
							}
							else
							{
								this.Runtime.AddToDictionary(instance, instanceType, pendingCollectionAdd.Item, xamlType, pendingCollectionAdd.Key);
							}
						}
						else
						{
							this.Runtime.Add(instance, instanceType, pendingCollectionAdd.Item, pendingCollectionAdd.ItemType);
						}
					}
					finally
					{
						this.Runtime.LineInfo = lineInfo;
					}
				}
				this.PendingCollectionAdds.Remove(instance);
				if (this._pendingKeyConversionContexts != null && this._pendingKeyConversionContexts.ContainsKey(instance))
				{
					this._pendingKeyConversionContexts.Remove(instance);
				}
			}
		}

		// Token: 0x04000179 RID: 377
		private object _lastInstance;

		// Token: 0x0400017A RID: 378
		private bool _inDispose;

		// Token: 0x0400017B RID: 379
		private ObjectWriterContext _context;

		// Token: 0x0400017C RID: 380
		private DeferringWriter _deferringWriter;

		// Token: 0x0400017D RID: 381
		private EventHandler<XamlObjectEventArgs> _afterBeginInitHandler;

		// Token: 0x0400017E RID: 382
		private EventHandler<XamlObjectEventArgs> _beforePropertiesHandler;

		// Token: 0x0400017F RID: 383
		private EventHandler<XamlObjectEventArgs> _afterPropertiesHandler;

		// Token: 0x04000180 RID: 384
		private EventHandler<XamlObjectEventArgs> _afterEndInitHandler;

		// Token: 0x04000181 RID: 385
		private EventHandler<XamlSetValueEventArgs> _xamlSetValueHandler;

		// Token: 0x04000182 RID: 386
		private object _rootObjectInstance;

		// Token: 0x04000183 RID: 387
		private bool _skipDuplicatePropertyCheck;

		// Token: 0x04000184 RID: 388
		private NameFixupGraph _nameFixupGraph;

		// Token: 0x04000185 RID: 389
		private Dictionary<object, List<XamlObjectWriter.PendingCollectionAdd>> _pendingCollectionAdds;

		// Token: 0x04000186 RID: 390
		private INameScope _rootNamescope;

		// Token: 0x04000187 RID: 391
		private bool _skipProvideValueOnRoot;

		// Token: 0x04000188 RID: 392
		private bool _nextNodeMustBeEndMember;

		// Token: 0x04000189 RID: 393
		private bool _preferUnconvertedDictionaryKeys;

		// Token: 0x0400018A RID: 394
		private Dictionary<object, ObjectWriterContext> _pendingKeyConversionContexts;

		// Token: 0x020000ED RID: 237
		private class PendingCollectionAdd : IAddLineInfo
		{
			// Token: 0x17000332 RID: 818
			// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x0003D667 File Offset: 0x0003C467
			// (set) Token: 0x06000AFA RID: 2810 RVA: 0x0003D66F File Offset: 0x0003C46F
			public object Key { get; set; }

			// Token: 0x17000333 RID: 819
			// (get) Token: 0x06000AFB RID: 2811 RVA: 0x0003D678 File Offset: 0x0003C478
			// (set) Token: 0x06000AFC RID: 2812 RVA: 0x0003D680 File Offset: 0x0003C480
			public bool KeyIsSet { get; set; }

			// Token: 0x17000334 RID: 820
			// (get) Token: 0x06000AFD RID: 2813 RVA: 0x0003D689 File Offset: 0x0003C489
			// (set) Token: 0x06000AFE RID: 2814 RVA: 0x0003D691 File Offset: 0x0003C491
			public bool KeyIsUnconverted { get; set; }

			// Token: 0x17000335 RID: 821
			// (get) Token: 0x06000AFF RID: 2815 RVA: 0x0003D69A File Offset: 0x0003C49A
			// (set) Token: 0x06000B00 RID: 2816 RVA: 0x0003D6A2 File Offset: 0x0003C4A2
			public object Item { get; set; }

			// Token: 0x17000336 RID: 822
			// (get) Token: 0x06000B01 RID: 2817 RVA: 0x0003D6AB File Offset: 0x0003C4AB
			// (set) Token: 0x06000B02 RID: 2818 RVA: 0x0003D6B3 File Offset: 0x0003C4B3
			public XamlType ItemType { get; set; }

			// Token: 0x17000337 RID: 823
			// (get) Token: 0x06000B03 RID: 2819 RVA: 0x0003D6BC File Offset: 0x0003C4BC
			// (set) Token: 0x06000B04 RID: 2820 RVA: 0x0003D6C4 File Offset: 0x0003C4C4
			public int LineNumber { get; set; }

			// Token: 0x17000338 RID: 824
			// (get) Token: 0x06000B05 RID: 2821 RVA: 0x0003D6CD File Offset: 0x0003C4CD
			// (set) Token: 0x06000B06 RID: 2822 RVA: 0x0003D6D5 File Offset: 0x0003C4D5
			public int LinePosition { get; set; }

			// Token: 0x06000B07 RID: 2823 RVA: 0x0003D6DE File Offset: 0x0003C4DE
			XamlException IAddLineInfo.WithLineInfo(XamlException ex)
			{
				if (this.LineNumber > 0)
				{
					ex.SetLineInfo(this.LineNumber, this.LinePosition);
				}
				return ex;
			}
		}
	}
}
