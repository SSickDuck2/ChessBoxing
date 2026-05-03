using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class ChessAI : MonoBehaviour
{
    public ChessManager manager;

    private struct AIMove
    {
        public ChessPiece piece;
        public Vector2Int targetPos;
        public int score;
    }
    
    public void MakeMove(ChessPiece[,] board, bool isWhite, Vector2Int enPassantTarget)
    {
        StartCoroutine(CalculateMoveCoroutine(board, isWhite, enPassantTarget));
    }

    private IEnumerator CalculateMoveCoroutine(ChessPiece[,] board, bool isWhite, Vector2Int enPassantTarget)
    {
        yield return new WaitForSeconds(Random.Range(1.0f, 1.5f)); 

        ChessPiece.PieceTeam aiTeam = isWhite ? ChessPiece.PieceTeam.White : ChessPiece.PieceTeam.Black;
        List<AIMove> allMoves = new List<AIMove>();
        List<AIMove> captureMoves = new List<AIMove>();

        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                ChessPiece piece = board[x, y];
                if (piece != null && piece.team == aiTeam)
                {
                    List<Vector2Int> availableMoves = manager.GetSafeMoves(piece);
                    
                    foreach (Vector2Int move in availableMoves)
                    {
                        int moveScore = (board[move.x, move.y] != null) ? GetPieceValue(board[move.x, move.y].type) : 0;
                        AIMove newMove = new AIMove { piece = piece, targetPos = move, score = moveScore };
                        
                        allMoves.Add(newMove);
                        if (moveScore > 0) captureMoves.Add(newMove);
                    }
                }
            }
        }

        if (allMoves.Count == 0) yield break;

        AIMove chosenMove;
        if (captureMoves.Count > 0)
        {
            captureMoves.Sort((a, b) => b.score.CompareTo(a.score)); 
            chosenMove = captureMoves[0]; 
        }
        else
        {
            chosenMove = allMoves[Random.Range(0, allMoves.Count)];
        }
        
        manager.PerformAIMove(chosenMove.piece, chosenMove.targetPos.x, chosenMove.targetPos.y);
    }

    private int GetPieceValue(ChessPiece.PieceType type)
    {
        switch (type)
        {
            case ChessPiece.PieceType.Pawn: return 10;
            case ChessPiece.PieceType.Knight: return 30;
            case ChessPiece.PieceType.Bishop: return 30;
            case ChessPiece.PieceType.Rook: return 50;
            case ChessPiece.PieceType.Queen: return 90;
            case ChessPiece.PieceType.King: return 900;
            default: return 0;
        }
    }
}


