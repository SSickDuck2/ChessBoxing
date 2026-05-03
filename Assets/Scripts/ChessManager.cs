using UnityEngine;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using TMPro;

public class ChessManager : MonoBehaviour
{
    [Header("Hệ thống Lưới")]
    public ChessBoardGrid boardGrid;
    public Transform boardParent;

    [Header("Cài đặt Người chơi & AI")]
    public bool isPlayerWhite;
    private bool isWhiteTurn = true;
    public ChessAI chessAI;

    [Header("Prefabs Quân Trắng")]
    public GameObject whitePawn;
    public GameObject whiteRook, whiteKnight, whiteBishop, whiteQueen, whiteKing;

    [Header("Prefabs Quân Đen")]
    public GameObject blackPawn;
    public GameObject blackRook, blackKnight, blackBishop, blackQueen, blackKing;

    [Header("Vật thể phụ trợ")]
    public GameObject highlightPrefab;
    public GameObject captureHighlightPrefab;
    private List<GameObject> activeHighlights = new List<GameObject>();

    // Bàn cờ ảo 8x8
    private ChessPiece[,] board = new ChessPiece[8, 8]; 
    private ChessPiece currentlySelectedPiece;
    private Vector2Int enPassantTarget = new Vector2Int(-1, -1);
    
    [Header("Cài đặt Camera")]
    public Camera chessCamera; 
    public Transform whiteCamPos;
    public Transform blackCamPos;
    

    private void Start()
    {
        isPlayerWhite = (Random.Range(0, 2) == 0); 
        // Debug.Log("Người chơi cầm quân: " + (isPlayerWhite ? "Trắng" : "Đen"));
        
        if (chessCamera != null && whiteCamPos != null && blackCamPos != null)
        {
            if (isPlayerWhite)
            {
                chessCamera.transform.position = whiteCamPos.position;
                chessCamera.transform.rotation = whiteCamPos.rotation;
            }
            else
            {
                chessCamera.transform.position = blackCamPos.position;
                chessCamera.transform.rotation = blackCamPos.rotation;
            }
        }
        
        SpawnAllPieces();
        
        TriggerAI();
    }
    
    private void SpawnAllPieces()
    {
        SpawnSinglePiece(whiteRook, 0, 0);
        SpawnSinglePiece(whiteKnight, 1, 0);
        SpawnSinglePiece(whiteBishop, 2, 0);
        SpawnSinglePiece(whiteQueen, 3, 0);
        SpawnSinglePiece(whiteKing, 4, 0);
        SpawnSinglePiece(whiteBishop, 5, 0);
        SpawnSinglePiece(whiteKnight, 6, 0);
        SpawnSinglePiece(whiteRook, 7, 0);
        for (int i = 0; i < 8; i++) 
            SpawnSinglePiece(whitePawn, i, 1);
        
        SpawnSinglePiece(blackRook, 0, 7);
        SpawnSinglePiece(blackKnight, 1, 7);
        SpawnSinglePiece(blackBishop, 2, 7);
        SpawnSinglePiece(blackQueen, 3, 7);
        SpawnSinglePiece(blackKing, 4, 7);
        SpawnSinglePiece(blackBishop, 5, 7);
        SpawnSinglePiece(blackKnight, 6, 7);
        SpawnSinglePiece(blackRook, 7, 7);
        for (int i = 0; i < 8; i++) 
            SpawnSinglePiece(blackPawn, i, 6);
    }

    private void SpawnSinglePiece(GameObject prefab, int x, int y)
    {
        if (prefab == null) return;

        Vector3 spawnPosition = boardGrid.GetTileCenter(x, y);
        GameObject go = Instantiate(prefab, spawnPosition, Quaternion.identity);
        
        if (boardParent != null) 
        {
            go.transform.SetParent(boardParent);
        }
        
        ChessPiece piece = go.GetComponent<ChessPiece>();
        if (piece != null)
        {
            piece.currentX = x;
            piece.currentY = y;
            board[x, y] = piece;
        }
    }

