using System;
using System.Reflection;

namespace System.Xaml.Schema
{
	// Token: 0x0200007D RID: 125
	public class XamlMemberInvoker
	{
		// Token: 0x06000655 RID: 1621 RVA: 0x0001A070 File Offset: 0x00018E70
		protected XamlMemberInvoker()
		{
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x00030AF0 File Offset: 0x0002F8F0
		public XamlMemberInvoker(XamlMember member)
		{
			if (member == null)
			{
				throw new ArgumentNullException("member");
			}
			this._member = member;
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x00030B0E File Offset: 0x0002F90E
		public static XamlMemberInvoker UnknownInvoker
		{
			get
			{
				if (XamlMemberInvoker.s_Unknown == null)
				{
					XamlMemberInvoker.s_Unknown = new XamlMemberInvoker();
				}
				return XamlMemberInvoker.s_Unknown;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x00030B26 File Offset: 0x0002F926
		public MethodInfo UnderlyingGetter
		{
			get
			{
				if (!this.IsUnknown)
				{
					return this._member.Getter;
				}
				return null;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x00030B3D File Offset: 0x0002F93D
		public MethodInfo UnderlyingSetter
		{
			get
			{
				if (!this.IsUnknown)
				{
					return this._member.Setter;
				}
				return null;
			}
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00030B54 File Offset: 0x0002F954
		public virtual object GetValue(object instance)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			this.ThrowIfUnknown();
			if (this.UnderlyingGetter == null)
			{
				throw new NotSupportedException(SR.Get("CantGetWriteonlyProperty", new object[]
				{
					this._member
				}));
			}
			return this.GetValueSafeCritical(instance);
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x00030BA9 File Offset: 0x0002F9A9
		private object GetValueSafeCritical(object instance)
		{
			if (this.UnderlyingGetter.IsStatic)
			{
				return SafeReflectionInvoker.InvokeMethod(this.UnderlyingGetter, null, new object[]
				{
					instance
				});
			}
			return SafeReflectionInvoker.InvokeMethod(this.UnderlyingGetter, instance, XamlMemberInvoker.s_emptyObjectArray);
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x00030BE0 File Offset: 0x0002F9E0
		public virtual void SetValue(object instance, object value)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			this.ThrowIfUnknown();
			if (this.UnderlyingSetter == null)
			{
				throw new NotSupportedException(SR.Get("CantSetReadonlyProperty", new object[]
				{
					this._member
				}));
			}
			this.SetValueSafeCritical(instance, value);
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x00030C38 File Offset: 0x0002FA38
		private void SetValueSafeCritical(object instance, object value)
		{
			if (this.UnderlyingSetter.IsStatic)
			{
				SafeReflectionInvoker.InvokeMethod(this.UnderlyingSetter, null, new object[]
				{
					instance,
					value
				});
				return;
			}
			SafeReflectionInvoker.InvokeMethod(this.UnderlyingSetter, instance, new object[]
			{
				value
			});
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00030C85 File Offset: 0x0002FA85
		internal static XamlMemberInvoker DirectiveInvoker
		{
			get
			{
				if (XamlMemberInvoker.s_Directive == null)
				{
					XamlMemberInvoker.s_Directive = new XamlMemberInvoker.DirectiveMemberInvoker();
				}
				return XamlMemberInvoker.s_Directive;
			}
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x00030CA0 File Offset: 0x0002FAA0
		public virtual ShouldSerializeResult ShouldSerializeValue(object instance)
		{
			if (this.IsUnknown)
			{
				return ShouldSerializeResult.Default;
			}
			if (!this._shouldSerializeMethod.IsSet)
			{
				Type declaringType = this._member.UnderlyingMember.DeclaringType;
				string name = "ShouldSerialize" + this._member.Name;
				BindingFlags bindingFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;
				Type[] types;
				if (this._member.IsAttachable)
				{
					types = new Type[]
					{
						this._member.TargetType.UnderlyingType ?? typeof(object)
					};
				}
				else
				{
					bindingFlags |= BindingFlags.Instance;
					types = Type.EmptyTypes;
				}
				this._shouldSerializeMethod.Value = declaringType.GetMethod(name, bindingFlags, null, types, null);
			}
			MethodInfo value = this._shouldSerializeMethod.Value;
			if (!(value != null))
			{
				return ShouldSerializeResult.Default;
			}
			bool flag;
			if (this._member.IsAttachable)
			{
				flag = (bool)value.Invoke(null, new object[]
				{
					instance
				});
			}
			else
			{
				flag = (bool)value.Invoke(instance, null);
			}
			if (!flag)
			{
				return ShouldSerializeResult.False;
			}
			return ShouldSerializeResult.True;
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x00030DA0 File Offset: 0x0002FBA0
		private static bool IsSystemXamlNonPublic(ref ThreeValuedBool methodIsSystemXamlNonPublic, MethodInfo method)
		{
			if (methodIsSystemXamlNonPublic == ThreeValuedBool.NotSet)
			{
				methodIsSystemXamlNonPublic = (SafeReflectionInvoker.IsSystemXamlNonPublic(method) ? ThreeValuedBool.True : ThreeValuedBool.False);
			}
			return methodIsSystemXamlNonPublic == ThreeValuedBool.True;
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x00030DC6 File Offset: 0x0002FBC6
		private bool IsUnknown
		{
			get
			{
				return this._member == null || this._member.UnderlyingMember == null;
			}
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x00030DE9 File Offset: 0x0002FBE9
		private void ThrowIfUnknown()
		{
			if (this.IsUnknown)
			{
				throw new NotSupportedException(SR.Get("NotSupportedOnUnknownMember"));
			}
		}

		// Token: 0x04000372 RID: 882
		private static XamlMemberInvoker s_Directive;

		// Token: 0x04000373 RID: 883
		private static XamlMemberInvoker s_Unknown;

		// Token: 0x04000374 RID: 884
		private static object[] s_emptyObjectArray = Array.Empty<object>();

		// Token: 0x04000375 RID: 885
		private XamlMember _member;

		// Token: 0x04000376 RID: 886
		private NullableReference<MethodInfo> _shouldSerializeMethod;

		// Token: 0x02000135 RID: 309
		private class DirectiveMemberInvoker : XamlMemberInvoker
		{
			// Token: 0x06000D46 RID: 3398 RVA: 0x00044EC8 File Offset: 0x00043CC8
			public override object GetValue(object instance)
			{
				throw new NotSupportedException(SR.Get("NotSupportedOnDirective"));
			}

			// Token: 0x06000D47 RID: 3399 RVA: 0x00044EC8 File Offset: 0x00043CC8
			public override void SetValue(object instance, object value)
			{
				throw new NotSupportedException(SR.Get("NotSupportedOnDirective"));
			}
		}
	}
}
