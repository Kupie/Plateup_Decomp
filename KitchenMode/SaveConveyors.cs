using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000D1 RID: 209
	public class SaveConveyors : GenericSystemBase
	{
		// Token: 0x06000167 RID: 359 RVA: 0x00009634 File Offset: 0x00007834
		protected override void Initialise()
		{
			base.Initialise();
			this.SmartConveyors = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CConveyPushItems),
				typeof(CPosition)
			});
			base.RequireForUpdate(base.GetEntityQuery(new EntityQueryDesc[] { new QueryHelper().Any(new ComponentType[] { typeof(CConveyPushItems) }) }));
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000096C8 File Offset: 0x000078C8
		protected override void OnUpdate()
		{
			SaveConveyors.Conveyors.Clear();
			SaveConveyors.ConveyorPositions.Clear();
			if (!base.Has<SPracticeMode>())
			{
				return;
			}
			using (NativeArray<CConveyPushItems> nativeArray = this.SmartConveyors.ToComponentDataArray<CConveyPushItems>(Allocator.Temp))
			{
				using (NativeArray<CPosition> nativeArray2 = this.SmartConveyors.ToComponentDataArray<CPosition>(Allocator.Temp))
				{
					foreach (CConveyPushItems cconveyPushItems in nativeArray)
					{
						SaveConveyors.Conveyors.Add(cconveyPushItems);
					}
					foreach (CPosition cposition in nativeArray2)
					{
						SaveConveyors.ConveyorPositions.Add(cposition);
					}
				}
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x000097CC File Offset: 0x000079CC
		public override void AfterLoading(SaveSystemType system_type)
		{
			base.AfterLoading(system_type);
			if (SaveConveyors.Conveyors == null || SaveConveyors.ConveyorPositions == null)
			{
				return;
			}
			NativeArray<Entity> nativeArray = this.SmartConveyors.ToEntityArray(Allocator.Temp);
			NativeArray<CConveyPushItems> nativeArray2 = this.SmartConveyors.ToComponentDataArray<CConveyPushItems>(Allocator.Temp);
			NativeArray<CPosition> nativeArray3 = this.SmartConveyors.ToComponentDataArray<CPosition>(Allocator.Temp);
			for (int i = 0; i < nativeArray.Length; i++)
			{
				if (nativeArray2[i].GrabSpecificType)
				{
					for (int j = 0; j < SaveConveyors.Conveyors.Count; j++)
					{
						if ((nativeArray3[i].Position - SaveConveyors.ConveyorPositions[j].Position).Chebyshev() < 0.1f)
						{
							CConveyPushItems cconveyPushItems = nativeArray2[i];
							cconveyPushItems.SpecificType = SaveConveyors.Conveyors[j].SpecificType;
							cconveyPushItems.SpecificComponents = SaveConveyors.Conveyors[j].SpecificComponents;
							base.SetComponent<CConveyPushItems>(nativeArray[i], cconveyPushItems);
							break;
						}
					}
				}
			}
			SaveConveyors.Conveyors.Clear();
			SaveConveyors.ConveyorPositions.Clear();
			nativeArray.Dispose();
			nativeArray2.Dispose();
			nativeArray3.Dispose();
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00009919 File Offset: 0x00007B19
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040001A8 RID: 424
		private EntityQuery SmartConveyors;

		// Token: 0x040001A9 RID: 425
		private static List<CConveyPushItems> Conveyors = new List<CConveyPushItems>();

		// Token: 0x040001AA RID: 426
		private static List<CPosition> ConveyorPositions = new List<CPosition>();
	}
}
