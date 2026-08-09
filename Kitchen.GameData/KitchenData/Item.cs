using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x0200008C RID: 140
	[CreateAssetMenu(fileName = "Item", menuName = "Kitchen/Item")]
	public class Item : GameDataObject, IHasPrefab
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600014B RID: 331 RVA: 0x00007852 File Offset: 0x00005A52
		GameObject IHasPrefab.Prefab
		{
			get
			{
				return this.Prefab;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600014C RID: 332 RVA: 0x0000785A File Offset: 0x00005A5A
		public bool IsSplittable
		{
			get
			{
				return this.SplitSubItem != null || this.SplitByComponents;
			}
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00007872 File Offset: 0x00005A72
		protected override void InitialiseDefaults()
		{
			this.DerivedProcesses = new List<Item.ItemProcess>();
			this.Properties = new List<IItemProperty>();
			this.SplitDepletedItems = new List<Item>();
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00007898 File Offset: 0x00005A98
		public override void SetupForGame()
		{
			if (this.Processes == null)
			{
				this.Processes = new List<Item.ItemProcess>();
			}
			if (this.Properties == null)
			{
				this.Properties = new List<IItemProperty>();
			}
			if (this.SplitDepletedItems == null)
			{
				this.SplitDepletedItems = new List<Item>();
			}
			this.DerivedProcesses = new List<Item.ItemProcess>(this.Processes);
			int num;
			switch (this.ItemValue)
			{
			case ItemValue.None:
				num = 0;
				break;
			case ItemValue.Small:
				num = 3;
				break;
			case ItemValue.Medium:
				num = 5;
				break;
			case ItemValue.Large:
				num = 8;
				break;
			case ItemValue.SideSmall:
				num = 1;
				break;
			case ItemValue.SideMedium:
				num = 2;
				break;
			case ItemValue.SideLarge:
				num = 3;
				break;
			case ItemValue.MediumLarge:
				num = 6;
				break;
			case ItemValue.ExtraLarge:
				num = 10;
				break;
			default:
				num = 1;
				break;
			}
			this.Reward = num;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00007950 File Offset: 0x00005B50
		public override void SetupFinal()
		{
			base.SetupFinal();
			if (this.IsOverchoppable && GameData.Main != null)
			{
				this.DerivedProcesses.Add(new Item.ItemProcess
				{
					Process = GameData.Main.ReferableObjects.ChopProcess,
					Result = GameData.Main.ReferableObjects.OverchopResult,
					Duration = 0.5f,
					IsBad = true,
					RequiresWrapper = false
				});
			}
		}

		// Token: 0x06000150 RID: 336 RVA: 0x000079D4 File Offset: 0x00005BD4
		protected virtual bool ShowItemSpecifics()
		{
			return true;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x000079D8 File Offset: 0x00005BD8
		public static string GetIconSet(Item item)
		{
			List<Item.ItemProcess> derivedProcesses = item.DerivedProcesses;
			StringBuilder stringBuilder = new StringBuilder(derivedProcesses.Count);
			Item.SeenProcesses.Clear();
			if (item.SplitSubItem != null)
			{
				stringBuilder.Append("<sprite name=\"split\">");
				Item.SeenProcesses.Add("<sprite name=\"split\">");
			}
			foreach (Item.ItemProcess itemProcess in derivedProcesses)
			{
				if (!itemProcess.RequiresWrapper && !itemProcess.IsBad && !Item.SeenProcesses.Contains(itemProcess.Process.Icon))
				{
					Item.SeenProcesses.Add(itemProcess.Process.Icon);
					stringBuilder.Append(itemProcess.Process.Icon);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040002BA RID: 698
		public GameObject Prefab;

		// Token: 0x040002BB RID: 699
		[SerializeField]
		private List<Item.ItemProcess> Processes;

		// Token: 0x040002BC RID: 700
		[NonSerialized]
		public List<Item.ItemProcess> DerivedProcesses;

		// Token: 0x040002BD RID: 701
		public Item.ItemProcess AutomaticItemProcess;

		// Token: 0x040002BE RID: 702
		public List<IItemProperty> Properties;

		// Token: 0x040002BF RID: 703
		public bool RequiresCleaning;

		// Token: 0x040002C0 RID: 704
		public float ExtraTimeGranted;

		// Token: 0x040002C1 RID: 705
		public Factor EatingTime;

		// Token: 0x040002C2 RID: 706
		public ItemValue ItemValue = ItemValue.Small;

		// Token: 0x040002C3 RID: 707
		[HideInInspector]
		public int Reward = 1;

		// Token: 0x040002C4 RID: 708
		public Item DirtiesTo;

		// Token: 0x040002C5 RID: 709
		public bool IsConsumedByCustomer;

		// Token: 0x040002C6 RID: 710
		public List<Item> MayRequestExtraItems;

		// Token: 0x040002C7 RID: 711
		public int MaxOrderSharers;

		// Token: 0x040002C8 RID: 712
		public int AlwaysOrderAdditionalItem;

		// Token: 0x040002C9 RID: 713
		public bool AutoSatisfied;

		// Token: 0x040002CA RID: 714
		public int RepeatOrderMin;

		// Token: 0x040002CB RID: 715
		public int RepeatOrderMax;

		// Token: 0x040002CC RID: 716
		public bool CanBeOrderedPiecemeal;

		// Token: 0x040002CD RID: 717
		public List<Item> SatisfiedBy;

		// Token: 0x040002CE RID: 718
		public List<Item> NeedsIngredients;

		// Token: 0x040002CF RID: 719
		public Item SplitSubItem;

		// Token: 0x040002D0 RID: 720
		public int SplitCount;

		// Token: 0x040002D1 RID: 721
		public float SplitSpeed = 1f;

		// Token: 0x040002D2 RID: 722
		public List<Item> SplitDepletedItems;

		// Token: 0x040002D3 RID: 723
		public bool AllowSplitMerging;

		// Token: 0x040002D4 RID: 724
		public bool PreventExplicitSplit;

		// Token: 0x040002D5 RID: 725
		public bool SplitByComponents;

		// Token: 0x040002D6 RID: 726
		public Item SplitByComponentsHolder;

		// Token: 0x040002D7 RID: 727
		public Item SplitByComponentsWrapper;

		// Token: 0x040002D8 RID: 728
		public bool SplitByCopying;

		// Token: 0x040002D9 RID: 729
		public Item RefuseSplitWith;

		// Token: 0x040002DA RID: 730
		public bool HasImplicitlyModifiedComponents;

		// Token: 0x040002DB RID: 731
		public Item DisposesTo;

		// Token: 0x040002DC RID: 732
		public bool IsIndisposable;

		// Token: 0x040002DD RID: 733
		public bool IsSinkDisposable;

		// Token: 0x040002DE RID: 734
		public ItemCategory ItemCategory;

		// Token: 0x040002DF RID: 735
		public ItemStorage ItemStorageFlags;

		// Token: 0x040002E0 RID: 736
		public Appliance DedicatedProvider;

		// Token: 0x040002E1 RID: 737
		public ToolAttachPoint HoldPose;

		// Token: 0x040002E2 RID: 738
		public bool IsMergeableSide;

		// Token: 0x040002E3 RID: 739
		public Dish CreditSourceDish;

		// Token: 0x040002E4 RID: 740
		public Item ExtendedDirtItem;

		// Token: 0x040002E5 RID: 741
		public bool IsOverchoppable;

		// Token: 0x040002E6 RID: 742
		private static HashSet<string> SeenProcesses = new HashSet<string>();

		// Token: 0x02000120 RID: 288
		[Serializable]
		public struct ItemProcess
		{
			// Token: 0x040004EE RID: 1262
			public Process Process;

			// Token: 0x040004EF RID: 1263
			public Item Result;

			// Token: 0x040004F0 RID: 1264
			public float Duration;

			// Token: 0x040004F1 RID: 1265
			public bool IsBad;

			// Token: 0x040004F2 RID: 1266
			public bool RequiresWrapper;
		}
	}
}
