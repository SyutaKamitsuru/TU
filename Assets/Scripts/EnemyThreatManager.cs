using System.Collections.Generic;
using UnityEngine;

public class EnemyThreatManager : MonoBehaviour
{
    private List<ThreatEntry> threatList = new List<ThreatEntry>();

    public bool HasThreat()
    {
        return threatList.Count > 0;
    }

    // 敵視加算（攻撃された時など）
    public void AddThreat(GameObject player, float amount)
    {
        var entry = threatList.Find(e => e.player == player);

        if (entry != null)
        {
            entry.threat += amount;
        }
        else
        {
            threatList.Add(new ThreatEntry(player, amount));
        }

        SortThreatList();
    }

    // プレイヤーが範囲に入っただけでも登録（初期値で）
    public void RegisterPlayer(GameObject player, float initialThreat = 0)
    {
        if (!threatList.Exists(e => e.player == player))
        {
            threatList.Add(new ThreatEntry(player, initialThreat));
            SortThreatList();
            //PrintThreatList();
        }
    }

    private void SortThreatList()
    {
        threatList.Sort((a, b) => b.threat.CompareTo(a.threat));
    }

    public GameObject GetHighestThreatPlayer()
    {
        return threatList.Count > 0 ? threatList[0].player : null;
    }

    // デバッグ表示などに使える
    public void PrintThreatList()
    {
        Debug.Log("敵視リスト：");
        foreach (var e in threatList)
        {
            Debug.Log($"  {e.player.name}：{e.threat}");
        }
    }
}
