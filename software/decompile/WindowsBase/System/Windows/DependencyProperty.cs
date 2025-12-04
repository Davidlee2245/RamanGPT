using System;
using System.Collections;
using System.ComponentModel;
using System.Windows.Markup;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.WindowsBase;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x02000147 RID: 327
	[TypeConverter("System.Windows.Markup.DependencyPropertyConverter, PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	[ValueSerializer(typeof(DependencyPropertyValueSerializer))]
	public sealed class DependencyProperty
	{
		// Token: 0x06000BBF RID: 3007 RVA: 0x0004D4E4 File Offset: 0x0004BAE4
		public static DependencyProperty Register(string name, Type propertyType, Type ownerType)
		{
			return DependencyProperty.Register(name, propertyType, ownerType, null, null);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0004D4F0 File Offset: 0x0004BAF0
		public static DependencyProperty Register(string name, Type propertyType, Type ownerType, PropertyMetadata typeMetadata)
		{
			return DependencyProperty.Register(name, propertyType, ownerType, typeMetadata, null);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0004D4FC File Offset: 0x0004BAFC
		public static DependencyProperty Register(string name, Type propertyType, Type ownerType, PropertyMetadata typeMetadata, ValidateValueCallback validateValueCallback)
		{
			DependencyProperty.RegisterParameterValidation(name, propertyType, ownerType);
			PropertyMetadata defaultMetadata = null;
			if (typeMetadata != null && typeMetadata.DefaultValueWasSet())
			{
				defaultMetadata = new PropertyMetadata(typeMetadata.DefaultValue);
			}
			DependencyProperty dependencyProperty = DependencyProperty.RegisterCommon(name, propertyType, ownerType, defaultMetadata, validateValueCallback);
			if (typeMetadata != null)
			{
				dependencyProperty.OverrideMetadata(ownerType, typeMetadata);
			}
			return dependencyProperty;
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0004D542 File Offset: 0x0004BB42
		public static DependencyPropertyKey RegisterReadOnly(string name, Type propertyType, Type ownerType, PropertyMetadata typeMetadata)
		{
			return DependencyProperty.RegisterReadOnly(name, propertyType, ownerType, typeMetadata, null);
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0004D550 File Offset: 0x0004BB50
		public static DependencyPropertyKey RegisterReadOnly(string name, Type propertyType, Type ownerType, PropertyMetadata typeMetadata, ValidateValueCallback validateValueCallback)
		{
			DependencyProperty.RegisterParameterValidation(name, propertyType, ownerType);
			PropertyMetadata defaultMetadata;
			if (typeMetadata != null && typeMetadata.DefaultValueWasSet())
			{
				defaultMetadata = new PropertyMetadata(typeMetadata.DefaultValue);
			}
			else
			{
				defaultMetadata = DependencyProperty.AutoGeneratePropertyMetadata(propertyType, validateValueCallback, name, ownerType);
			}
			DependencyPropertyKey dependencyPropertyKey = new DependencyPropertyKey(null);
			DependencyProperty dependencyProperty = DependencyProperty.RegisterCommon(name, propertyType, ownerType, defaultMetadata, validateValueCallback);
			dependencyProperty._readOnlyKey = dependencyPropertyKey;
			dependencyPropertyKey.SetDependencyProperty(dependencyProperty);
			if (typeMetadata == null)
			{
				typeMetadata = DependencyProperty.AutoGeneratePropertyMetadata(propertyType, validateValueCallback, name, ownerType);
			}
			dependencyProperty.OverrideMetadata(ownerType, typeMetadata, dependencyPropertyKey);
			return dependencyPropertyKey;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0004D5C5 File Offset: 0x0004BBC5
		public static DependencyPropertyKey RegisterAttachedReadOnly(string name, Type propertyType, Type ownerType, PropertyMetadata defaultMetadata)
		{
			return DependencyProperty.RegisterAttachedReadOnly(name, propertyType, ownerType, defaultMetadata, null);
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0004D5D4 File Offset: 0x0004BBD4
		public static DependencyPropertyKey RegisterAttachedReadOnly(string name, Type propertyType, Type ownerType, PropertyMetadata defaultMetadata, ValidateValueCallback validateValueCallback)
		{
			DependencyProperty.RegisterParameterValidation(name, propertyType, ownerType);
			if (defaultMetadata == null)
			{
				defaultMetadata = DependencyProperty.AutoGeneratePropertyMetadata(propertyType, validateValueCallback, name, ownerType);
			}
			DependencyPropertyKey dependencyPropertyKey = new DependencyPropertyKey(null);
			DependencyProperty dependencyProperty = DependencyProperty.RegisterCommon(name, propertyType, ownerType, defaultMetadata, validateValueCallback);
			dependencyProperty._readOnlyKey = dependencyPropertyKey;
			dependencyPropertyKey.SetDependencyProperty(dependencyProperty);
			return dependencyPropertyKey;
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0004D61A File Offset: 0x0004BC1A
		public static DependencyProperty RegisterAttached(string name, Type propertyType, Type ownerType)
		{
			return DependencyProperty.RegisterAttached(name, propertyType, ownerType, null, null);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0004D626 File Offset: 0x0004BC26
		public static DependencyProperty RegisterAttached(string name, Type propertyType, Type ownerType, PropertyMetadata defaultMetadata)
		{
			return DependencyProperty.RegisterAttached(name, propertyType, ownerType, defaultMetadata, null);
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0004D632 File Offset: 0x0004BC32
		public static DependencyProperty RegisterAttached(string name, Type propertyType, Type ownerType, PropertyMetadata defaultMetadata, ValidateValueCallback validateValueCallback)
		{
			DependencyProperty.RegisterParameterValidation(name, propertyType, ownerType);
			return DependencyProperty.RegisterCommon(name, propertyType, ownerType, defaultMetadata, validateValueCallback);
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0004D648 File Offset: 0x0004BC48
		private static void RegisterParameterValidation(string name, Type propertyType, Type ownerType)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				throw new ArgumentException(SR.Get("StringEmpty"), "name");
			}
			if (ownerType == null)
			{
				throw new ArgumentNullException("ownerType");
			}
			if (propertyType == null)
			{
				throw new ArgumentNullException("propertyType");
			}
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0004D6A8 File Offset: 0x0004BCA8
		private static DependencyProperty RegisterCommon(string name, Type propertyType, Type ownerType, PropertyMetadata defaultMetadata, ValidateValueCallback validateValueCallback)
		{
			DependencyProperty.FromNameKey key = new DependencyProperty.FromNameKey(name, ownerType);
			object synchronized = DependencyProperty.Synchronized;
			lock (synchronized)
			{
				if (DependencyProperty.PropertyFromName.Contains(key))
				{
					throw new ArgumentException(SR.Get("PropertyAlreadyRegistered", new object[]
					{
						name,
						ownerType.Name
					}));
				}
			}
			if (defaultMetadata == null)
			{
				defaultMetadata = DependencyProperty.AutoGeneratePropertyMetadata(propertyType, validateValueCallback, name, ownerType);
			}
			else
			{
				if (!defaultMetadata.DefaultValueWasSet())
				{
					defaultMetadata.DefaultValue = DependencyProperty.AutoGenerateDefaultValue(propertyType);
				}
				DependencyProperty.ValidateMetadataDefaultValue(defaultMetadata, propertyType, name, validateValueCallback);
			}
			DependencyProperty dependencyProperty = new DependencyProperty(name, propertyType, ownerType, defaultMetadata, validateValueCallback);
			defaultMetadata.Seal(dependencyProperty, null);
			if (defaultMetadata.IsInherited)
			{
				dependencyProperty._packedData |= DependencyProperty.Flags.IsPotentiallyInherited;
			}
			if (defaultMetadata.UsingDefaultValueFactory)
			{
				dependencyProperty._packedData |= DependencyProperty.Flags.IsPotentiallyUsingDefaultValueFactory;
			}
			synchronized = DependencyProperty.Synchronized;
			lock (synchronized)
			{
				DependencyProperty.PropertyFromName[key] = dependencyProperty;
			}
			if (TraceDependencyProperty.IsEnabled)
			{
				TraceDependencyProperty.TraceActivityItem(TraceDependencyProperty.Register, dependencyProperty, dependencyProperty.OwnerType);
			}
			return dependencyProperty;
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x0004D7E0 File Offset: 0x0004BDE0
		private static object AutoGenerateDefaultValue(Type propertyType)
		{
			object result = null;
			if (propertyType.IsValueType)
			{
				result = Activator.CreateInstance(propertyType);
			}
			return result;
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x0004D800 File Offset: 0x0004BE00
		private static PropertyMetadata AutoGeneratePropertyMetadata(Type propertyType, ValidateValueCallback validateValueCallback, string name, Type ownerType)
		{
			object obj = DependencyProperty.AutoGenerateDefaultValue(propertyType);
			if (validateValueCallback != null && !validateValueCallback(obj))
			{
				throw new ArgumentException(SR.Get("DefaultValueAutoAssignFailed", new object[]
				{
					name,
					ownerType.Name
				}));
			}
			return new PropertyMetadata(obj);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0004D849 File Offset: 0x0004BE49
		private static void ValidateMetadataDefaultValue(PropertyMetadata defaultMetadata, Type propertyType, string propertyName, ValidateValueCallback validateValueCallback)
		{
			if (defaultMetadata.UsingDefaultValueFactory)
			{
				return;
			}
			DependencyProperty.ValidateDefaultValueCommon(defaultMetadata.DefaultValue, propertyType, propertyName, validateValueCallback, true);
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x0004D863 File Offset: 0x0004BE63
		internal void ValidateFactoryDefaultValue(object defaultValue)
		{
			DependencyProperty.ValidateDefaultValueCommon(defaultValue, this.PropertyType, this.Name, this.ValidateValueCallback, false);
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0004D880 File Offset: 0x0004BE80
		private static void ValidateDefaultValueCommon(object defaultValue, Type propertyType, string propertyName, ValidateValueCallback validateValueCallback, bool checkThreadAffinity)
		{
			if (!DependencyProperty.IsValidType(defaultValue, propertyType))
			{
				throw new ArgumentException(SR.Get("DefaultValuePropertyTypeMismatch", new object[]
				{
					propertyName
				}));
			}
			if (defaultValue is Expression)
			{
				throw new ArgumentException(SR.Get("DefaultValueMayNotBeExpression"));
			}
			if (checkThreadAffinity)
			{
				DispatcherObject dispatcherObject = defaultValue as DispatcherObject;
				if (dispatcherObject != null && dispatcherObject.Dispatcher != null)
				{
					ISealable sealable = dispatcherObject as ISealable;
					if (sealable == null || !sealable.CanSeal)
					{
						throw new ArgumentException(SR.Get("DefaultValueMustBeFreeThreaded", new object[]
						{
							propertyName
						}));
					}
					Invariant.Assert(!sealable.IsSealed, "A Sealed ISealable must not have dispatcher affinity");
					sealable.Seal();
					Invariant.Assert(dispatcherObject.Dispatcher == null, "ISealable.Seal() failed after ISealable.CanSeal returned true");
				}
			}
			if (validateValueCallback != null && !validateValueCallback(defaultValue))
			{
				throw new ArgumentException(SR.Get("DefaultValueInvalid", new object[]
				{
					propertyName
				}));
			}
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x0004D960 File Offset: 0x0004BF60
		private void SetupOverrideMetadata(Type forType, PropertyMetadata typeMetadata, out DependencyObjectType dType, out PropertyMetadata baseMetadata)
		{
			if (forType == null)
			{
				throw new ArgumentNullException("forType");
			}
			if (typeMetadata == null)
			{
				throw new ArgumentNullException("typeMetadata");
			}
			if (typeMetadata.Sealed)
			{
				throw new ArgumentException(SR.Get("TypeMetadataAlreadyInUse"));
			}
			if (!typeof(DependencyObject).IsAssignableFrom(forType))
			{
				throw new ArgumentException(SR.Get("TypeMustBeDependencyObjectDerived", new object[]
				{
					forType.Name
				}));
			}
			if (typeMetadata.IsDefaultValueModified)
			{
				DependencyProperty.ValidateMetadataDefaultValue(typeMetadata, this.PropertyType, this.Name, this.ValidateValueCallback);
			}
			dType = DependencyObjectType.FromSystemType(forType);
			baseMetadata = this.GetMetadata(dType.BaseType);
			if (!baseMetadata.GetType().IsAssignableFrom(typeMetadata.GetType()))
			{
				throw new ArgumentException(SR.Get("OverridingMetadataDoesNotMatchBaseMetadataType"));
			}
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x0004DA38 File Offset: 0x0004C038
		public void OverrideMetadata(Type forType, PropertyMetadata typeMetadata)
		{
			DependencyObjectType dType;
			PropertyMetadata baseMetadata;
			this.SetupOverrideMetadata(forType, typeMetadata, out dType, out baseMetadata);
			if (this.ReadOnly)
			{
				throw new InvalidOperationException(SR.Get("ReadOnlyOverrideNotAllowed", new object[]
				{
					this.Name
				}));
			}
			this.ProcessOverrideMetadata(forType, typeMetadata, dType, baseMetadata);
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x0004DA84 File Offset: 0x0004C084
		public void OverrideMetadata(Type forType, PropertyMetadata typeMetadata, DependencyPropertyKey key)
		{
			DependencyObjectType dType;
			PropertyMetadata baseMetadata;
			this.SetupOverrideMetadata(forType, typeMetadata, out dType, out baseMetadata);
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (!this.ReadOnly)
			{
				throw new InvalidOperationException(SR.Get("PropertyNotReadOnly"));
			}
			if (key.DependencyProperty != this)
			{
				throw new ArgumentException(SR.Get("ReadOnlyOverrideKeyNotAuthorized", new object[]
				{
					this.Name
				}));
			}
			this.VerifyReadOnlyKey(key);
			this.ProcessOverrideMetadata(forType, typeMetadata, dType, baseMetadata);
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x0004DB00 File Offset: 0x0004C100
		private void ProcessOverrideMetadata(Type forType, PropertyMetadata typeMetadata, DependencyObjectType dType, PropertyMetadata baseMetadata)
		{
			object synchronized = DependencyProperty.Synchronized;
			lock (synchronized)
			{
				if (DependencyProperty.UnsetValue != this._metadataMap[dType.Id])
				{
					throw new ArgumentException(SR.Get("TypeMetadataAlreadyRegistered", new object[]
					{
						forType.Name
					}));
				}
				this._metadataMap[dType.Id] = typeMetadata;
			}
			typeMetadata.InvokeMerge(baseMetadata, this);
			typeMetadata.Seal(this, forType);
			if (typeMetadata.IsInherited)
			{
				this._packedData |= DependencyProperty.Flags.IsPotentiallyInherited;
			}
			if (typeMetadata.DefaultValueWasSet() && typeMetadata.DefaultValue != this.DefaultMetadata.DefaultValue)
			{
				this._packedData |= DependencyProperty.Flags.IsDefaultValueChanged;
			}
			if (typeMetadata.UsingDefaultValueFactory)
			{
				this._packedData |= DependencyProperty.Flags.IsPotentiallyUsingDefaultValueFactory;
			}
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x0004DBF4 File Offset: 0x0004C1F4
		[FriendAccessAllowed]
		internal object GetDefaultValue(DependencyObjectType dependencyObjectType)
		{
			if (!this.IsDefaultValueChanged)
			{
				return this.DefaultMetadata.DefaultValue;
			}
			return this.GetMetadata(dependencyObjectType).DefaultValue;
		}

		// Token: 0x06000BD5 RID: 3029 RVA: 0x0004DC16 File Offset: 0x0004C216
		[FriendAccessAllowed]
		internal object GetDefaultValue(Type forType)
		{
			if (!this.IsDefaultValueChanged)
			{
				return this.DefaultMetadata.DefaultValue;
			}
			return this.GetMetadata(DependencyObjectType.FromSystemTypeInternal(forType)).DefaultValue;
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0004DC3D File Offset: 0x0004C23D
		public PropertyMetadata GetMetadata(Type forType)
		{
			if (forType != null)
			{
				return this.GetMetadata(DependencyObjectType.FromSystemType(forType));
			}
			throw new ArgumentNullException("forType");
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0004DC5F File Offset: 0x0004C25F
		public PropertyMetadata GetMetadata(DependencyObject dependencyObject)
		{
			if (dependencyObject != null)
			{
				return this.GetMetadata(dependencyObject.DependencyObjectType);
			}
			throw new ArgumentNullException("dependencyObject");
		}

		// Token: 0x06000BD8 RID: 3032 RVA: 0x0004DC7C File Offset: 0x0004C27C
		public PropertyMetadata GetMetadata(DependencyObjectType dependencyObjectType)
		{
			if (dependencyObjectType != null)
			{
				int num = this._metadataMap.Count - 1;
				if (num < 0)
				{
					return this._defaultMetadata;
				}
				if (num == 0)
				{
					int num2;
					object obj;
					this._metadataMap.GetKeyValuePair(num, out num2, out obj);
					while (dependencyObjectType.Id > num2)
					{
						dependencyObjectType = dependencyObjectType.BaseType;
					}
					if (num2 == dependencyObjectType.Id)
					{
						return (PropertyMetadata)obj;
					}
				}
				else if (dependencyObjectType.Id != 0)
				{
					object obj;
					for (;;)
					{
						int num2;
						this._metadataMap.GetKeyValuePair(num, out num2, out obj);
						num--;
						while (dependencyObjectType.Id < num2)
						{
							if (num < 0)
							{
								break;
							}
							this._metadataMap.GetKeyValuePair(num, out num2, out obj);
							num--;
						}
						while (dependencyObjectType.Id > num2)
						{
							dependencyObjectType = dependencyObjectType.BaseType;
						}
						if (num2 == dependencyObjectType.Id)
						{
							break;
						}
						if (num < 0)
						{
							goto IL_BB;
						}
					}
					return (PropertyMetadata)obj;
				}
			}
			IL_BB:
			return this._defaultMetadata;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0004DD4A File Offset: 0x0004C34A
		public DependencyProperty AddOwner(Type ownerType)
		{
			return this.AddOwner(ownerType, null);
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0004DD54 File Offset: 0x0004C354
		public DependencyProperty AddOwner(Type ownerType, PropertyMetadata typeMetadata)
		{
			if (ownerType == null)
			{
				throw new ArgumentNullException("ownerType");
			}
			DependencyProperty.FromNameKey key = new DependencyProperty.FromNameKey(this.Name, ownerType);
			object synchronized = DependencyProperty.Synchronized;
			lock (synchronized)
			{
				if (DependencyProperty.PropertyFromName.Contains(key))
				{
					throw new ArgumentException(SR.Get("PropertyAlreadyRegistered", new object[]
					{
						this.Name,
						ownerType.Name
					}));
				}
			}
			if (typeMetadata != null)
			{
				this.OverrideMetadata(ownerType, typeMetadata);
			}
			synchronized = DependencyProperty.Synchronized;
			lock (synchronized)
			{
				DependencyProperty.PropertyFromName[key] = this;
			}
			return this;
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x0004DE24 File Offset: 0x0004C424
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x0004DE2C File Offset: 0x0004C42C
		public Type PropertyType
		{
			get
			{
				return this._propertyType;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x0004DE34 File Offset: 0x0004C434
		public Type OwnerType
		{
			get
			{
				return this._ownerType;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x0004DE3C File Offset: 0x0004C43C
		public PropertyMetadata DefaultMetadata
		{
			get
			{
				return this._defaultMetadata;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x0004DE44 File Offset: 0x0004C444
		public ValidateValueCallback ValidateValueCallback
		{
			get
			{
				return this._validateValueCallback;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x0004DE4C File Offset: 0x0004C44C
		public int GlobalIndex
		{
			get
			{
				return (int)(this._packedData & DependencyProperty.Flags.GlobalIndexMask);
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x0004DE5A File Offset: 0x0004C45A
		internal bool IsObjectType
		{
			get
			{
				return (this._packedData & DependencyProperty.Flags.IsObjectType) > (DependencyProperty.Flags)0;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x0004DE6B File Offset: 0x0004C46B
		internal bool IsValueType
		{
			get
			{
				return (this._packedData & DependencyProperty.Flags.IsValueType) > (DependencyProperty.Flags)0;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x0004DE7C File Offset: 0x0004C47C
		internal bool IsFreezableType
		{
			get
			{
				return (this._packedData & DependencyProperty.Flags.IsFreezableType) > (DependencyProperty.Flags)0;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x0004DE8D File Offset: 0x0004C48D
		internal bool IsStringType
		{
			get
			{
				return (this._packedData & DependencyProperty.Flags.IsStringType) > (DependencyProperty.Flags)0;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x0004DE9E File Offset: 0x0004C49E
		internal bool IsPotentiallyInherited
		{
			get
			{
				return (this._packedData & DependencyProperty.Flags.IsPotentiallyInherited) > (DependencyProperty.Flags)0;
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x0004DEAF File Offset: 0x0004C4AF
		internal bool IsDefaultValueChanged
		{
			get
			{
				return (this._packedData & DependencyProperty.Flags.IsDefaultValueChanged) > (DependencyProperty.Flags)0;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x0004DEC0 File Offset: 0x0004C4C0
		internal bool IsPotentiallyUsingDefaultValueFactory
		{
			get
			{
				return (this._packedData & DependencyProperty.Flags.IsPotentiallyUsingDefaultValueFactory) > (DependencyProperty.Flags)0;
			}
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0004DED1 File Offset: 0x0004C4D1
		public override int GetHashCode()
		{
			return this.GlobalIndex;
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0004DED9 File Offset: 0x0004C4D9
		public bool IsValidType(object value)
		{
			return DependencyProperty.IsValidType(value, this.PropertyType);
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0004DEE7 File Offset: 0x0004C4E7
		public bool IsValidValue(object value)
		{
			return DependencyProperty.IsValidType(value, this.PropertyType) && (this.ValidateValueCallback == null || this.ValidateValueCallback(value));
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000BEB RID: 3051 RVA: 0x0004DF0F File Offset: 0x0004C50F
		public bool ReadOnly
		{
			get
			{
				return this._readOnlyKey != null;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x0004DF1A File Offset: 0x0004C51A
		internal DependencyPropertyKey DependencyPropertyKey
		{
			get
			{
				return this._readOnlyKey;
			}
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x0004DF22 File Offset: 0x0004C522
		internal void VerifyReadOnlyKey(DependencyPropertyKey candidateKey)
		{
			if (this._readOnlyKey != candidateKey)
			{
				throw new ArgumentException(SR.Get("ReadOnlyKeyNotAuthorized"));
			}
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0004DF3D File Offset: 0x0004C53D
		internal bool IsValidValueInternal(object value)
		{
			return this.ValidateValueCallback == null || this.ValidateValueCallback(value);
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0004DF58 File Offset: 0x0004C558
		[FriendAccessAllowed]
		internal static DependencyProperty FromName(string name, Type ownerType)
		{
			DependencyProperty dependencyProperty = null;
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (ownerType != null)
			{
				DependencyProperty.FromNameKey fromNameKey = new DependencyProperty.FromNameKey(name, ownerType);
				while (dependencyProperty == null)
				{
					if (!(ownerType != null))
					{
						break;
					}
					SecurityHelper.RunClassConstructor(ownerType);
					fromNameKey.UpdateNameKey(ownerType);
					object synchronized = DependencyProperty.Synchronized;
					lock (synchronized)
					{
						dependencyProperty = (DependencyProperty)DependencyProperty.PropertyFromName[fromNameKey];
					}
					ownerType = ownerType.BaseType;
				}
				return dependencyProperty;
			}
			throw new ArgumentNullException("ownerType");
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0004DE24 File Offset: 0x0004C424
		public override string ToString()
		{
			return this._name;
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0004DFF4 File Offset: 0x0004C5F4
		internal static bool IsValidType(object value, Type propertyType)
		{
			if (value == null)
			{
				if (propertyType.IsValueType && (!propertyType.IsGenericType || !(propertyType.GetGenericTypeDefinition() == DependencyProperty.NullableType)))
				{
					return false;
				}
			}
			else if (!propertyType.IsInstanceOfType(value))
			{
				return false;
			}
			return true;
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0004E02C File Offset: 0x0004C62C
		private DependencyProperty(string name, Type propertyType, Type ownerType, PropertyMetadata defaultMetadata, ValidateValueCallback validateValueCallback)
		{
			this._name = name;
			this._propertyType = propertyType;
			this._ownerType = ownerType;
			this._defaultMetadata = defaultMetadata;
			this._validateValueCallback = validateValueCallback;
			object synchronized = DependencyProperty.Synchronized;
			DependencyProperty.Flags flags;
			lock (synchronized)
			{
				flags = (DependencyProperty.Flags)DependencyProperty.GetUniqueGlobalIndex(ownerType, name);
				DependencyProperty.RegisteredPropertyList.Add(this);
			}
			if (propertyType.IsValueType)
			{
				flags |= DependencyProperty.Flags.IsValueType;
			}
			if (propertyType == typeof(object))
			{
				flags |= DependencyProperty.Flags.IsObjectType;
			}
			if (typeof(Freezable).IsAssignableFrom(propertyType))
			{
				flags |= DependencyProperty.Flags.IsFreezableType;
			}
			if (propertyType == typeof(string))
			{
				flags |= DependencyProperty.Flags.IsStringType;
			}
			this._packedData = flags;
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x0004E108 File Offset: 0x0004C708
		internal static int GetUniqueGlobalIndex(Type ownerType, string name)
		{
			if (DependencyProperty.GlobalIndexCount < 65535)
			{
				return DependencyProperty.GlobalIndexCount++;
			}
			if (ownerType != null)
			{
				throw new InvalidOperationException(SR.Get("TooManyDependencyProperties", new object[]
				{
					ownerType.Name + "." + name
				}));
			}
			throw new InvalidOperationException(SR.Get("TooManyDependencyProperties", new object[]
			{
				"ConstantProperty"
			}));
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x0004E17F File Offset: 0x0004C77F
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x0004E187 File Offset: 0x0004C787
		internal CoerceValueCallback DesignerCoerceValueCallback
		{
			get
			{
				return this._designerCoerceValueCallback;
			}
			set
			{
				if (this.ReadOnly)
				{
					throw new InvalidOperationException(SR.Get("ReadOnlyDesignerCoersionNotAllowed", new object[]
					{
						this.Name
					}));
				}
				this._designerCoerceValueCallback = value;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x0004E1B7 File Offset: 0x0004C7B7
		internal static int RegisteredPropertyCount
		{
			get
			{
				return DependencyProperty.RegisteredPropertyList.Count;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x0004E1C3 File Offset: 0x0004C7C3
		internal static IEnumerable RegisteredProperties
		{
			get
			{
				foreach (DependencyProperty dependencyProperty in DependencyProperty.RegisteredPropertyList.List)
				{
					if (dependencyProperty != null)
					{
						yield return dependencyProperty;
					}
				}
				DependencyProperty[] array = null;
				yield break;
			}
		}

		// Token: 0x0400119A RID: 4506
		public static readonly object UnsetValue = new NamedObject("DependencyProperty.UnsetValue");

		// Token: 0x0400119B RID: 4507
		private string _name;

		// Token: 0x0400119C RID: 4508
		private Type _propertyType;

		// Token: 0x0400119D RID: 4509
		private Type _ownerType;

		// Token: 0x0400119E RID: 4510
		private PropertyMetadata _defaultMetadata;

		// Token: 0x0400119F RID: 4511
		private ValidateValueCallback _validateValueCallback;

		// Token: 0x040011A0 RID: 4512
		private DependencyPropertyKey _readOnlyKey;

		// Token: 0x040011A1 RID: 4513
		private DependencyProperty.Flags _packedData;

		// Token: 0x040011A2 RID: 4514
		internal InsertionSortMap _metadataMap;

		// Token: 0x040011A3 RID: 4515
		private CoerceValueCallback _designerCoerceValueCallback;

		// Token: 0x040011A4 RID: 4516
		internal static ItemStructList<DependencyProperty> RegisteredPropertyList = new ItemStructList<DependencyProperty>(768);

		// Token: 0x040011A5 RID: 4517
		private static Hashtable PropertyFromName = new Hashtable();

		// Token: 0x040011A6 RID: 4518
		private static int GlobalIndexCount;

		// Token: 0x040011A7 RID: 4519
		internal static object Synchronized = new object();

		// Token: 0x040011A8 RID: 4520
		private static Type NullableType = typeof(Nullable<>);

		// Token: 0x02000312 RID: 786
		private class FromNameKey
		{
			// Token: 0x060016AC RID: 5804 RVA: 0x000617AF File Offset: 0x0005FDAF
			public FromNameKey(string name, Type ownerType)
			{
				this._name = name;
				this._ownerType = ownerType;
				this._hashCode = (this._name.GetHashCode() ^ this._ownerType.GetHashCode());
			}

			// Token: 0x060016AD RID: 5805 RVA: 0x000617E2 File Offset: 0x0005FDE2
			public void UpdateNameKey(Type ownerType)
			{
				this._ownerType = ownerType;
				this._hashCode = (this._name.GetHashCode() ^ this._ownerType.GetHashCode());
			}

			// Token: 0x060016AE RID: 5806 RVA: 0x00061808 File Offset: 0x0005FE08
			public override int GetHashCode()
			{
				return this._hashCode;
			}

			// Token: 0x060016AF RID: 5807 RVA: 0x00061810 File Offset: 0x0005FE10
			public override bool Equals(object o)
			{
				return o != null && o is DependencyProperty.FromNameKey && this.Equals((DependencyProperty.FromNameKey)o);
			}

			// Token: 0x060016B0 RID: 5808 RVA: 0x0006182B File Offset: 0x0005FE2B
			public bool Equals(DependencyProperty.FromNameKey key)
			{
				return this._name.Equals(key._name) && this._ownerType == key._ownerType;
			}

			// Token: 0x04001A04 RID: 6660
			private string _name;

			// Token: 0x04001A05 RID: 6661
			private Type _ownerType;

			// Token: 0x04001A06 RID: 6662
			private int _hashCode;
		}

		// Token: 0x02000313 RID: 787
		[Flags]
		private enum Flags
		{
			// Token: 0x04001A08 RID: 6664
			GlobalIndexMask = 65535,
			// Token: 0x04001A09 RID: 6665
			IsValueType = 65536,
			// Token: 0x04001A0A RID: 6666
			IsFreezableType = 131072,
			// Token: 0x04001A0B RID: 6667
			IsStringType = 262144,
			// Token: 0x04001A0C RID: 6668
			IsPotentiallyInherited = 524288,
			// Token: 0x04001A0D RID: 6669
			IsDefaultValueChanged = 1048576,
			// Token: 0x04001A0E RID: 6670
			IsPotentiallyUsingDefaultValueFactory = 2097152,
			// Token: 0x04001A0F RID: 6671
			IsObjectType = 4194304
		}
	}
}
