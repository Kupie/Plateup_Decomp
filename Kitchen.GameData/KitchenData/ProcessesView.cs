using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000027 RID: 39
	public class ProcessesView : DataView
	{
		// Token: 0x0600004F RID: 79 RVA: 0x00003B8C File Offset: 0x00001D8C
		public override void Initialise(GameData data)
		{
			base.Initialise(data);
			this.ItemProcessMap = new NativeMultiHashMap<ItemProcessPair, int>(1000, Allocator.Persistent);
			this.ApplianceItemProcessMap = new NativeHashMap<ApplianceItemPair, ApplianceProcessPair>(1000, Allocator.Persistent);
			this.ApplianceProcesses = new Dictionary<int, List<int>>();
			List<Item> list = data.Get<Item>().ToList<Item>();
			IEnumerable<Appliance> enumerable = data.Get<Appliance>();
			foreach (Item item in list)
			{
				try
				{
					if (item.DerivedProcesses != null)
					{
						foreach (Item.ItemProcess itemProcess in item.DerivedProcesses)
						{
							ItemProcessPair itemProcessPair = new ItemProcessPair(item.ID, itemProcess.Process.ID, itemProcess.RequiresWrapper);
							this.ItemProcessMap.Add(itemProcessPair, (itemProcess.Result == null) ? 0 : itemProcess.Result.ID);
						}
					}
				}
				catch
				{
					Debug.LogError(string.Format("Failed to process item {0}", item));
					throw;
				}
			}
			foreach (Appliance appliance in enumerable)
			{
				try
				{
					if (appliance.Processes != null)
					{
						this.ApplianceProcesses[appliance.ID] = (from i in appliance.Processes
							where i.Validity != ProcessValidity.DoesNotRegister
							select i.Process.ID).ToList<int>();
						foreach (Item item2 in list)
						{
							if (item2.DerivedProcesses != null)
							{
								ApplianceProcessPair applianceProcessPair = default(ApplianceProcessPair);
								foreach (Appliance.ApplianceProcesses applianceProcesses in appliance.Processes)
								{
									if (applianceProcesses.Validity != ProcessValidity.OnlyForRegistration)
									{
										foreach (Item.ItemProcess itemProcess2 in item2.DerivedProcesses)
										{
											if (applianceProcesses.Process.ID == itemProcess2.Process.ID && !itemProcess2.RequiresWrapper)
											{
												applianceProcessPair = new ApplianceProcessPair(applianceProcesses.Process.ID, applianceProcesses.IsAutomatic, applianceProcesses.Speed / itemProcess2.Duration, itemProcess2.IsBad);
												break;
											}
										}
										if (!applianceProcessPair.IsBad && applianceProcessPair.Process != 0)
										{
											break;
										}
									}
								}
								if (applianceProcessPair.Process != 0)
								{
									this.ApplianceItemProcessMap.Add(new ApplianceItemPair(item2.ID, appliance.ID), applianceProcessPair);
								}
							}
						}
					}
				}
				catch
				{
					Debug.LogError(string.Format("Failed to process appliance {0}", appliance));
					throw;
				}
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00003F74 File Offset: 0x00002174
		public override void Dispose()
		{
			if (this.ItemProcessMap.IsCreated)
			{
				this.ItemProcessMap.Dispose();
			}
			if (this.ApplianceItemProcessMap.IsCreated)
			{
				this.ApplianceItemProcessMap.Dispose();
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00003FA8 File Offset: 0x000021A8
		public bool GetResultOfProcess(int item, int process, out int result, bool allow_wrapped_only = false)
		{
			ItemProcessPair itemProcessPair = new ItemProcessPair(item, process, false);
			NativeMultiHashMapIterator<ItemProcessPair> nativeMultiHashMapIterator;
			if (this.ItemProcessMap.TryGetFirstValue(itemProcessPair, out result, out nativeMultiHashMapIterator))
			{
				return true;
			}
			if (allow_wrapped_only)
			{
				itemProcessPair = new ItemProcessPair(item, process, true);
				return this.ItemProcessMap.TryGetFirstValue(itemProcessPair, out result, out nativeMultiHashMapIterator);
			}
			return false;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00003FF4 File Offset: 0x000021F4
		public bool GetRelevantProcess(int item, int appliance, out ApplianceProcessPair process)
		{
			ApplianceItemPair applianceItemPair = new ApplianceItemPair(item, appliance);
			return this.ApplianceItemProcessMap.TryGetValue(applianceItemPair, out process);
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00004017 File Offset: 0x00002217
		public List<int> GetApplianceProcesses(int appliance)
		{
			return this.ApplianceProcesses[appliance];
		}

		// Token: 0x040000FC RID: 252
		private NativeMultiHashMap<ItemProcessPair, int> ItemProcessMap;

		// Token: 0x040000FD RID: 253
		private Dictionary<int, List<int>> ApplianceProcesses;

		// Token: 0x040000FE RID: 254
		private NativeHashMap<ApplianceItemPair, ApplianceProcessPair> ApplianceItemProcessMap;
	}
}
