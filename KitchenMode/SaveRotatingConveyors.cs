using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020000D2 RID: 210
	public class SaveRotatingConveyors : GameSystemBase
	{
		// Token: 0x0600016D RID: 365 RVA: 0x00009924 File Offset: 0x00007B24
		protected override void Initialise()
		{
			base.Initialise();
			this.RotatableConveyors = base.GetEntityQuery(new ComponentType[]
			{
				typeof(CConveyPushRotatable),
				typeof(CPosition)
			});
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00009978 File Offset: 0x00007B78
		protected override void OnUpdate()
		{
			if (!base.Has<SPracticeMode>())
			{
				return;
			}
			using (NativeArray<CConveyPushRotatable> nativeArray = this.RotatableConveyors.ToComponentDataArray<CConveyPushRotatable>(Allocator.Temp))
			{
				using (NativeArray<CPosition> nativeArray2 = this.RotatableConveyors.ToComponentDataArray<CPosition>(Allocator.Temp))
				{
					SaveRotatingConveyors.Conveyors.Clear();
					SaveRotatingConveyors.ConveyorPositions.Clear();
					foreach (CConveyPushRotatable cconveyPushRotatable in nativeArray)
					{
						SaveRotatingConveyors.Conveyors.Add(cconveyPushRotatable);
					}
					foreach (CPosition cposition in nativeArray2)
					{
						SaveRotatingConveyors.ConveyorPositions.Add(cposition);
					}
				}
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00009A7C File Offset: 0x00007C7C
		public override void AfterLoading(SaveSystemType system_type)
		{
			base.AfterLoading(system_type);
			if (SaveRotatingConveyors.Conveyors == null || SaveRotatingConveyors.ConveyorPositions == null)
			{
				return;
			}
			NativeArray<Entity> nativeArray = this.RotatableConveyors.ToEntityArray(Allocator.Temp);
			NativeArray<CConveyPushRotatable> nativeArray2 = this.RotatableConveyors.ToComponentDataArray<CConveyPushRotatable>(Allocator.Temp);
			NativeArray<CPosition> nativeArray3 = this.RotatableConveyors.ToComponentDataArray<CPosition>(Allocator.Temp);
			for (int i = 0; i < nativeArray.Length; i++)
			{
				for (int j = 0; j < SaveRotatingConveyors.Conveyors.Count; j++)
				{
					if ((nativeArray3[i].Position - SaveRotatingConveyors.ConveyorPositions[j].Position).Chebyshev() < 0.1f)
					{
						CConveyPushRotatable cconveyPushRotatable = nativeArray2[i];
						cconveyPushRotatable.Target = SaveRotatingConveyors.Conveyors[j].Target;
						base.SetComponent<CConveyPushRotatable>(nativeArray[i], cconveyPushRotatable);
						break;
					}
				}
			}
			SaveRotatingConveyors.Conveyors.Clear();
			SaveRotatingConveyors.ConveyorPositions.Clear();
			nativeArray.Dispose();
			nativeArray2.Dispose();
			nativeArray3.Dispose();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00007AAE File Offset: 0x00005CAE
		protected internal override void OnCreateForCompiler()
		{
			base.OnCreateForCompiler();
		}

		// Token: 0x040001AB RID: 427
		private EntityQuery RotatableConveyors;

		// Token: 0x040001AC RID: 428
		private static List<CConveyPushRotatable> Conveyors = new List<CConveyPushRotatable>();

		// Token: 0x040001AD RID: 429
		private static List<CPosition> ConveyorPositions = new List<CPosition>();
	}
}
