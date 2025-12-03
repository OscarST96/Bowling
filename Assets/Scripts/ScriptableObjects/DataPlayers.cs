using UnityEngine;
[CreateAssetMenu(fileName = "Player", menuName = "Data/Player")]
public class DataPlayers : ScriptableObject
{
    public string namePlayer;
    public int[] points;
    public int accumulated;
    public Color color;
}
