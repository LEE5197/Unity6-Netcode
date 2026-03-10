using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using System.Collections.Generic;

public class CarController : NetworkBehaviour
{
    private CarMovement carMovement;
    private PlayerInputAction inputAction;

    // 입력값 동기화 (Owner가 입력하고 Server가 물리 엔진에 사용)
    private NetworkVariable<float> netVertical = new NetworkVariable<float>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);
    private NetworkVariable<float> netHorizontal = new NetworkVariable<float>(0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Owner);

    // 운전석에 사람이 있는지 여부 (물리 엔진 작동 조건)
    private NetworkVariable<bool> isDriverSeated = new NetworkVariable<bool>(false);

    private void Awake()
    {
        carMovement = GetComponent<CarMovement>();
        inputAction = new PlayerInputAction();
    }

    public override void OnNetworkSpawn()
    {
        // 처음 스폰될 때 소유자라면 인풋 활성화
        if (IsOwner) inputAction.Player.Enable();
    }

    // 소유권이 변경될 때마다 호출되는 함수 (중요!)
    public override void OnGainedOwnership()
    {
        inputAction.Player.Enable();
        Debug.Log("이 차량의 소유권을 획득했습니다. 이제 운전이 가능합니다.");
    }

    public override void OnLostOwnership()
    {
        inputAction.Player.Disable();
        // 소유권을 잃으면 입력값 초기화
        if (IsOwner)
        {
            netVertical.Value = 0;
            netHorizontal.Value = 0;
        }
    }

    void Update()
    {
        // 1. 소유자가 아니면 리턴
        if (!IsOwner) return;

        // 2. 만약 소유자인데 인풋이 꺼져있다면 강제로 켬 (안전장치)
        // inputAction.Player.Move는 PlayerInputAction 설정에 따라 이름이 다를 수 있습니다.
        if (!inputAction.Player.enabled)
        {
            inputAction.Player.Enable();
            Debug.Log("소유자 권한으로 Input을 강제 활성화함");
        }

        // 3. 입력 읽기
        Vector2 moveVec = inputAction.Player.Move.ReadValue<Vector2>();

        // 4. 입력이 감지될 때만 로그 찍기
        if (moveVec != Vector2.zero)
        {
            Debug.Log($"[Owner Input] V: {moveVec.y}, H: {moveVec.x}");

            // 네트워크 변수에 저장
            netVertical.Value = moveVec.y;
            netHorizontal.Value = moveVec.x;
        }
    }

    private void FixedUpdate()
    {
        if (!IsServer) return;

        // 임시 테스트: 누군가 한 명이라도 타고 있다면 물리 적용
        if (passenger.Count > 0)
        {
            // 입력 로그 확인
            if (netVertical.Value != 0 || netHorizontal.Value != 0)
            {
                Debug.Log($"[Server Physics] V:{netVertical.Value}");
            }
            carMovement.Move(netVertical.Value, netHorizontal.Value);
        }
    }

    // --- 탑승 및 하차 로직 ---
    public Transform[] seat = new Transform[4];
    public bool[] emptySeat = new bool[4];
    public LinkedList<GameObject> passenger = new LinkedList<GameObject>();

    public void InteractVehicle(GameObject player)
    {
        var playerNo = player.GetComponent<NetworkObject>();
        if (!playerNo.IsLocalPlayer) return;

        ToggleVehicleServerRpc(playerNo.OwnerClientId);
    }

    [ServerRpc(RequireOwnership = false)]
    private void ToggleVehicleServerRpc(ulong clientId)
    {
        var playerNetworkObject = NetworkManager.Singleton.ConnectedClients[clientId].PlayerObject;
        GameObject playerObj = playerNetworkObject.gameObject;

        if (passenger.Contains(playerObj))
            ExitVehicle(playerObj, playerNetworkObject);
        else
            EnterVehicle(playerObj, playerNetworkObject);
    }

    private void EnterVehicle(GameObject player, NetworkObject playerNo)
    {
        int seatIndex = -1;
        for (int i = 0; i < emptySeat.Length; i++)
        {
            if (!emptySeat[i]) { seatIndex = i; emptySeat[i] = true; break; }
        }

        Debug.Log($"[Server] 플레이어 탑승 시도. 좌석 번호: {seatIndex}");

        if (seatIndex == -1) return;

        // 운전석(0번)일 때 처리
        if (seatIndex == 0)
        {
            // 1. 소유권 변경
            GetComponent<NetworkObject>().ChangeOwnership(playerNo.OwnerClientId);

            // 2. 물리 엔진 가동 스위치 ON (매우 중요)
            isDriverSeated.Value = true;

            Debug.Log($"[Server] 운전자 등록 완료! ClientID: {playerNo.OwnerClientId}");
        }

        // 부모 설정 및 위치 고정
        playerNo.TrySetParent(transform);
        player.transform.position = seat[seatIndex].position;
        player.transform.rotation = seat[seatIndex].rotation;

        passenger.AddLast(player);
        SetPlayerStateClientRpc(playerNo.OwnerClientId, true, seatIndex);
    }

    private void ExitVehicle(GameObject player, NetworkObject playerNo)
    {
        int index = 0;
        foreach (var e in passenger)
        {
            if (e == player)
            {
                if (index == 0)
                {
                    isDriverSeated.Value = false;
                    GetComponent<NetworkObject>().RemoveOwnership(); // 서버로 소유권 회수
                }
                passenger.Remove(e);
                emptySeat[index] = false;
                break;
            }
            index++;
        }

        playerNo.TryRemoveParent();
        SetPlayerStateClientRpc(playerNo.OwnerClientId, false, index);
    }

    [ClientRpc]
    private void SetPlayerStateClientRpc(ulong clientId, bool isInside, int seatIndex)
    {
        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(clientId, out var client)) return;
        var playerNetworkObject = client.PlayerObject;

        if (playerNetworkObject.TryGetComponent<NetworkTransform>(out var nt)) nt.enabled = !isInside;

        if (isInside)
        {
            if (playerNetworkObject.TryGetComponent<Rigidbody>(out var rb)) rb.isKinematic = true;
            playerNetworkObject.transform.SetParent(this.transform);
            playerNetworkObject.transform.position = seat[seatIndex].position;
            playerNetworkObject.transform.rotation = seat[seatIndex].rotation;
            playerNetworkObject.GetComponent<CapsuleCollider>().enabled = false;
            playerNetworkObject.GetComponent<PlayerMovement>().enabled = false;
        }
        else
        {
            if (playerNetworkObject.TryGetComponent<Rigidbody>(out var rb)) rb.isKinematic = false;
            playerNetworkObject.transform.SetParent(null);
            playerNetworkObject.GetComponent<CapsuleCollider>().enabled = true;
            playerNetworkObject.GetComponent<PlayerMovement>().enabled = true;
        }
    }
}