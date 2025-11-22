using Fusion;
using System.Collections.Generic;
using UnityEngine;

public class GameLogic : NetworkBehaviour, IPlayerJoined, IPlayerLeft
{
    [SerializeField] private NetworkPrefabRef playerPrefab;
    [SerializeField] private Transform spawnPoint;
    [Networked, Capacity(12)] private NetworkDictionary<PlayerRef, Player> Players => default;


    public void PlayerJoined(PlayerRef player)
    {
        if (HasStateAuthority)
        {
            Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : Vector3.up;
            Quaternion spawnRot = spawnPoint != null ? spawnPoint.rotation : Quaternion.identity;
            NetworkObject playerObject = Runner.Spawn(playerPrefab, spawnPos, spawnRot, player);
            Players.Add(player, playerObject.GetComponent<Player>());
        }
    }

    public void PlayerLeft(PlayerRef player)
    {
        if (!HasStateAuthority)
            return;

        if (Players.TryGet(player, out Player playerBehaviour))
        {
            Players.Remove(player);
            Runner.Despawn(playerBehaviour.Object);
        }
    }
}
