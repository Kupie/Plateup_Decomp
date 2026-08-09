using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Entities;
using UnityEngine;

namespace Kitchen
{
	// Token: 0x02000102 RID: 258
	public struct SStartDayWarnings : IComponentData
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0000F384 File Offset: 0x0000D584
		public WarningLevel Level
		{
			get
			{
				return (WarningLevel)Mathf.Max(new int[]
				{
					(int)this.PopupsOpen,
					(int)this.SellingRequiredAppliance,
					(int)this.TableSize,
					(int)this.PlayersNotReady,
					(int)this.PostUnopened,
					(int)this.MoreThanOneTable,
					(int)this.PlayersInCraneMode
				});
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000F3DC File Offset: 0x0000D5DC
		public static SStartDayWarnings Unknown
		{
			get
			{
				return default(SStartDayWarnings);
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000F3F4 File Offset: 0x0000D5F4
		public WarningLevel GetLevel(StartDayWarning type)
		{
			WarningLevel warningLevel;
			switch (type)
			{
			case StartDayWarning.PlayersNotReady:
				warningLevel = this.PlayersNotReady;
				break;
			case StartDayWarning.TableSize:
				warningLevel = this.TableSize;
				break;
			case StartDayWarning.Post:
				warningLevel = this.PostUnopened;
				break;
			case StartDayWarning.MoreThanOneTable:
				warningLevel = this.MoreThanOneTable;
				break;
			case StartDayWarning.Popup:
				warningLevel = this.PopupsOpen;
				break;
			case StartDayWarning.SellingRequiredAppliance:
				warningLevel = this.SellingRequiredAppliance;
				break;
			case StartDayWarning.PlayersInCraneMode:
				warningLevel = this.PlayersInCraneMode;
				break;
			default:
				warningLevel = WarningLevel.Unknown;
				break;
			}
			return warningLevel;
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0000F46C File Offset: 0x0000D66C
		[TupleElementNames(new string[] { "Type", "Level" })]
		public ValueTuple<StartDayWarning, WarningLevel> Primary
		{
			[return: TupleElementNames(new string[] { "Type", "Level" })]
			get
			{
				foreach (StartDayWarning startDayWarning in SStartDayWarnings.Priority)
				{
					WarningLevel level = this.GetLevel(startDayWarning);
					if (level.IsActive())
					{
						return new ValueTuple<StartDayWarning, WarningLevel>(startDayWarning, level);
					}
				}
				return new ValueTuple<StartDayWarning, WarningLevel>(StartDayWarning.Ready, WarningLevel.Safe);
			}
		}

		// Token: 0x04000256 RID: 598
		public WarningLevel PopupsOpen;

		// Token: 0x04000257 RID: 599
		public WarningLevel SellingRequiredAppliance;

		// Token: 0x04000258 RID: 600
		public WarningLevel TableSize;

		// Token: 0x04000259 RID: 601
		public WarningLevel PlayersNotReady;

		// Token: 0x0400025A RID: 602
		public WarningLevel PostUnopened;

		// Token: 0x0400025B RID: 603
		public WarningLevel MoreThanOneTable;

		// Token: 0x0400025C RID: 604
		public WarningLevel PlayersInCraneMode;

		// Token: 0x0400025D RID: 605
		public static readonly List<StartDayWarning> Priority = new List<StartDayWarning>
		{
			StartDayWarning.Popup,
			StartDayWarning.TableSize,
			StartDayWarning.Post,
			StartDayWarning.SellingRequiredAppliance,
			StartDayWarning.MoreThanOneTable,
			StartDayWarning.PlayersInCraneMode,
			StartDayWarning.PlayersNotReady
		};
	}
}
