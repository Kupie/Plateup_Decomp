using System;
using Controllers;
using JetBrains.Annotations;
using MessagePack;
using Unity.Entities;

namespace Kitchen
{
	// Token: 0x020003CC RID: 972
	[UsedImplicitly]
	[TypeHash.ForcedHashSurrogateAttribute(13096953241551921456UL)]
	public struct HueyCInputDataSurrogate : IComponentData, TypeHash.IExtendedSurrogate
	{
		// Token: 0x06000ACB RID: 2763 RVA: 0x0002F628 File Offset: 0x0002D828
		public void Convert(EntityManager em, Entity ent)
		{
			CInputData cinputData = new CInputData
			{
				State = new InputState
				{
					InteractAction = this.State.InteractAction,
					GrabAction = this.State.GrabAction,
					SecondaryAction1 = this.State.SecondaryAction1,
					SecondaryAction2 = this.State.SecondaryAction2,
					Movement = this.State.SerializableMovement.ToVector2(),
					StopMoving = this.State.StopMoving,
					MenuTrigger = this.State.MenuTrigger,
					MenuUp = this.State.MenuUp,
					MenuDown = this.State.MenuDown,
					MenuLeft = this.State.MenuLeft,
					MenuRight = this.State.MenuRight,
					MenuSelect = this.State.MenuSelect,
					MenuCancel = this.State.MenuCancel,
					Request = this.State.Request
				},
				IsDisconnected = this.IsDisconnected,
				IsCaptured = this.IsCaptured
			};
			em.RemoveComponent<HueyCInputDataSurrogate>(ent);
			em.AddComponentData<CInputData>(ent, cinputData);
		}

		// Token: 0x040009BA RID: 2490
		[Key(1)]
		public HueyInputState State;

		// Token: 0x040009BB RID: 2491
		[Key(2)]
		public bool IsCaptured;

		// Token: 0x040009BC RID: 2492
		[Key(3)]
		public bool IsDisconnected;
	}
}
