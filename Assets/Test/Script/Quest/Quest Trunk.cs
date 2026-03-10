using Unity.Netcode;
using UnityEngine;

public class QuestTrunk : VehicleTrunkData
{
	public int required_Package = 1;

	public override void OnNetworkSpawn()
	{
		base.OnNetworkSpawn();
		packageNum.OnValueChanged += CheckQuest;
	}
	public override void OnNetworkDespawn()
	{
		base.OnNetworkDespawn();
		packageNum.OnValueChanged -= CheckQuest;
	}

	private void CheckQuest(int prevValue, int newValue)
	{
		if (newValue >= required_Package)
		{
			Debug.Log("Quest Clear");
		}
	}
	public override int UpdatePackageNum(int count)
	{
		if (count != 0)
		{
			UpdatePackageAmountServerRpc(count);
		}

		

		return 0;
	}
}