    private void Update()
    {
        if (chessCamera == null) return;
        
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
        
        if (Input.GetMouseButtonDown(0))
        {
            HandleMouseClick();
        }
    }

    private void HandleMouseClick()
    {
        bool isPlayerTurn = (isPlayerWhite && isWhiteTurn) || (!isPlayerWhite && !isWhiteTurn);
        if (!isPlayerTurn) return;
        
        Ray ray = chessCamera.ScreenPointToRay(Input.mousePosition);
        
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            Vector2Int hitGrid = boardGrid.GetGridPosFromWorld(hit.point);
            if (hitGrid.x < 0 || hitGrid.x >= 8 || hitGrid.y < 0 || hitGrid.y >= 8) return;
            ChessPiece piece = board[hitGrid.x, hitGrid.y];
            // Debug.Log($"Bắn trúng vật thể: {hit.transform.name} | Dịch ra ô: {hitGrid} | Có quân cờ ảo ở đây không: {(piece != null ? piece.team.ToString() : "Trống")}");
            if (hitGrid.x == -1) return; 
            
            if (hitGrid.x < 0 || hitGrid.x >= 8 || hitGrid.y < 0 || hitGrid.y >= 8) return;

            ChessPiece clickedPiece = board[hitGrid.x, hitGrid.y];

            if (currentlySelectedPiece == null)
            {
                if (clickedPiece != null && 
                   ((isWhiteTurn && clickedPiece.team == ChessPiece.PieceTeam.White) || 
                   (!isWhiteTurn && clickedPiece.team == ChessPiece.PieceTeam.Black)))
                {
                    SelectPiece(clickedPiece);
                }
            }
            else
            {
                bool isMoveValid = false;
                List<Vector2Int> validMoves = GetSafeMoves(currentlySelectedPiece);

                foreach (Vector2Int move in validMoves)
                {
                    if (move.x == hitGrid.x && move.y == hitGrid.y)
                    {
                        isMoveValid = true;
                        break;
                    }
                }

                if (isMoveValid)
                {
                    MovePiece(currentlySelectedPiece, hitGrid.x, hitGrid.y);
                }
                else
                {
                    if (clickedPiece != null && clickedPiece.team == currentlySelectedPiece.team)
                    {
                        SelectPiece(clickedPiece);
                    }
                    else
                    {
                        ClearHighlights();
                        currentlySelectedPiece = null;
                    }
                }
            }
        }
    }

   public void MovePiece(ChessPiece pieceToMove, int targetX, int targetY)
    {
        int oldX = pieceToMove.currentX;
        int oldY = pieceToMove.currentY;

        if (pieceToMove.type == ChessPiece.PieceType.Pawn && targetX == enPassantTarget.x && targetY == enPassantTarget.y)
        {
            if (board[targetX, oldY] != null)
            {
                Destroy(board[targetX, oldY].gameObject);
                board[targetX, oldY] = null;
            }
        }

        if (pieceToMove.type == ChessPiece.PieceType.Pawn && Mathf.Abs(targetY - oldY) == 2)
        {
            int direction = (targetY > oldY) ? 1 : -1;
            enPassantTarget = new Vector2Int(targetX, oldY + direction);
        }
        else
        {
            enPassantTarget = new Vector2Int(-1, -1); 
        }

        if (pieceToMove.type == ChessPiece.PieceType.King && Mathf.Abs(targetX - oldX) == 2)
        {
            int rookOldX = (targetX > oldX) ? 7 : 0;
            int rookNewX = (targetX > oldX) ? targetX - 1 : targetX + 1;

            ChessPiece castlingRook = board[rookOldX, oldY];
            if (castlingRook != null)
            {
                board[rookOldX, oldY] = null;
                castlingRook.currentX = rookNewX;
                board[rookNewX, oldY] = castlingRook;
                castlingRook.transform.position = boardGrid.GetTileCenter(rookNewX, oldY);
                castlingRook.hasMoved = true;
            }
        }

        if (board[targetX, targetY] != null) Destroy(board[targetX, targetY].gameObject);

        board[oldX, oldY] = null;
        pieceToMove.currentX = targetX;
        pieceToMove.currentY = targetY;
        board[targetX, targetY] = pieceToMove;
        pieceToMove.transform.position = boardGrid.GetTileCenter(targetX, targetY);
        
        pieceToMove.hasMoved = true; 

        if (pieceToMove.type == ChessPiece.PieceType.Pawn && (targetY == 0 || targetY == 7))
        {
            GameObject queenPrefab = (pieceToMove.team == ChessPiece.PieceTeam.White) ? whiteQueen : blackQueen;
            Destroy(pieceToMove.gameObject);
            
            GameObject newQueenGo = Instantiate(queenPrefab, boardGrid.GetTileCenter(targetX, targetY), Quaternion.identity);
            ChessPiece newQueen = newQueenGo.GetComponent<ChessPiece>();
            newQueen.currentX = targetX;
            newQueen.currentY = targetY;
            board[targetX, targetY] = newQueen;
        }
        
        isWhiteTurn = !isWhiteTurn;
        ClearHighlights();
        currentlySelectedPiece = null;

        ChessPiece.PieceTeam nextTeam = isWhiteTurn ? ChessPiece.PieceTeam.White : ChessPiece.PieceTeam.Black;
        bool isInCheck = IsTeamInCheck(nextTeam, board);
        bool hasMoves = HasAnyValidMoves(nextTeam);

        if (!hasMoves)
        {
            ChessBoxingManager boxingManager = FindObjectOfType<ChessBoxingManager>();
            if (boxingManager != null)
            {
                if (isInCheck)
                {
                    Debug.Log("Checkmate!");
                    bool isPlayerLosing = (isWhiteTurn && isPlayerWhite) || (!isWhiteTurn && !isPlayerWhite);
                    
                    if (isPlayerLosing)
                        boxingManager.EnemyWinsMatch("CHECKMATE!");
                    else
                        boxingManager.PlayerWinsMatch("CHECKMATE!");
                }
                else
                {
                    Debug.Log("Stalemate!");
                    boxingManager.DrawMatch("STALEMATE!");
                }
            }
            return;
        }
        
        TriggerAI();
    }

    private void SelectPiece(ChessPiece piece)
    {
        currentlySelectedPiece = piece;
        ClearHighlights();

        List<Vector2Int> availableMoves = GetSafeMoves(piece);

        foreach (Vector2Int move in availableMoves)
        {
            Vector3 worldPos = boardGrid.GetTileCenter(move.x, move.y);
            worldPos.y += 0.005f;
            
            GameObject prefabToSpawn = highlightPrefab;
            
            if (board[move.x, move.y] != null)
            {
                prefabToSpawn = captureHighlightPrefab;
            }
            else if (piece.type == ChessPiece.PieceType.Pawn && move.x == enPassantTarget.x && move.y == enPassantTarget.y)
            {
                prefabToSpawn = captureHighlightPrefab;
            }
            
            GameObject highlight = Instantiate(prefabToSpawn, worldPos, highlightPrefab.transform.rotation);
            activeHighlights.Add(highlight);
        }
    }
    
    private void ClearHighlights()
    {
        foreach (GameObject go in activeHighlights) Destroy(go);
        activeHighlights.Clear();
    }
    
    private void TriggerAI()
    {
        bool isAITurn = (isPlayerWhite && !isWhiteTurn) || (!isPlayerWhite && isWhiteTurn);
        
        if (isAITurn && chessAI != null)
        {
            chessAI.MakeMove(board, isWhiteTurn, enPassantTarget);
        }
    }
    
    public List<Vector2Int> GetSafeMoves(ChessPiece piece)
    {
        List<Vector2Int> rawMoves = piece.GetAvailableMoves(board, enPassantTarget);
        List<Vector2Int> safeMoves = new List<Vector2Int>();

        bool isCurrentlyInCheck = IsTeamInCheck(piece.team, board);

        foreach (Vector2Int move in rawMoves)
        {
            if (piece.type == ChessPiece.PieceType.King && Mathf.Abs(move.x - piece.currentX) == 2)
            {
                if (isCurrentlyInCheck) continue;

                int step = (move.x > piece.currentX) ? 1 : -1;
                if (IsSquareAttacked(piece.currentX + step, piece.currentY, piece.team, board)) continue; 
            }
            
            if (!SimulateMoveCausesCheck(piece, move))
            {
                safeMoves.Add(move);
            }
        }
        return safeMoves;
    }

    public bool IsTeamInCheck(ChessPiece.PieceTeam team, ChessPiece[,] currentBoard)
    {
        int kingX = -1, kingY = -1;
        
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                ChessPiece p = currentBoard[x, y];
                if (p != null && p.type == ChessPiece.PieceType.King && p.team == team)
                {
                    kingX = x; kingY = y; break;
                }
            }
        }
        if (kingX == -1) return false;
        
        return IsSquareAttacked(kingX, kingY, team, currentBoard);
    }

    public bool IsSquareAttacked(int targetX, int targetY, ChessPiece.PieceTeam defenderTeam, ChessPiece[,] currentBoard)
    {
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                ChessPiece attacker = currentBoard[i, j];
                if (attacker != null && attacker.team != defenderTeam)
                {
                    if (attacker.type == ChessPiece.PieceType.Pawn)
                    {
                        int attackDir = (attacker.team == ChessPiece.PieceTeam.White) ? 1 : -1;
                        if (targetY == attacker.currentY + attackDir && (targetX == attacker.currentX - 1 || targetX == attacker.currentX + 1))
                            return true;
                    }
                    else if (attacker.type == ChessPiece.PieceType.King)
                    {
                        if (Mathf.Abs(attacker.currentX - targetX) <= 1 && Mathf.Abs(attacker.currentY - targetY) <= 1)
                            return true;
                    }
                    else
                    {
                        List<Vector2Int> moves = attacker.GetAvailableMoves(currentBoard, new Vector2Int(-1, -1));
                        foreach (Vector2Int m in moves)
                        {
                            if (m.x == targetX && m.y == targetY) return true;
                        }
                    }
                }
            }
        }
        return false;
    }

    private bool SimulateMoveCausesCheck(ChessPiece piece, Vector2Int targetMove)
    {
        ChessPiece[,] simBoard = (ChessPiece[,])board.Clone();
        int startX = piece.currentX;
        int startY = piece.currentY;
        
        simBoard[targetMove.x, targetMove.y] = piece;
        simBoard[startX, startY] = null;
        
        piece.currentX = targetMove.x;
        piece.currentY = targetMove.y;
        
        bool inCheck = IsTeamInCheck(piece.team, simBoard);
        
        piece.currentX = startX;
        piece.currentY = startY;

        return inCheck;
    }
    
    public void ResetSelectionAndHighlights()
    {
        ClearHighlights();
        currentlySelectedPiece = null;
    }
    
    public void PerformAIMove(ChessPiece pieceToMove, int targetX, int targetY)
    {
        MovePiece(pieceToMove, targetX, targetY);
    }
    
    public bool HasAnyValidMoves(ChessPiece.PieceTeam team)
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                ChessPiece piece = board[x, y];
                if (piece != null && piece.team == team)
                {
                    List<Vector2Int> safeMoves = GetSafeMoves(piece);
                    if (safeMoves.Count > 0)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }
    
    private void OnDrawGizmos()
    {
        if (chessCamera == null) return;

        Ray ray = chessCamera.ScreenPointToRay(Input.mousePosition);
    
        Gizmos.color = Color.red;

        Gizmos.DrawRay(ray.origin, ray.direction * 100f);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(hit.point, 0.1f);
        }
    }
}