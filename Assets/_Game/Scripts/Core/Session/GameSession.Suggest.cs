using System.Collections.Generic;
using SuitMerge.Core.Level;
using SuitMerge.Core.Model;

namespace SuitMerge.Core.Session
{
    /// <summary>
    /// Docs 104 (04/12): ô bàn tay hướng dẫn chỉ vào — Joker vừa vào tay (kéo tới ô ghép tốt nhất) và Búa "dùng thử" (chạm vào vật cản).
    /// Chỉ đọc trạng thái; không đổi luật.
    /// </summary>
    public sealed partial class GameSession
    {
        /// <summary>
        /// Ô đặt lá đơn đang cầm tốt nhất: nhiều bước ghép nhất → điểm cao nhất → gần tâm bàn. null nếu không có ô trống / đang cầm khối đôi.
        /// </summary>
        public CellPos? SuggestPlacement()
        {
            if (Status != GameStatus.Playing || CurrentPiece == null || CurrentPiece.IsPair) return null;
            CellPos? best = null;
            int bestSteps = -1, bestScore = -1;
            float bestDist = float.MaxValue;
            float cr = (Board.Rows - 1) / 2f, cc = (Board.Cols - 1) / 2f;
            foreach (CellPos p in Board.AllPositions())
            {
                if (!Board.IsPlaceable(p)) continue;
                PlacementPreview pv = PreviewPiece(p);
                if (!pv.Valid) continue;
                float dist = (p.Row - cr) * (p.Row - cr) + (p.Col - cc) * (p.Col - cc);
                bool better = pv.MergeSteps > bestSteps ||
                              (pv.MergeSteps == bestSteps && (pv.ScoreGain > bestScore || (pv.ScoreGain == bestScore && dist < bestDist)));
                if (!better) continue;
                best = p;
                bestSteps = pv.MergeSteps;
                bestScore = pv.ScoreGain;
                bestDist = dist;
            }
            return best;
        }

        /// <summary>Ô Búa nên đập khi hướng dẫn: đá → băng → lá úp → lá thường (đọc theo hàng). null nếu không ô nào đập được.</summary>
        public CellPos? SuggestHammerTarget()
        {
            CellPos? best = null;
            int bestRank = int.MaxValue, bestNeighbours = -1;
            foreach (CellPos p in Board.AllPositions())
            {
                if (CanUse(BoosterType.Hammer, p) != BoosterDenyReason.None) continue;
                Cell cell = Board[p];
                int rank = cell.HasStone ? 0 : cell.Card != null && cell.Card.IceLayers > 0 ? 1 : cell.Card != null && cell.Card.FaceDown ? 2 : 3;
                // 14/12 (dạy Búa L18): cùng loại vật cản → ưu tiên ô có nhiều lá kề nhất (đá giữa cụm: đập xong ghép được ngay)
                int neighbours = 0;
                foreach (CellPos n in p.Neighbors4())
                    if (Board.InBounds(n) && Board[n].Card != null) neighbours++;
                if (rank > bestRank || (rank == bestRank && neighbours <= bestNeighbours)) continue;
                best = p;
                bestRank = rank;
                bestNeighbours = neighbours;
            }
            return best;
        }
    }
}
