using System;
using System.Collections.Generic;
using Sirenix.Utilities;
using UnityEngine;

namespace KitchenData
{
	// Token: 0x02000058 RID: 88
	[CreateAssetMenu(fileName = "Appliance", menuName = "Kitchen/Appliance")]
	public class Appliance : LocalisedGameDataObject<ApplianceInfo>, IHasPrefab, IEffectPropertySource, IUpgrade
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00005F38 File Offset: 0x00004138
		GameObject IHasPrefab.Prefab
		{
			get
			{
				return this.Prefab;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00005F40 File Offset: 0x00004140
		int IUpgrade.MaximumUpgradeCount
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00005F43 File Offset: 0x00004143
		string IUpgrade.UpgradeName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00005F4B File Offset: 0x0000414B
		string IUpgrade.UpgradeDescription
		{
			get
			{
				return this.Description;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00005F53 File Offset: 0x00004153
		int IUpgrade.ID
		{
			get
			{
				return this.ID;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00005F5B File Offset: 0x0000415B
		IEffectRange IEffectPropertySource.EffectRange
		{
			get
			{
				return this.EffectRange;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00005F63 File Offset: 0x00004163
		IEffectCondition IEffectPropertySource.EffectCondition
		{
			get
			{
				return this.EffectCondition;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00005F6B File Offset: 0x0000416B
		IEffectType IEffectPropertySource.EffectType
		{
			get
			{
				return this.EffectType;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00005F73 File Offset: 0x00004173
		EffectRepresentation IEffectPropertySource.EffectInformation
		{
			get
			{
				return this.EffectRepresentation;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00005F7B File Offset: 0x0000417B
		public bool HasUpgrades
		{
			get
			{
				return this.Upgrades.Count > 0;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00005F8B File Offset: 0x0000418B
		public bool HasEnchantments
		{
			get
			{
				return this.Enchantments.Count > 0;
			}
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00005F9C File Offset: 0x0000419C
		protected override void InitialiseDefaults()
		{
			this.Info = new LocalisationObject<ApplianceInfo>();
			this.Processes = new List<Appliance.ApplianceProcesses>();
			this.Properties = new List<IApplianceProperty>();
			this.Sections = new List<Appliance.Section>();
			this.Tags = new List<string>();
			this.RequiresForShop = new List<Appliance>();
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00005FEC File Offset: 0x000041EC
		public override bool Localise(Locale locale, StringSubstitutor subs)
		{
			this.Sections = new List<Appliance.Section>();
			this.Tags = new List<string>();
			if (this.Info == null)
			{
				return false;
			}
			ApplianceInfo applianceInfo = this.Info.Get(locale);
			if (applianceInfo == null)
			{
				return false;
			}
			this.Name = subs.Parse(applianceInfo.Name);
			this.Description = subs.Parse(applianceInfo.Description);
			foreach (Appliance.Section section in applianceInfo.Sections)
			{
				this.Sections.Add(new Appliance.Section
				{
					Title = subs.Parse(section.Title),
					Description = subs.Parse(section.Description),
					RangeDescription = subs.Parse(section.RangeDescription)
				});
			}
			foreach (string text in applianceInfo.Tags)
			{
				this.Tags.Add(subs.Parse(text));
			}
			return true;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00006134 File Offset: 0x00004334
		public static int GetPrice(PriceTier tier)
		{
			int num;
			switch (tier)
			{
			case PriceTier.Free:
				num = 0;
				break;
			case PriceTier.VeryCheap:
				num = 5;
				break;
			case PriceTier.Cheap:
				num = 20;
				break;
			case PriceTier.Medium:
				num = 60;
				break;
			case PriceTier.Expensive:
				num = 120;
				break;
			case PriceTier.VeryExpensive:
				num = 250;
				break;
			case PriceTier.MediumCheap:
				num = 40;
				break;
			case PriceTier.DecoCheap:
				num = 30;
				break;
			case PriceTier.DecoMediumCheap:
				num = 40;
				break;
			case PriceTier.DecoMedium:
				num = 60;
				break;
			case PriceTier.DecoExpensive:
				num = 100;
				break;
			case PriceTier.ExtremelyExpensive:
				num = 1250;
				break;
			default:
				num = 0;
				break;
			}
			return num;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x000061BC File Offset: 0x000043BC
		public override void SetupForGame()
		{
			base.SetupForGame();
			this.PurchaseCost = Appliance.GetPrice(this.PriceTier);
			this.IsAnUpgrade = false;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x000061DC File Offset: 0x000043DC
		public override void SetupFinal()
		{
			if (!this.Upgrades.IsNullOrEmpty<Appliance>())
			{
				foreach (Appliance appliance in this.Upgrades)
				{
					appliance.IsAnUpgrade = true;
				}
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000623C File Offset: 0x0000443C
		public bool GetProperty<T>(out T result)
		{
			result = default(T);
			if (this.Properties == null)
			{
				return false;
			}
			foreach (IApplianceProperty applianceProperty in this.Properties)
			{
				if (applianceProperty is T)
				{
					T t = (T)((object)applianceProperty);
					result = t;
					return true;
				}
			}
			return false;
		}

		// Token: 0x04000197 RID: 407
		public GameObject Prefab;

		// Token: 0x04000198 RID: 408
		public GameObject HeldAppliancePrefab;

		// Token: 0x04000199 RID: 409
		public List<Appliance.ApplianceProcesses> Processes;

		// Token: 0x0400019A RID: 410
		public List<IApplianceProperty> Properties;

		// Token: 0x0400019B RID: 411
		public List<UnlockEffect> AppliesEffects = new List<UnlockEffect>();

		// Token: 0x0400019C RID: 412
		public IEffectRange EffectRange;

		// Token: 0x0400019D RID: 413
		public IEffectCondition EffectCondition;

		// Token: 0x0400019E RID: 414
		public IEffectType EffectType;

		// Token: 0x0400019F RID: 415
		public EffectRepresentation EffectRepresentation;

		// Token: 0x040001A0 RID: 416
		public bool IsNonInteractive;

		// Token: 0x040001A1 RID: 417
		public OccupancyLayer Layer;

		// Token: 0x040001A2 RID: 418
		public bool ForceHighInteractionPriority;

		// Token: 0x040001A3 RID: 419
		[HideInInspector]
		public int PurchaseCost = 1;

		// Token: 0x040001A4 RID: 420
		public EntryAnimation EntryAnimation;

		// Token: 0x040001A5 RID: 421
		public ExitAnimation ExitAnimation;

		// Token: 0x040001A6 RID: 422
		public bool SkipRotationAnimation;

		// Token: 0x040001A7 RID: 423
		[Header("Shop")]
		public bool IsPurchasable;

		// Token: 0x040001A8 RID: 424
		public Season RestrictedToSeason;

		// Token: 0x040001A9 RID: 425
		public bool IsPurchasableAsUpgrade;

		// Token: 0x040001AA RID: 426
		public DecorationType ThemeRequired;

		// Token: 0x040001AB RID: 427
		public ShoppingTags ShoppingTags;

		// Token: 0x040001AC RID: 428
		public RarityTier RarityTier;

		// Token: 0x040001AD RID: 429
		public PriceTier PriceTier = PriceTier.Medium;

		// Token: 0x040001AE RID: 430
		public ShopRequirementFilter ShopRequirementFilter;

		// Token: 0x040001AF RID: 431
		public List<Appliance> RequiresForShop = new List<Appliance>();

		// Token: 0x040001B0 RID: 432
		public List<Process> RequiresProcessForShop = new List<Process>();

		// Token: 0x040001B1 RID: 433
		public List<Item> RequiresIngredientForShop = new List<Item>();

		// Token: 0x040001B2 RID: 434
		public List<MenuPhase> RequiresPhaseForShop = new List<MenuPhase>();

		// Token: 0x040001B3 RID: 435
		public bool StapleWhenMissing;

		// Token: 0x040001B4 RID: 436
		public bool SellOnlyAsDuplicate;

		// Token: 0x040001B5 RID: 437
		public bool SellOnlyAsUnique;

		// Token: 0x040001B6 RID: 438
		public bool SellOnlyIfPlatesNeeded;

		// Token: 0x040001B7 RID: 439
		public bool PreventSale;

		// Token: 0x040001B8 RID: 440
		[Header("Upgrading")]
		public List<Appliance> Upgrades = new List<Appliance>();

		// Token: 0x040001B9 RID: 441
		public List<Appliance> Enchantments = new List<Appliance>();

		// Token: 0x040001BA RID: 442
		public bool IsAnUpgrade;

		// Token: 0x040001BB RID: 443
		public bool IsNonCrated;

		// Token: 0x040001BC RID: 444
		public Item CrateItem;

		// Token: 0x040001BD RID: 445
		public Appliance WeakVariant;

		// Token: 0x040001BE RID: 446
		[HideInInspector]
		[NonSerialized]
		public string Name = "Appliance";

		// Token: 0x040001BF RID: 447
		[HideInInspector]
		[NonSerialized]
		public string Description = "A little something for your restaurant";

		// Token: 0x040001C0 RID: 448
		[HideInInspector]
		[NonSerialized]
		public List<Appliance.Section> Sections;

		// Token: 0x040001C1 RID: 449
		[HideInInspector]
		[NonSerialized]
		public List<string> Tags;

		// Token: 0x0200011D RID: 285
		[Serializable]
		public struct ApplianceProcesses
		{
			// Token: 0x040004E5 RID: 1253
			public Process Process;

			// Token: 0x040004E6 RID: 1254
			public bool IsAutomatic;

			// Token: 0x040004E7 RID: 1255
			public float Speed;

			// Token: 0x040004E8 RID: 1256
			public ProcessValidity Validity;
		}

		// Token: 0x0200011E RID: 286
		[Serializable]
		public struct Section
		{
			// Token: 0x040004E9 RID: 1257
			public string Title;

			// Token: 0x040004EA RID: 1258
			[TextArea]
			public string Description;

			// Token: 0x040004EB RID: 1259
			public string RangeDescription;
		}
	}
}
