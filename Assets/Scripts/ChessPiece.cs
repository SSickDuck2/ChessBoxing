using UnityEngine;
using System.Collections.Generic;

public class ChessPiece : MonoBehaviour
{
    public enum PieceType { Pawn, Rook, Knight, Bishop, Queen, King }
    public enum PieceTeam { White, Black }

    [Header("Thông tin quân cờ")]
    public PieceType type;
    public PieceTeam team;

    public int currentX;
    public int currentY;
    
    // BIẾN MỚI: Dùng cho Nhập thành và di chuyển Tốt 2 ô
    public bool hasMoved = false; 

    // CẬP NHẬT: Thêm tham số enPassantTarget
    public List<Vector2Int> GetAvailableMoves(ChessPiece[,] board, Vector2Int enPassantTarget)
    {
        List<Vector2Int> moves = new List<Vector2Int>();

        if (type == PieceType.Rook)
        {
            Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            ScanDirections(moves, board, directions, 8);
        }
        else if (type == PieceType.Bishop)
        {
            Vector2Int[] directions = { new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1) };
            ScanDirections(moves, board, directions, 8);
        }
        else if (type == PieceType.Queen)
        {
            Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right, new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1) };
            ScanDirections(moves, board, directions, 8);
        }
        else if (type == PieceType.Knight)
        {
            int[] dx = { 1, 1, 2, 2, -1, -1, -2, -2 };
            int[] dy = { 2, -2, 1, -1, 2, -2, 1, -1 };
            for (int i = 0; i < 8; i++)
            {
                int nextX = currentX + dx[i];
                int nextY = currentY + dy[i];
                if (IsWithinBoard(nextX, nextY) && (board[nextX, nextY] == null || board[nextX, nextY].team != team))
                    moves.Add(new Vector2Int(nextX, nextY));
            }
        }
        else if (type == PieceType.King)
        {
            Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right, new Vector2Int(1, 1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(-1, -1) };
            ScanDirections(moves, board, directions, 1);

            // LUẬT 1: NHẬP THÀNH (Castling)
            if (!hasMoved)
            {
                // Nhập thành gần (Kingside)
                if (currentX + 3 < 8 && board[currentX + 1, currentY] == null && board[currentX + 2, currentY] == null)
                {
                    ChessPiece rook = board[currentX + 3, currentY];
                    if (rook != null && rook.type == PieceType.Rook && !rook.hasMoved)
                        moves.Add(new Vector2Int(currentX + 2, currentY));
                }
                // Nhập thành xa (Queenside)
                if (currentX - 4 >= 0 && board[currentX - 1, currentY] == null && board[currentX - 2, currentY] == null && board[currentX - 3, currentY] == null)
                {
                    ChessPiece rook = board[currentX - 4, currentY];
                    if (rook != null && rook.type == PieceType.Rook && !rook.hasMoved)
                        moves.Add(new Vector2Int(currentX - 2, currentY));
                }
            }
        }
        else if (type == PieceType.Pawn)
        {
            int direction = (team == PieceTeam.White) ? 1 : -1;
            int startY = (team == PieceTeam.White) ? 1 : 6;
            int nextY = currentY + direction;

            // Đi thẳng
            if (IsWithinBoard(currentX, nextY) && board[currentX, nextY] == null)
            {
                moves.Add(new Vector2Int(currentX, nextY));
                if (currentY == startY)
                {
                    int doubleNextY = currentY + (direction * 2);
                    if (board[currentX, doubleNextY] == null)
                        moves.Add(new Vector2Int(currentX, doubleNextY));
                }
            }

            // Ăn chéo (Quân thường)
            int[] captureX = { currentX - 1, currentX + 1 };
            foreach (int nx in captureX)
            {
                if (IsWithinBoard(nx, nextY) && board[nx, nextY] != null && board[nx, nextY].team != team)
                {
                    moves.Add(new Vector2Int(nx, nextY));
                }
            }

            // LUẬT 2: BẮT TỐT QUA ĐƯỜNG (En Passant)
            if (enPassantTarget.x != -1) // Nếu có mục tiêu En Passant trên bàn cờ
            {
                if (nextY == enPassantTarget.y && (currentX - 1 == enPassantTarget.x || currentX + 1 == enPassantTarget.x))
                {
                    moves.Add(new Vector2Int(enPassantTarget.x, enPassantTarget.y));
                }
            }
        }

        return moves;
    }

    private void ScanDirections(List<Vector2Int> moves, ChessPiece[,] board, Vector2Int[] directions, int maxDistance)
    {
        foreach (Vector2Int dir in directions)
        {
            for (int i = 1; i <= maxDistance; i++)
            {
                int nextX = currentX + (dir.x * i);
                int nextY = currentY + (dir.y * i);

                if (!IsWithinBoard(nextX, nextY)) break;

                if (board[nextX, nextY] == null) { moves.Add(new Vector2Int(nextX, nextY)); }
                else
                {
                    if (board[nextX, nextY].team != team) moves.Add(new Vector2Int(nextX, nextY));
                    break;
                }
            }
        }
    }

    private bool IsWithinBoard(int x, int y) { return x >= 0 && x < 8 && y >= 0 && y < 8; }
}