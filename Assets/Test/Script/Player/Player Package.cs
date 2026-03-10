using Unity.Netcode;
using UnityEngine;

public class PlayerPackage : NetworkBehaviour
{
	[SerializeField]
	private int packagesNum = 0;

	public void GetPackage(GameObject package)
	{
		if (package != null)
		{
			packagesNum++;
			RequestGetPackageServerRpc(package.GetComponent<NetworkObject>());
		}

		Debug.Log(packagesNum);
	}

	public void SetPackage(GameObject trunk)
	{
		if (trunk != null)
		{
			int num = trunk.GetComponent<VehicleTrunkData>().UpdatePackageNum(packagesNum);
			packagesNum = num;
		}

		Debug.Log(packagesNum);
	}

	[ServerRpc(RequireOwnership = false)]
	private void RequestGetPackageServerRpc(NetworkObjectReference packageRef)
	{
		if(packageRef.TryGet(out NetworkObject packageNO))
		{
			packageNO.gameObject.SetActive(false);
			RequestGetPackageClientRpc(packageRef);
		}
	}
	[ClientRpc]
	private void RequestGetPackageClientRpc(NetworkObjectReference packageRef)
	{
		if (packageRef.TryGet(out NetworkObject packageNO))
		{
			packageNO.gameObject.SetActive(false);
		}
	}
}
