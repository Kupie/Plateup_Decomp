using System;
using UnityEngine;

namespace Kitchen.NetworkSupport
{
	// Token: 0x02000002 RID: 2
	public class NetworkServiceCreator : MonoBehaviour
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		private void Awake()
		{
			this.CreateService<PhotonNetworkService>();
			this.CreateService<SteamNetworkService>();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002060 File Offset: 0x00000260
		private T CreateService<T>() where T : MonoBehaviour, INetworkService
		{
			GameObject gameObject = new GameObject();
			gameObject.transform.SetParent(base.transform);
			T t = gameObject.AddComponent<T>();
			gameObject.gameObject.name = t.GetType().Name;
			return t;
		}
	}
}
