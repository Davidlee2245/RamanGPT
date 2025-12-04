using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Markup;
using System.Xaml;
using System.Xaml.Schema;
using MS.Internal.Xaml.Runtime;

namespace MS.Internal.Xaml.Context
{
	// Token: 0x020000DF RID: 223
	internal class ObjectWriterContext : XamlContext
	{
		// Token: 0x060009E7 RID: 2535 RVA: 0x0003B30C File Offset: 0x0003A10C
		public ObjectWriterContext(XamlSavedContext savedContext, XamlObjectWriterSettings settings, INameScope rootNameScope, XamlRuntime runtime) : base(savedContext.SchemaContext)
		{
			this._stack = new XamlContextStack<ObjectWriterFrame>(savedContext.Stack, false);
			if (settings != null)
			{
				this._settings = settings.StripDelegates();
			}
			this._runtime = runtime;
			this.BaseUri = savedContext.BaseUri;
			SavedContextType saveContextType = savedContext.SaveContextType;
			if (saveContextType == SavedContextType.Template)
			{
				INameScopeDictionary nameScopeDictionary;
				if (rootNameScope == null)
				{
					nameScopeDictionary = new NameScope();
				}
				else
				{
					nameScopeDictionary = (rootNameScope as INameScopeDictionary);
					if (nameScopeDictionary == null)
					{
						nameScopeDictionary = new NameScopeDictionary(rootNameScope);
					}
				}
				this._stack.PushScope();
				this._savedDepth = this._stack.Depth;
				this._stack.CurrentFrame.NameScopeDictionary = nameScopeDictionary;
				this._stack.PushScope();
				return;
			}
			if (saveContextType - SavedContextType.ReparseValue > 1)
			{
				return;
			}
			this._savedDepth = this._stack.Depth - 1;
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x0003B3D8 File Offset: 0x0003A1D8
		public ObjectWriterContext(XamlSchemaContext schemaContext, XamlObjectWriterSettings settings, INameScope rootNameScope, XamlRuntime runtime) : base(schemaContext)
		{
			this._stack = new XamlContextStack<ObjectWriterFrame>(() => new ObjectWriterFrame());
			INameScopeDictionary nameScopeDictionary;
			if (rootNameScope == null)
			{
				nameScopeDictionary = new NameScope();
			}
			else
			{
				nameScopeDictionary = (rootNameScope as INameScopeDictionary);
				if (nameScopeDictionary == null)
				{
					nameScopeDictionary = new NameScopeDictionary(rootNameScope);
				}
			}
			this._stack.CurrentFrame.NameScopeDictionary = nameScopeDictionary;
			this._stack.PushScope();
			if (settings != null)
			{
				this._settings = settings.StripDelegates();
			}
			this._runtime = runtime;
			this._savedDepth = 0;
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x0003B470 File Offset: 0x0003A270
		// (set) Token: 0x060009EA RID: 2538 RVA: 0x0003B4C0 File Offset: 0x0003A2C0
		public override Assembly LocalAssembly
		{
			get
			{
				Assembly assembly = base.LocalAssembly;
				if (assembly == null && this._settings != null && this._settings.AccessLevel != null)
				{
					assembly = Assembly.Load(this._settings.AccessLevel.AssemblyAccessToAssemblyName);
					base.LocalAssembly = assembly;
				}
				return assembly;
			}
			protected set
			{
				base.LocalAssembly = value;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x0003B4C9 File Offset: 0x0003A2C9
		// (set) Token: 0x060009EC RID: 2540 RVA: 0x0003B4D1 File Offset: 0x0003A2D1
		internal ICheckIfInitialized IsInitializedCallback { get; set; }

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x0003B4DA File Offset: 0x0003A2DA
		// (set) Token: 0x060009EE RID: 2542 RVA: 0x0003B4E2 File Offset: 0x0003A2E2
		internal bool NameResolutionComplete
		{
			get
			{
				return this._nameResolutionComplete;
			}
			set
			{
				this._nameResolutionComplete = value;
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x0003B4EB File Offset: 0x0003A2EB
		internal XamlRuntime Runtime
		{
			get
			{
				return this._runtime;
			}
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0003B4F4 File Offset: 0x0003A2F4
		internal Type ServiceProvider_Resolve(string qName)
		{
			XamlType xamlType = this.ServiceProvider_ResolveXamlType(qName);
			if (xamlType == null || xamlType.UnderlyingType == null)
			{
				XamlTypeName typeName = XamlTypeName.Parse(qName, this._serviceProviderContext);
				xamlType = base.GetXamlType(typeName, true, true);
				throw new XamlParseException(SR.Get("TypeNotFound", new object[]
				{
					xamlType.GetQualifiedName()
				}));
			}
			return xamlType.UnderlyingType;
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x0003B55C File Offset: 0x0003A35C
		internal XamlType ServiceProvider_ResolveXamlType(string qName)
		{
			return base.ResolveXamlType(qName, true);
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x0003B568 File Offset: 0x0003A368
		internal AmbientPropertyValue ServiceProvider_GetFirstAmbientValue(IEnumerable<XamlType> ceilingTypes, XamlMember[] properties)
		{
			List<AmbientPropertyValue> list = this.FindAmbientValues(ceilingTypes, false, null, properties, true);
			if (list.Count != 0)
			{
				return list[0];
			}
			return null;
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x0003B594 File Offset: 0x0003A394
		internal object ServiceProvider_GetFirstAmbientValue(XamlType[] types)
		{
			List<object> list = this.FindAmbientValues(types, true);
			if (list.Count != 0)
			{
				return list[0];
			}
			return null;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0003B5BB File Offset: 0x0003A3BB
		internal IEnumerable<AmbientPropertyValue> ServiceProvider_GetAllAmbientValues(IEnumerable<XamlType> ceilingTypes, XamlMember[] properties)
		{
			return this.FindAmbientValues(ceilingTypes, false, null, properties, false);
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0003B5C8 File Offset: 0x0003A3C8
		internal IEnumerable<object> ServiceProvider_GetAllAmbientValues(XamlType[] types)
		{
			return this.FindAmbientValues(types, false);
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x0003B5D2 File Offset: 0x0003A3D2
		internal IEnumerable<AmbientPropertyValue> ServiceProvider_GetAllAmbientValues(IEnumerable<XamlType> ceilingTypes, bool searchLiveStackOnly, IEnumerable<XamlType> types, XamlMember[] properties)
		{
			return this.FindAmbientValues(ceilingTypes, searchLiveStackOnly, types, properties, false);
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0003B5E0 File Offset: 0x0003A3E0
		private static void CheckAmbient(XamlMember xamlMember)
		{
			if (!xamlMember.IsAmbient)
			{
				throw new ArgumentException(SR.Get("NotAmbientProperty", new object[]
				{
					xamlMember.DeclaringType.Name,
					xamlMember.Name
				}), "xamlMember");
			}
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x0003B61C File Offset: 0x0003A41C
		private static void CheckAmbient(XamlType xamlType)
		{
			if (!xamlType.IsAmbient)
			{
				throw new ArgumentException(SR.Get("NotAmbientType", new object[]
				{
					xamlType.Name
				}), "xamlType");
			}
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0003B64A File Offset: 0x0003A44A
		internal XamlObjectWriterSettings ServiceProvider_GetSettings()
		{
			if (this._settings == null)
			{
				this._settings = new XamlObjectWriterSettings();
			}
			return this._settings;
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0003B665 File Offset: 0x0003A465
		public override void AddNamespacePrefix(string prefix, string xamlNS)
		{
			this._stack.CurrentFrame.AddNamespace(prefix, xamlNS);
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0003B67C File Offset: 0x0003A47C
		public override string FindNamespaceByPrefix(string prefix)
		{
			ObjectWriterFrame objectWriterFrame = this._stack.CurrentFrame;
			while (objectWriterFrame.Depth > 0)
			{
				string result;
				if (objectWriterFrame.TryGetNamespaceByPrefix(prefix, out result))
				{
					return result;
				}
				objectWriterFrame = (ObjectWriterFrame)objectWriterFrame.Previous;
			}
			return null;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0003B6BA File Offset: 0x0003A4BA
		public override IEnumerable<NamespaceDeclaration> GetNamespacePrefixes()
		{
			ObjectWriterFrame frame = this._stack.CurrentFrame;
			Dictionary<string, string> keys = new Dictionary<string, string>();
			while (frame.Depth > 0)
			{
				if (frame._namespaces != null)
				{
					foreach (NamespaceDeclaration namespaceDeclaration in frame.GetNamespacePrefixes())
					{
						if (!keys.ContainsKey(namespaceDeclaration.Prefix))
						{
							keys.Add(namespaceDeclaration.Prefix, null);
							yield return namespaceDeclaration;
						}
					}
					IEnumerator<NamespaceDeclaration> enumerator = null;
				}
				frame = (ObjectWriterFrame)frame.Previous;
			}
			yield break;
			yield break;
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x0003B6CA File Offset: 0x0003A4CA
		public XamlException WithLineInfo(XamlException ex)
		{
			ex.SetLineInfo(this.LineNumber, this.LinePosition);
			return ex;
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060009FE RID: 2558 RVA: 0x0003B6DF File Offset: 0x0003A4DF
		internal ServiceProviderContext ServiceProviderContext
		{
			get
			{
				if (this._serviceProviderContext == null)
				{
					this._serviceProviderContext = new ServiceProviderContext(this);
				}
				return this._serviceProviderContext;
			}
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0003B6FC File Offset: 0x0003A4FC
		internal XamlType GetDestinationType()
		{
			ObjectWriterFrame objectWriterFrame = this._stack.CurrentFrame;
			if (objectWriterFrame == null)
			{
				return null;
			}
			if (objectWriterFrame.Instance != null && objectWriterFrame.XamlType == null)
			{
				objectWriterFrame = (objectWriterFrame.Previous as ObjectWriterFrame);
			}
			if (objectWriterFrame.Member == XamlLanguage.Initialization)
			{
				return objectWriterFrame.XamlType;
			}
			return objectWriterFrame.Member.Type;
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x0003B760 File Offset: 0x0003A560
		private List<AmbientPropertyValue> FindAmbientValues(IEnumerable<XamlType> ceilingTypesEnumerable, bool searchLiveStackOnly, IEnumerable<XamlType> types, XamlMember[] properties, bool stopAfterFirst)
		{
			ArrayHelper.ForAll<XamlMember>(properties, new Action<XamlMember>(ObjectWriterContext.CheckAmbient));
			List<XamlType> list = ArrayHelper.ToList<XamlType>(ceilingTypesEnumerable);
			List<AmbientPropertyValue> list2 = new List<AmbientPropertyValue>();
			ObjectWriterFrame objectWriterFrame = this._stack.PreviousFrame;
			ObjectWriterFrame objectWriterFrame2 = this._stack.CurrentFrame;
			while (objectWriterFrame.Depth >= 1 && (!searchLiveStackOnly || objectWriterFrame.Depth > this.SavedDepth))
			{
				object instance = objectWriterFrame.Instance;
				if (types != null)
				{
					foreach (XamlType xamlType in types)
					{
						if (objectWriterFrame.XamlType != null && objectWriterFrame.XamlType.CanAssignTo(xamlType) && instance != null)
						{
							AmbientPropertyValue item = new AmbientPropertyValue(null, instance);
							list2.Add(item);
						}
					}
				}
				if (properties != null)
				{
					foreach (XamlMember xamlMember in properties)
					{
						bool flag = false;
						object value = null;
						if (objectWriterFrame.XamlType != null && objectWriterFrame.XamlType.CanAssignTo(xamlMember.DeclaringType))
						{
							if (instance != null)
							{
								if (xamlMember == objectWriterFrame.Member && objectWriterFrame2.Instance != null && objectWriterFrame2.XamlType != null && !objectWriterFrame2.XamlType.IsUsableDuringInitialization)
								{
									if (!(objectWriterFrame2.Instance is MarkupExtension))
									{
										flag = true;
										value = objectWriterFrame2.Instance;
									}
								}
								else
								{
									IQueryAmbient queryAmbient = instance as IQueryAmbient;
									if (queryAmbient == null || queryAmbient.IsAmbientPropertyAvailable(xamlMember.Name))
									{
										flag = true;
										value = this._runtime.GetValue(instance, xamlMember);
									}
								}
							}
							if (flag)
							{
								AmbientPropertyValue item2 = new AmbientPropertyValue(xamlMember, value);
								list2.Add(item2);
							}
						}
					}
				}
				if ((stopAfterFirst && list2.Count > 0) || (list != null && list.Contains(objectWriterFrame.XamlType)))
				{
					break;
				}
				objectWriterFrame2 = objectWriterFrame;
				objectWriterFrame = (ObjectWriterFrame)objectWriterFrame.Previous;
			}
			return list2;
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0003B960 File Offset: 0x0003A760
		private List<object> FindAmbientValues(XamlType[] types, bool stopAfterFirst)
		{
			ArrayHelper.ForAll<XamlType>(types, new Action<XamlType>(ObjectWriterContext.CheckAmbient));
			List<object> list = new List<object>();
			ObjectWriterFrame objectWriterFrame = this._stack.PreviousFrame;
			ObjectWriterFrame currentFrame = this._stack.CurrentFrame;
			while (objectWriterFrame.Depth >= 1)
			{
				foreach (XamlType xamlType in types)
				{
					object instance = objectWriterFrame.Instance;
					if (objectWriterFrame.XamlType != null && objectWriterFrame.XamlType.CanAssignTo(xamlType) && instance != null)
					{
						list.Add(instance);
						if (stopAfterFirst)
						{
							return list;
						}
					}
				}
				objectWriterFrame = (ObjectWriterFrame)objectWriterFrame.Previous;
			}
			return list;
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0003BA00 File Offset: 0x0003A800
		public void PushScope()
		{
			this._stack.PushScope();
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x0003BA10 File Offset: 0x0003A810
		public void LiftScope()
		{
			XamlContextStack<ObjectWriterFrame> stack = this._stack;
			int depth = stack.Depth;
			stack.Depth = depth - 1;
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0003BA34 File Offset: 0x0003A834
		public void UnLiftScope()
		{
			XamlContextStack<ObjectWriterFrame> stack = this._stack;
			int depth = stack.Depth;
			stack.Depth = depth + 1;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0003BA56 File Offset: 0x0003A856
		public void PopScope()
		{
			this._stack.PopScope();
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x06000A06 RID: 2566 RVA: 0x0003BA63 File Offset: 0x0003A863
		public int Depth
		{
			get
			{
				return this._stack.Depth;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x0003BA70 File Offset: 0x0003A870
		public int SavedDepth
		{
			get
			{
				return this._savedDepth;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000A08 RID: 2568 RVA: 0x0003BA78 File Offset: 0x0003A878
		public int LiveDepth
		{
			get
			{
				return this.Depth - this.SavedDepth;
			}
		}

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x0003BA87 File Offset: 0x0003A887
		// (set) Token: 0x06000A0A RID: 2570 RVA: 0x0003BA99 File Offset: 0x0003A899
		public XamlType CurrentType
		{
			get
			{
				return this._stack.CurrentFrame.XamlType;
			}
			set
			{
				this._stack.CurrentFrame.XamlType = value;
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x0003BAAC File Offset: 0x0003A8AC
		public XamlType ParentType
		{
			get
			{
				return this._stack.PreviousFrame.XamlType;
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x0003BABE File Offset: 0x0003A8BE
		public XamlType GrandParentType
		{
			get
			{
				if (this._stack.PreviousPreviousFrame == null)
				{
					return null;
				}
				return this._stack.PreviousPreviousFrame.XamlType;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x0003BADF File Offset: 0x0003A8DF
		// (set) Token: 0x06000A0E RID: 2574 RVA: 0x0003BAF1 File Offset: 0x0003A8F1
		public XamlMember CurrentProperty
		{
			get
			{
				return this._stack.CurrentFrame.Member;
			}
			set
			{
				this._stack.CurrentFrame.Member = value;
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x0003BB04 File Offset: 0x0003A904
		public XamlMember ParentProperty
		{
			get
			{
				return this._stack.PreviousFrame.Member;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x0003BB16 File Offset: 0x0003A916
		public XamlMember GrandParentProperty
		{
			get
			{
				return this._stack.PreviousPreviousFrame.Member;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0003BB28 File Offset: 0x0003A928
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x0003BB3A File Offset: 0x0003A93A
		public object CurrentInstance
		{
			get
			{
				return this._stack.CurrentFrame.Instance;
			}
			set
			{
				this._stack.CurrentFrame.Instance = value;
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0003BB4D File Offset: 0x0003A94D
		public object ParentInstance
		{
			get
			{
				return this._stack.PreviousFrame.Instance;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x0003BB5F File Offset: 0x0003A95F
		public object GrandParentInstance
		{
			get
			{
				if (this._stack.PreviousPreviousFrame == null)
				{
					return null;
				}
				return this._stack.PreviousPreviousFrame.Instance;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0003BB80 File Offset: 0x0003A980
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x0003BB92 File Offset: 0x0003A992
		public object CurrentCollection
		{
			get
			{
				return this._stack.CurrentFrame.Collection;
			}
			set
			{
				this._stack.CurrentFrame.Collection = value;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000A17 RID: 2583 RVA: 0x0003BBA5 File Offset: 0x0003A9A5
		public object ParentCollection
		{
			get
			{
				return this._stack.PreviousFrame.Collection;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000A18 RID: 2584 RVA: 0x0003BBB7 File Offset: 0x0003A9B7
		// (set) Token: 0x06000A19 RID: 2585 RVA: 0x0003BBC9 File Offset: 0x0003A9C9
		public bool CurrentWasAssignedAtCreation
		{
			get
			{
				return this._stack.CurrentFrame.WasAssignedAtCreation;
			}
			set
			{
				this._stack.CurrentFrame.WasAssignedAtCreation = value;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000A1A RID: 2586 RVA: 0x0003BBDC File Offset: 0x0003A9DC
		// (set) Token: 0x06000A1B RID: 2587 RVA: 0x0003BBEE File Offset: 0x0003A9EE
		public bool CurrentIsObjectFromMember
		{
			get
			{
				return this._stack.CurrentFrame.IsObjectFromMember;
			}
			set
			{
				this._stack.CurrentFrame.IsObjectFromMember = value;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000A1C RID: 2588 RVA: 0x0003BC01 File Offset: 0x0003AA01
		public bool ParentIsObjectFromMember
		{
			get
			{
				return this._stack.PreviousFrame.IsObjectFromMember;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000A1D RID: 2589 RVA: 0x0003BC13 File Offset: 0x0003AA13
		public bool GrandParentIsObjectFromMember
		{
			get
			{
				return this._stack.PreviousPreviousFrame != null && this._stack.PreviousPreviousFrame.IsObjectFromMember;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (set) Token: 0x06000A1E RID: 2590 RVA: 0x0003BC34 File Offset: 0x0003AA34
		public bool CurrentIsPropertyValueSet
		{
			set
			{
				this._stack.CurrentFrame.IsPropertyValueSet = value;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000A1F RID: 2591 RVA: 0x0003BC47 File Offset: 0x0003AA47
		// (set) Token: 0x06000A20 RID: 2592 RVA: 0x0003BC59 File Offset: 0x0003AA59
		public bool ParentIsPropertyValueSet
		{
			get
			{
				return this._stack.PreviousFrame.IsPropertyValueSet;
			}
			set
			{
				this._stack.PreviousFrame.IsPropertyValueSet = value;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000A21 RID: 2593 RVA: 0x0003BC6C File Offset: 0x0003AA6C
		// (set) Token: 0x06000A22 RID: 2594 RVA: 0x0003BC7E File Offset: 0x0003AA7E
		public bool CurrentIsTypeConvertedObject
		{
			get
			{
				return this._stack.CurrentFrame.IsTypeConvertedObject;
			}
			set
			{
				this._stack.CurrentFrame.IsTypeConvertedObject = value;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000A23 RID: 2595 RVA: 0x0003BC91 File Offset: 0x0003AA91
		public Dictionary<XamlMember, object> CurrentPreconstructionPropertyValues
		{
			get
			{
				return this._stack.CurrentFrame.PreconstructionPropertyValues;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000A24 RID: 2596 RVA: 0x0003BCA3 File Offset: 0x0003AAA3
		public bool CurrentHasPreconstructionPropertyValuesDictionary
		{
			get
			{
				return this._stack.CurrentFrame.HasPreconstructionPropertyValuesDictionary;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x0003BCB5 File Offset: 0x0003AAB5
		public Dictionary<XamlMember, object> ParentPreconstructionPropertyValues
		{
			get
			{
				return this._stack.PreviousFrame.PreconstructionPropertyValues;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x0003BCC7 File Offset: 0x0003AAC7
		public HashSet<XamlMember> CurrentAssignedProperties
		{
			get
			{
				return this._stack.CurrentFrame.AssignedProperties;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x0003BCD9 File Offset: 0x0003AAD9
		public HashSet<XamlMember> ParentAssignedProperties
		{
			get
			{
				return this._stack.PreviousFrame.AssignedProperties;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x0003BCEB File Offset: 0x0003AAEB
		// (set) Token: 0x06000A29 RID: 2601 RVA: 0x0003BCFD File Offset: 0x0003AAFD
		public string CurrentInstanceRegisteredName
		{
			get
			{
				return this._stack.CurrentFrame.InstanceRegisteredName;
			}
			set
			{
				this._stack.CurrentFrame.InstanceRegisteredName = value;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x0003BD10 File Offset: 0x0003AB10
		// (set) Token: 0x06000A2B RID: 2603 RVA: 0x0003BD22 File Offset: 0x0003AB22
		public string ParentInstanceRegisteredName
		{
			get
			{
				return this._stack.PreviousFrame.InstanceRegisteredName;
			}
			set
			{
				this._stack.PreviousFrame.InstanceRegisteredName = value;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x0003BD35 File Offset: 0x0003AB35
		// (set) Token: 0x06000A2D RID: 2605 RVA: 0x0003BD3D File Offset: 0x0003AB3D
		public Uri BaseUri { get; set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x0003BD46 File Offset: 0x0003AB46
		// (set) Token: 0x06000A2F RID: 2607 RVA: 0x0003BD4E File Offset: 0x0003AB4E
		public int LineNumber { get; set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x0003BD57 File Offset: 0x0003AB57
		// (set) Token: 0x06000A31 RID: 2609 RVA: 0x0003BD5F File Offset: 0x0003AB5F
		public int LinePosition { get; set; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x0003BD68 File Offset: 0x0003AB68
		public Uri SourceBamlUri
		{
			get
			{
				if (this._settings == null)
				{
					return null;
				}
				return this._settings.SourceBamlUri;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x0003BD7F File Offset: 0x0003AB7F
		// (set) Token: 0x06000A34 RID: 2612 RVA: 0x0003BD87 File Offset: 0x0003AB87
		public int LineNumber_StartObject { get; set; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000A35 RID: 2613 RVA: 0x0003BD90 File Offset: 0x0003AB90
		// (set) Token: 0x06000A36 RID: 2614 RVA: 0x0003BD98 File Offset: 0x0003AB98
		public int LinePosition_StartObject { get; set; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000A37 RID: 2615 RVA: 0x0003BDA1 File Offset: 0x0003ABA1
		public INameScopeDictionary CurrentNameScope
		{
			get
			{
				return this.LookupNameScopeDictionary(this._stack.CurrentFrame);
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x0003BDB4 File Offset: 0x0003ABB4
		public INameScopeDictionary ParentNameScope
		{
			get
			{
				return this.LookupNameScopeDictionary(this._stack.PreviousFrame);
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000A39 RID: 2617 RVA: 0x0003BDC7 File Offset: 0x0003ABC7
		public INameScopeDictionary GrandParentNameScope
		{
			get
			{
				return this.LookupNameScopeDictionary(this._stack.PreviousPreviousFrame);
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x0003BDDC File Offset: 0x0003ABDC
		public INameScopeDictionary RootNameScope
		{
			get
			{
				ObjectWriterFrame frame = this._stack.GetFrame(this.SavedDepth + 1);
				return this.LookupNameScopeDictionary(frame);
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000A3B RID: 2619 RVA: 0x0003BE04 File Offset: 0x0003AC04
		// (set) Token: 0x06000A3C RID: 2620 RVA: 0x0003BE16 File Offset: 0x0003AC16
		public object[] CurrentCtorArgs
		{
			get
			{
				return this._stack.CurrentFrame.PositionalCtorArgs;
			}
			set
			{
				this._stack.CurrentFrame.PositionalCtorArgs = value;
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x0003BE29 File Offset: 0x0003AC29
		public object CurrentKey
		{
			get
			{
				return this._stack.CurrentFrame.Key;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x0003BE3B File Offset: 0x0003AC3B
		public bool CurrentIsKeySet
		{
			get
			{
				return this._stack.CurrentFrame.IsKeySet;
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x0003BE4D File Offset: 0x0003AC4D
		// (set) Token: 0x06000A40 RID: 2624 RVA: 0x0003BE5F File Offset: 0x0003AC5F
		public object ParentKey
		{
			get
			{
				return this._stack.PreviousFrame.Key;
			}
			set
			{
				this._stack.PreviousFrame.Key = value;
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x0003BE72 File Offset: 0x0003AC72
		// (set) Token: 0x06000A42 RID: 2626 RVA: 0x0003BE84 File Offset: 0x0003AC84
		public bool CurrentKeyIsUnconverted
		{
			get
			{
				return this._stack.CurrentFrame.KeyIsUnconverted;
			}
			set
			{
				this._stack.CurrentFrame.KeyIsUnconverted = value;
			}
		}

		// Token: 0x170002F2 RID: 754
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x0003BE97 File Offset: 0x0003AC97
		public bool ParentKeyIsUnconverted
		{
			set
			{
				this._stack.PreviousFrame.KeyIsUnconverted = value;
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0003BEAA File Offset: 0x0003ACAA
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x0003BEBC File Offset: 0x0003ACBC
		public bool ParentShouldConvertChildKeys
		{
			get
			{
				return this._stack.PreviousFrame.ShouldConvertChildKeys;
			}
			set
			{
				this._stack.PreviousPreviousFrame.ShouldConvertChildKeys = value;
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x0003BECF File Offset: 0x0003ACCF
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x0003BEBC File Offset: 0x0003ACBC
		public bool GrandParentShouldConvertChildKeys
		{
			get
			{
				return this._stack.PreviousPreviousFrame.ShouldConvertChildKeys;
			}
			set
			{
				this._stack.PreviousPreviousFrame.ShouldConvertChildKeys = value;
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x0003BEE1 File Offset: 0x0003ACE1
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x0003BEF3 File Offset: 0x0003ACF3
		public bool ParentShouldNotConvertChildKeys
		{
			get
			{
				return this._stack.PreviousFrame.ShouldNotConvertChildKeys;
			}
			set
			{
				this._stack.PreviousPreviousFrame.ShouldNotConvertChildKeys = value;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x0003BF06 File Offset: 0x0003AD06
		public bool GrandParentShouldNotConvertChildKeys
		{
			get
			{
				return this._stack.PreviousPreviousFrame.ShouldNotConvertChildKeys;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x0003BF18 File Offset: 0x0003AD18
		public object RootInstance
		{
			get
			{
				if (this._rootInstance == null)
				{
					ObjectWriterFrame topFrame = this.GetTopFrame();
					this._rootInstance = topFrame.Instance;
				}
				return this._rootInstance;
			}
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0003BF48 File Offset: 0x0003AD48
		private ObjectWriterFrame GetTopFrame()
		{
			if (this._stack.Depth == 0)
			{
				return null;
			}
			XamlFrame xamlFrame = this._stack.CurrentFrame;
			while (xamlFrame.Depth > 1)
			{
				xamlFrame = xamlFrame.Previous;
			}
			return (ObjectWriterFrame)xamlFrame;
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0003BF88 File Offset: 0x0003AD88
		private INameScopeDictionary LookupNameScopeDictionary(ObjectWriterFrame frame)
		{
			if (frame.NameScopeDictionary == null)
			{
				if (frame.XamlType != null && frame.XamlType.IsNameScope)
				{
					frame.NameScopeDictionary = ((frame.Instance as INameScopeDictionary) ?? new NameScopeDictionary(frame.Instance as INameScope));
				}
				if (frame.NameScopeDictionary == null)
				{
					if (frame.Depth == 1)
					{
						frame.NameScopeDictionary = this.HuntAroundForARootNameScope(frame);
					}
					else if (frame.Depth > 1)
					{
						if (frame.Depth == this.SavedDepth + 1 && this._settings != null && !this._settings.RegisterNamesOnExternalNamescope)
						{
							frame.NameScopeDictionary = new NameScope();
						}
						else
						{
							ObjectWriterFrame frame2 = (ObjectWriterFrame)frame.Previous;
							frame.NameScopeDictionary = this.LookupNameScopeDictionary(frame2);
						}
					}
				}
			}
			return frame.NameScopeDictionary;
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x0003C05A File Offset: 0x0003AE5A
		public IEnumerable<INameScopeDictionary> StackWalkOfNameScopes
		{
			get
			{
				ObjectWriterFrame frame = this._stack.CurrentFrame;
				INameScopeDictionary previousNameScopeDictionary = null;
				while (frame.Depth > 0)
				{
					INameScopeDictionary nameScopeDictionary = this.LookupNameScopeDictionary(frame);
					if (frame.NameScopeDictionary != previousNameScopeDictionary)
					{
						previousNameScopeDictionary = nameScopeDictionary;
						yield return nameScopeDictionary;
					}
					frame = (ObjectWriterFrame)frame.Previous;
				}
				if (frame.NameScopeDictionary != null && frame.NameScopeDictionary != previousNameScopeDictionary)
				{
					yield return frame.NameScopeDictionary;
				}
				yield break;
			}
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0003C06C File Offset: 0x0003AE6C
		public bool IsOnTheLiveStack(object instance)
		{
			ObjectWriterFrame objectWriterFrame = this._stack.CurrentFrame;
			while (objectWriterFrame.Depth > this.SavedDepth)
			{
				if (instance == objectWriterFrame.Instance)
				{
					return true;
				}
				objectWriterFrame = (ObjectWriterFrame)objectWriterFrame.Previous;
			}
			return false;
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0003C0B0 File Offset: 0x0003AEB0
		private INameScopeDictionary HuntAroundForARootNameScope(ObjectWriterFrame rootFrame)
		{
			object instance = rootFrame.Instance;
			if (instance == null && rootFrame.XamlType.IsNameScope)
			{
				throw new InvalidOperationException(SR.Get("NameScopeOnRootInstance"));
			}
			INameScopeDictionary nameScopeDictionary = instance as INameScopeDictionary;
			if (nameScopeDictionary == null)
			{
				INameScope nameScope = instance as INameScope;
				if (nameScope != null)
				{
					nameScopeDictionary = new NameScopeDictionary(nameScope);
				}
			}
			if (nameScopeDictionary == null)
			{
				XamlType xamlType = rootFrame.XamlType;
				if (xamlType.UnderlyingType != null)
				{
					XamlMember xamlMember = TypeReflector.LookupNameScopeProperty(xamlType);
					if (xamlMember != null)
					{
						INameScope nameScope2 = (INameScope)this._runtime.GetValue(instance, xamlMember, false);
						if (nameScope2 == null)
						{
							nameScopeDictionary = new NameScope();
							this._runtime.SetValue(instance, xamlMember, nameScopeDictionary);
						}
						else
						{
							nameScopeDictionary = (nameScope2 as INameScopeDictionary);
							if (nameScopeDictionary == null)
							{
								nameScopeDictionary = new NameScopeDictionary(nameScope2);
							}
						}
					}
				}
			}
			if (nameScopeDictionary == null && this._settings != null && this._settings.RegisterNamesOnExternalNamescope)
			{
				nameScopeDictionary = ((ObjectWriterFrame)rootFrame.Previous).NameScopeDictionary;
			}
			if (nameScopeDictionary == null)
			{
				nameScopeDictionary = new NameScope();
			}
			rootFrame.NameScopeDictionary = nameScopeDictionary;
			return nameScopeDictionary;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0003C1AC File Offset: 0x0003AFAC
		public XamlSavedContext GetSavedContext(SavedContextType savedContextType)
		{
			ObjectWriterFrame topFrame = this.GetTopFrame();
			if (topFrame.NameScopeDictionary == null)
			{
				topFrame.NameScopeDictionary = this.LookupNameScopeDictionary(topFrame);
			}
			XamlContextStack<ObjectWriterFrame> stack = new XamlContextStack<ObjectWriterFrame>(this._stack, true);
			return new XamlSavedContext(savedContextType, this, stack);
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0003C1EC File Offset: 0x0003AFEC
		public object ResolveName(string name, out bool isFullyInitialized)
		{
			isFullyInitialized = false;
			object result = null;
			foreach (INameScopeDictionary nameScopeDictionary in this.StackWalkOfNameScopes)
			{
				object obj = nameScopeDictionary.FindName(name);
				if (obj != null)
				{
					if (this.IsInitializedCallback != null)
					{
						isFullyInitialized = this.IsInitializedCallback.IsFullyInitialized(obj);
					}
					if ((this.NameResolutionComplete | isFullyInitialized) || this.IsInitializedCallback == null)
					{
						result = obj;
						break;
					}
					break;
				}
			}
			return result;
		}

		// Token: 0x06000A53 RID: 2643 RVA: 0x0003C270 File Offset: 0x0003B070
		public IEnumerable<KeyValuePair<string, object>> GetAllNamesAndValuesInScope()
		{
			List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
			foreach (INameScopeDictionary nameScopeDictionary in this.StackWalkOfNameScopes)
			{
				using (IEnumerator<KeyValuePair<string, object>> enumerator2 = nameScopeDictionary.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						KeyValuePair<string, object> nameValuePair = enumerator2.Current;
						if (!list.Exists((KeyValuePair<string, object> pair) => pair.Key == nameValuePair.Key))
						{
							list.Add(nameValuePair);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0003C318 File Offset: 0x0003B118
		internal void AddNameScopeInitializationCompleteSubscriber(EventHandler handler)
		{
			if (this._nameScopeInitializationCompleteSubscribers == null)
			{
				this._nameScopeInitializationCompleteSubscribers = new List<ObjectWriterContext.NameScopeInitializationCompleteSubscriber>();
			}
			ObjectWriterContext.NameScopeInitializationCompleteSubscriber nameScopeInitializationCompleteSubscriber = new ObjectWriterContext.NameScopeInitializationCompleteSubscriber
			{
				Handler = handler
			};
			nameScopeInitializationCompleteSubscriber.NameScopeDictionaryList.AddRange(this.StackWalkOfNameScopes);
			this._nameScopeInitializationCompleteSubscribers.Add(nameScopeInitializationCompleteSubscriber);
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0003C364 File Offset: 0x0003B164
		internal void RemoveNameScopeInitializationCompleteSubscriber(EventHandler handler)
		{
			ObjectWriterContext.NameScopeInitializationCompleteSubscriber nameScopeInitializationCompleteSubscriber = this._nameScopeInitializationCompleteSubscribers.Find((ObjectWriterContext.NameScopeInitializationCompleteSubscriber o) => o.Handler == handler);
			if (nameScopeInitializationCompleteSubscriber != null)
			{
				this._nameScopeInitializationCompleteSubscribers.Remove(nameScopeInitializationCompleteSubscriber);
			}
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x0003C3A8 File Offset: 0x0003B1A8
		internal void RaiseNameScopeInitializationCompleteEvent()
		{
			if (this._nameScopeInitializationCompleteSubscribers != null)
			{
				EventArgs e = new EventArgs();
				foreach (ObjectWriterContext.NameScopeInitializationCompleteSubscriber nameScopeInitializationCompleteSubscriber in this._nameScopeInitializationCompleteSubscribers)
				{
					ObjectWriterContext.StackWalkNameResolver sender = new ObjectWriterContext.StackWalkNameResolver(nameScopeInitializationCompleteSubscriber.NameScopeDictionaryList);
					nameScopeInitializationCompleteSubscriber.Handler(sender, e);
				}
			}
		}

		// Token: 0x040004C3 RID: 1219
		private XamlContextStack<ObjectWriterFrame> _stack;

		// Token: 0x040004C4 RID: 1220
		private object _rootInstance;

		// Token: 0x040004C5 RID: 1221
		private ServiceProviderContext _serviceProviderContext;

		// Token: 0x040004C6 RID: 1222
		private XamlRuntime _runtime;

		// Token: 0x040004C7 RID: 1223
		private int _savedDepth;

		// Token: 0x040004C8 RID: 1224
		private bool _nameResolutionComplete;

		// Token: 0x040004C9 RID: 1225
		private XamlObjectWriterSettings _settings;

		// Token: 0x040004CA RID: 1226
		private List<ObjectWriterContext.NameScopeInitializationCompleteSubscriber> _nameScopeInitializationCompleteSubscribers;

		// Token: 0x0200015C RID: 348
		internal class NameScopeInitializationCompleteSubscriber
		{
			// Token: 0x170003CD RID: 973
			// (get) Token: 0x06000E59 RID: 3673 RVA: 0x0004A01F File Offset: 0x00048E1F
			// (set) Token: 0x06000E5A RID: 3674 RVA: 0x0004A027 File Offset: 0x00048E27
			public EventHandler Handler { get; set; }

			// Token: 0x170003CE RID: 974
			// (get) Token: 0x06000E5B RID: 3675 RVA: 0x0004A030 File Offset: 0x00048E30
			public List<INameScopeDictionary> NameScopeDictionaryList
			{
				get
				{
					return this._nameScopeDictionaryList;
				}
			}

			// Token: 0x04000687 RID: 1671
			private List<INameScopeDictionary> _nameScopeDictionaryList = new List<INameScopeDictionary>();
		}

		// Token: 0x0200015D RID: 349
		private class StackWalkNameResolver : IXamlNameResolver
		{
			// Token: 0x06000E5D RID: 3677 RVA: 0x0004A04B File Offset: 0x00048E4B
			public StackWalkNameResolver(List<INameScopeDictionary> nameScopeDictionaryList)
			{
				this._nameScopeDictionaryList = nameScopeDictionaryList;
			}

			// Token: 0x170003CF RID: 975
			// (get) Token: 0x06000E5E RID: 3678 RVA: 0x00019ACB File Offset: 0x000188CB
			public bool IsFixupTokenAvailable
			{
				get
				{
					return false;
				}
			}

			// Token: 0x06000E5F RID: 3679 RVA: 0x00020633 File Offset: 0x0001F433
			public object GetFixupToken(IEnumerable<string> name)
			{
				return null;
			}

			// Token: 0x06000E60 RID: 3680 RVA: 0x00020633 File Offset: 0x0001F433
			public object GetFixupToken(IEnumerable<string> name, bool canAssignDirectly)
			{
				return null;
			}

			// Token: 0x14000003 RID: 3
			// (add) Token: 0x06000E61 RID: 3681 RVA: 0x0002A836 File Offset: 0x00029636
			// (remove) Token: 0x06000E62 RID: 3682 RVA: 0x0002A836 File Offset: 0x00029636
			public event EventHandler OnNameScopeInitializationComplete
			{
				add
				{
				}
				remove
				{
				}
			}

			// Token: 0x06000E63 RID: 3683 RVA: 0x0004A05C File Offset: 0x00048E5C
			public object Resolve(string name)
			{
				object result = null;
				foreach (INameScopeDictionary nameScopeDictionary in this._nameScopeDictionaryList)
				{
					object obj = nameScopeDictionary.FindName(name);
					if (obj != null)
					{
						result = obj;
						break;
					}
				}
				return result;
			}

			// Token: 0x06000E64 RID: 3684 RVA: 0x0004A0B8 File Offset: 0x00048EB8
			public object Resolve(string name, out bool isFullyInitialized)
			{
				object obj = this.Resolve(name);
				isFullyInitialized = (obj != null);
				return obj;
			}

			// Token: 0x06000E65 RID: 3685 RVA: 0x0004A0D4 File Offset: 0x00048ED4
			public IEnumerable<KeyValuePair<string, object>> GetAllNamesAndValuesInScope()
			{
				List<KeyValuePair<string, object>> list = new List<KeyValuePair<string, object>>();
				foreach (INameScopeDictionary nameScopeDictionary in this._nameScopeDictionaryList)
				{
					using (IEnumerator<KeyValuePair<string, object>> enumerator2 = nameScopeDictionary.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							KeyValuePair<string, object> nameValuePair = enumerator2.Current;
							if (!list.Exists((KeyValuePair<string, object> pair) => pair.Key == nameValuePair.Key))
							{
								list.Add(nameValuePair);
							}
						}
					}
				}
				return list;
			}

			// Token: 0x04000689 RID: 1673
			private List<INameScopeDictionary> _nameScopeDictionaryList;
		}
	}
}
