using UnityEngine;

public class ChessBoardGrid : MonoBehaviour
{
    [Header("Cài đặt Lưới (Grid)")]
    [Tooltip("Chiều rộng của một ô cờ (theo trục X)")]
    public float squareWidth = 1.0f; 
    
    [Tooltip("Chiều dài của một ô cờ (theo trục Z)")]
    public float squareLength = 1.0f; 
    
    [Tooltip("Tọa độ tâm của ô cờ đầu tiên (Góc dưới cùng bên trái - thường là ô A1)")]
    public Vector3 firstSquareCenter = new Vector3(-3.5f, 0, -3.5f);

    private const int BOARD_SIZE = 8;

    // ==========================================
    // Chuyển đổi tọa độ (x,y) của bàn cờ thành vị trí 3D thực tế
    // ==========================================
    public Vector3 GetTileCenter(int x, int y)
    {
        Vector3 center = Vector3.zero;
        
        // Tính toán dựa trên độ rộng và độ dài riêng biệt
        center.x = firstSquareCenter.x + (x * squareWidth);
        center.z = firstSquareCenter.z + (y * squareLength);
        
        // Tự động lấy độ cao theo mặt phẳng của bàn cờ
        center.y = transform.position.y; 
        
        return center;
    }
    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        for (int x = 0; x < BOARD_SIZE; x++)
        {
            for (int y = 0; y < BOARD_SIZE; y++)
            {
                Vector3 tileCenter = GetTileCenter(x, y);
                
                // Vẽ hình hộp dẹt tương ứng với kích thước rộng và dài đã chỉnh
                Gizmos.DrawWireCube(tileCenter, new Vector3(squareWidth, 0.05f, squareLength));
            }
        }
    }
    
    public Vector2Int GetGridPosFromWorld(Vector3 worldPos)
        {
            // Phép toán chia ngược để tìm ra Index của ô lưới
            int x = Mathf.RoundToInt((worldPos.x - firstSquareCenter.x) / squareWidth);
            int y = Mathf.RoundToInt((worldPos.z - firstSquareCenter.z) / squareLength);
    
            // Đảm bảo click nằm trong phạm vi 8x8
            if (x >= 0 && x < BOARD_SIZE && y >= 0 && y < BOARD_SIZE)
                return new Vector2Int(x, y);
                
            return new Vector2Int(-1, -1); // Trả về -1 nếu click ra ngoài bàn cờ
        }
}