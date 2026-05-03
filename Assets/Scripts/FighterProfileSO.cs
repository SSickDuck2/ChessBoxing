using UnityEngine;

[CreateAssetMenu(fileName = "NewFighterProfile", menuName = "ChessBoxing/Fighter Profile")]
public class FighterProfileSO : ScriptableObject
{
    [Header("Basic Information")]
    public string characterName;
    [TextArea(2, 3)] 
    public string description;

    [Header("Boxing Stats (Physical)")]
    public float baseHP = 100f;
    public float punchPower = 15f;
    public float baseStamina = 100f;
    public float movementSpeed = 5f;

    [Header("Chess Stats (Mental)")]
    [Tooltip("Thời gian cộng thêm hoặc bị trừ đi (tính bằng giây) trong hiệp cờ vua")]
    public float chessTimeBonus = 0f; 
    
    [Header("Visuals")]
    public GameObject characterPrefab;
}

