using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Markup;

namespace System.Windows
{
	// Token: 0x020000F5 RID: 245
	[TypeConverter("System.Windows.Markup.RoutedEventConverter, PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	[ValueSerializer("System.Windows.Markup.RoutedEventValueSerializer, PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	public sealed class RoutedEvent
	{
		// Token: 0x06000B6D RID: 2925 RVA: 0x0009EDEA File Offset: 0x0009D3EA
		public RoutedEvent AddOwner(Type ownerType)
		{
			GlobalEventManager.AddOwner(this, ownerType);
			return this;
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x0009EDF4 File Offset: 0x0009D3F4
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x0009EDFC File Offset: 0x0009D3FC
		public RoutingStrategy RoutingStrategy
		{
			get
			{
				return this._routingStrategy;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x0009EE04 File Offset: 0x0009D404
		public Type HandlerType
		{
			get
			{
				return this._handlerType;
			}
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x0009EE0C File Offset: 0x0009D40C
		internal bool IsLegalHandler(Delegate handler)
		{
			Type type = handler.GetType();
			return type == this.HandlerType || type == typeof(RoutedEventHandler);
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x0009EE40 File Offset: 0x0009D440
		public Type OwnerType
		{
			get
			{
				return this._ownerType;
			}
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0009EE48 File Offset: 0x0009D448
		public override string ToString()
		{
			return string.Format(CultureInfo.InvariantCulture, "{0}.{1}", this._ownerType.Name, this._name);
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x0009EE6A File Offset: 0x0009D46A
		internal RoutedEvent(string name, RoutingStrategy routingStrategy, Type handlerType, Type ownerType)
		{
			this._name = name;
			this._routingStrategy = routingStrategy;
			this._handlerType = handlerType;
			this._ownerType = ownerType;
			this._globalIndex = GlobalEventManager.GetNextAvailableGlobalIndex(this);
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x0009EE9B File Offset: 0x0009D49B
		internal int GlobalIndex
		{
			get
			{
				return this._globalIndex;
			}
		}

		// Token: 0x0400071C RID: 1820
		private string _name;

		// Token: 0x0400071D RID: 1821
		private RoutingStrategy _routingStrategy;

		// Token: 0x0400071E RID: 1822
		private Type _handlerType;

		// Token: 0x0400071F RID: 1823
		private Type _ownerType;

		// Token: 0x04000720 RID: 1824
		private int _globalIndex;
	}
}
