using Unity.Netcode;
using UnityEngine;

public class VehicleTrunkData : NetworkBehaviour
{
    [SerializeField]
    protected NetworkVariable<int> packageNum = new NetworkVariable<int>(0,
    NetworkVariableReadPermission.Everyone,
    NetworkVariableWritePermission.Server);

    public virtual int UpdatePackageNum(int count)
	{
        int num;
        if (count != 0)
        {
            num = 0;
            UpdatePackageAmountServerRpc(count);
        }
		else if (packageNum.Value >= 3)
        {
            num = 3;
            UpdatePackageAmountServerRpc(-3);
		}
		else
		{
            num = packageNum.Value;
            UpdatePackageAmountServerRpc(-packageNum.Value);
            
		}
        return num;
	}
    [ServerRpc(RequireOwnership = false)]
    protected void UpdatePackageAmountServerRpc(int amount)
	{
        packageNum.Value += amount;
	}
}
