using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Windows;
using MS.Internal;

namespace System.ComponentModel
{
	// Token: 0x02000133 RID: 307
	public class PropertyChangedEventManager : WeakEventManager
	{
		// Token: 0x06000AA6 RID: 2726 RVA: 0x0004947B File Offset: 0x00047A7B
		private PropertyChangedEventManager()
		{
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x0004948E File Offset: 0x00047A8E
		public static void AddListener(INotifyPropertyChanged source, IWeakEventListener listener, string propertyName)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			PropertyChangedEventManager.CurrentManager.PrivateAddListener(source, listener, propertyName);
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x000494B9 File Offset: 0x00047AB9
		public static void RemoveListener(INotifyPropertyChanged source, IWeakEventListener listener, string propertyName)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			PropertyChangedEventManager.CurrentManager.PrivateRemoveListener(source, listener, propertyName);
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x000494D6 File Offset: 0x00047AD6
		public static void AddHandler(INotifyPropertyChanged source, EventHandler<PropertyChangedEventArgs> handler, string propertyName)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			PropertyChangedEventManager.CurrentManager.PrivateAddHandler(source, handler, propertyName);
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x000494F3 File Offset: 0x00047AF3
		public static void RemoveHandler(INotifyPropertyChanged source, EventHandler<PropertyChangedEventArgs> handler, string propertyName)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			PropertyChangedEventManager.CurrentManager.PrivateRemoveHandler(source, handler, propertyName);
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00049510 File Offset: 0x00047B10
		protected override WeakEventManager.ListenerList NewListenerList()
		{
			return new WeakEventManager.ListenerList<PropertyChangedEventArgs>();
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x00049517 File Offset: 0x00047B17
		protected override void StartListening(object source)
		{
			((INotifyPropertyChanged)source).PropertyChanged += this.OnPropertyChanged;
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00049530 File Offset: 0x00047B30
		protected override void StopListening(object source)
		{
			((INotifyPropertyChanged)source).PropertyChanged -= this.OnPropertyChanged;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0004954C File Offset: 0x00047B4C
		protected override bool Purge(object source, object data, bool purgeAll)
		{
			bool flag = false;
			if (!purgeAll)
			{
				HybridDictionary hybridDictionary = (HybridDictionary)data;
				int num = 0;
				if (!BaseAppContextSwitches.EnableWeakEventMemoryImprovements)
				{
					ICollection keys = hybridDictionary.Keys;
					string[] array = new string[keys.Count];
					keys.CopyTo(array, 0);
					for (int i = array.Length - 1; i >= 0; i--)
					{
						if (array[i] == PropertyChangedEventManager.AllListenersKey)
						{
							num++;
						}
						else
						{
							bool flag2 = purgeAll || source == null;
							if (!flag2)
							{
								WeakEventManager.ListenerList listenerList = (WeakEventManager.ListenerList)hybridDictionary[array[i]];
								if (WeakEventManager.ListenerList.PrepareForWriting(ref listenerList))
								{
									hybridDictionary[array[i]] = listenerList;
								}
								if (listenerList.Purge())
								{
									flag = true;
								}
								flag2 = listenerList.IsEmpty;
							}
							if (flag2)
							{
								hybridDictionary.Remove(array[i]);
							}
						}
					}
				}
				else
				{
					HybridDictionary hybridDictionary2 = null;
					IDictionaryEnumerator enumerator = hybridDictionary.GetEnumerator();
					while (enumerator.MoveNext())
					{
						string text = (string)enumerator.Key;
						if (text == PropertyChangedEventManager.AllListenersKey)
						{
							num++;
						}
						else
						{
							bool flag3 = purgeAll || source == null;
							if (!flag3)
							{
								WeakEventManager.ListenerList listenerList2 = (WeakEventManager.ListenerList)enumerator.Value;
								bool flag4 = WeakEventManager.ListenerList.PrepareForWriting(ref listenerList2);
								bool flag5 = false;
								if (listenerList2.Purge())
								{
									flag5 = true;
									flag = true;
								}
								if (!flag3 && flag4 && flag5)
								{
									if (hybridDictionary2 == null)
									{
										hybridDictionary2 = new HybridDictionary();
									}
									hybridDictionary2[text] = listenerList2;
								}
								flag3 = listenerList2.IsEmpty;
							}
							if (flag3)
							{
								this._toRemove.Add(text);
							}
						}
					}
					if (this._toRemove.Count > 0)
					{
						foreach (string key in this._toRemove)
						{
							hybridDictionary.Remove(key);
						}
						this._toRemove.Clear();
						this._toRemove.TrimExcess();
					}
					if (hybridDictionary2 != null)
					{
						IDictionaryEnumerator enumerator3 = hybridDictionary2.GetEnumerator();
						while (enumerator3.MoveNext())
						{
							string key2 = (string)enumerator3.Key;
							WeakEventManager.ListenerList value = (WeakEventManager.ListenerList)enumerator3.Value;
							hybridDictionary[key2] = value;
						}
					}
				}
				if (hybridDictionary.Count == num)
				{
					purgeAll = true;
					if (source != null)
					{
						base.Remove(source);
					}
				}
				else if (flag)
				{
					hybridDictionary.Remove(PropertyChangedEventManager.AllListenersKey);
					this._proposedAllListenersList = null;
				}
			}
			if (purgeAll)
			{
				if (source != null)
				{
					this.StopListening(source);
				}
				flag = true;
			}
			return flag;
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x000497B0 File Offset: 0x00047DB0
		private static PropertyChangedEventManager CurrentManager
		{
			get
			{
				Type typeFromHandle = typeof(PropertyChangedEventManager);
				PropertyChangedEventManager propertyChangedEventManager = (PropertyChangedEventManager)WeakEventManager.GetCurrentManager(typeFromHandle);
				if (propertyChangedEventManager == null)
				{
					propertyChangedEventManager = new PropertyChangedEventManager();
					WeakEventManager.SetCurrentManager(typeFromHandle, propertyChangedEventManager);
				}
				return propertyChangedEventManager;
			}
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x000497E5 File Offset: 0x00047DE5
		private void PrivateAddListener(INotifyPropertyChanged source, IWeakEventListener listener, string propertyName)
		{
			this.AddListener(source, propertyName, listener, null);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x000497F1 File Offset: 0x00047DF1
		private void PrivateRemoveListener(INotifyPropertyChanged source, IWeakEventListener listener, string propertyName)
		{
			this.RemoveListener(source, propertyName, listener, null);
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x000497FD File Offset: 0x00047DFD
		private void PrivateAddHandler(INotifyPropertyChanged source, EventHandler<PropertyChangedEventArgs> handler, string propertyName)
		{
			this.AddListener(source, propertyName, null, handler);
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00049809 File Offset: 0x00047E09
		private void PrivateRemoveHandler(INotifyPropertyChanged source, EventHandler<PropertyChangedEventArgs> handler, string propertyName)
		{
			this.RemoveListener(source, propertyName, null, handler);
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00049818 File Offset: 0x00047E18
		private void AddListener(INotifyPropertyChanged source, string propertyName, IWeakEventListener listener, EventHandler<PropertyChangedEventArgs> handler)
		{
			using (base.WriteLock)
			{
				HybridDictionary hybridDictionary = (HybridDictionary)base[source];
				if (hybridDictionary == null)
				{
					hybridDictionary = new HybridDictionary(true);
					base[source] = hybridDictionary;
					this.StartListening(source);
				}
				WeakEventManager.ListenerList listenerList = (WeakEventManager.ListenerList)hybridDictionary[propertyName];
				if (listenerList == null)
				{
					listenerList = new WeakEventManager.ListenerList<PropertyChangedEventArgs>();
					hybridDictionary[propertyName] = listenerList;
				}
				if (WeakEventManager.ListenerList.PrepareForWriting(ref listenerList))
				{
					hybridDictionary[propertyName] = listenerList;
				}
				if (handler != null)
				{
					((WeakEventManager.ListenerList<PropertyChangedEventArgs>)listenerList).AddHandler(handler);
				}
				else
				{
					listenerList.Add(listener);
				}
				hybridDictionary.Remove(PropertyChangedEventManager.AllListenersKey);
				this._proposedAllListenersList = null;
				base.ScheduleCleanup();
			}
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x000498D0 File Offset: 0x00047ED0
		private void RemoveListener(INotifyPropertyChanged source, string propertyName, IWeakEventListener listener, EventHandler<PropertyChangedEventArgs> handler)
		{
			using (base.WriteLock)
			{
				HybridDictionary hybridDictionary = (HybridDictionary)base[source];
				if (hybridDictionary != null)
				{
					WeakEventManager.ListenerList listenerList = (WeakEventManager.ListenerList)hybridDictionary[propertyName];
					if (listenerList != null)
					{
						if (WeakEventManager.ListenerList.PrepareForWriting(ref listenerList))
						{
							hybridDictionary[propertyName] = listenerList;
						}
						if (handler != null)
						{
							((WeakEventManager.ListenerList<PropertyChangedEventArgs>)listenerList).RemoveHandler(handler);
						}
						else
						{
							listenerList.Remove(listener);
						}
						if (listenerList.IsEmpty)
						{
							hybridDictionary.Remove(propertyName);
						}
					}
					if (hybridDictionary.Count == 0)
					{
						this.StopListening(source);
						base.Remove(source);
					}
					hybridDictionary.Remove(PropertyChangedEventManager.AllListenersKey);
					this._proposedAllListenersList = null;
				}
			}
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x00049984 File Offset: 0x00047F84
		private void OnPropertyChanged(object sender, PropertyChangedEventArgs args)
		{
			string propertyName = args.PropertyName;
			WeakEventManager.ListenerList listenerList;
			using (base.ReadLock)
			{
				HybridDictionary hybridDictionary = (HybridDictionary)base[sender];
				if (hybridDictionary == null)
				{
					listenerList = WeakEventManager.ListenerList.Empty;
				}
				else if (!string.IsNullOrEmpty(propertyName))
				{
					WeakEventManager.ListenerList<PropertyChangedEventArgs> listenerList2 = (WeakEventManager.ListenerList<PropertyChangedEventArgs>)hybridDictionary[propertyName];
					WeakEventManager.ListenerList<PropertyChangedEventArgs> listenerList3 = (WeakEventManager.ListenerList<PropertyChangedEventArgs>)hybridDictionary[string.Empty];
					if (listenerList3 == null)
					{
						if (listenerList2 != null)
						{
							listenerList = listenerList2;
						}
						else
						{
							listenerList = WeakEventManager.ListenerList.Empty;
						}
					}
					else if (listenerList2 != null)
					{
						listenerList = new WeakEventManager.ListenerList<PropertyChangedEventArgs>(listenerList2.Count + listenerList3.Count);
						int i = 0;
						int count = listenerList2.Count;
						while (i < count)
						{
							listenerList.Add(listenerList2.GetListener(i));
							i++;
						}
						int j = 0;
						int count2 = listenerList3.Count;
						while (j < count2)
						{
							listenerList.Add(listenerList3.GetListener(j));
							j++;
						}
					}
					else
					{
						listenerList = listenerList3;
					}
				}
				else
				{
					listenerList = (WeakEventManager.ListenerList)hybridDictionary[PropertyChangedEventManager.AllListenersKey];
					if (listenerList == null)
					{
						int num = 0;
						foreach (object obj in hybridDictionary)
						{
							num += ((WeakEventManager.ListenerList)((DictionaryEntry)obj).Value).Count;
						}
						listenerList = new WeakEventManager.ListenerList<PropertyChangedEventArgs>(num);
						foreach (object obj2 in hybridDictionary)
						{
							WeakEventManager.ListenerList listenerList4 = (WeakEventManager.ListenerList)((DictionaryEntry)obj2).Value;
							int k = 0;
							int count3 = listenerList4.Count;
							while (k < count3)
							{
								listenerList.Add(listenerList4.GetListener(k));
								k++;
							}
						}
						this._proposedAllListenersList = listenerList;
					}
				}
				listenerList.BeginUse();
			}
			try
			{
				base.DeliverEventToList(sender, args, listenerList);
			}
			finally
			{
				listenerList.EndUse();
			}
			if (this._proposedAllListenersList == listenerList)
			{
				using (base.WriteLock)
				{
					if (this._proposedAllListenersList == listenerList)
					{
						HybridDictionary hybridDictionary2 = (HybridDictionary)base[sender];
						if (hybridDictionary2 != null)
						{
							hybridDictionary2[PropertyChangedEventManager.AllListenersKey] = listenerList;
						}
						this._proposedAllListenersList = null;
					}
				}
			}
		}

		// Token: 0x0400114C RID: 4428
		private WeakEventManager.ListenerList _proposedAllListenersList;

		// Token: 0x0400114D RID: 4429
		private List<string> _toRemove = new List<string>();

		// Token: 0x0400114E RID: 4430
		private static readonly string AllListenersKey = "<All Listeners>";
	}
}
