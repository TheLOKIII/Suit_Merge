using SuitMerge.Core.Model;

namespace SuitMerge.Core.Deck
{
    /// <summary>
    /// Nguồn lá cho một ván. Endless: sinh ngẫu nhiên vô hạn. Level/test: danh sách có giới hạn.
    /// </summary>
    public interface ICardSource
    {
        /// <summary>Rút lá kế tiếp dựa trên bàn hiện tại. Trả null khi hết lá.</summary>
        Card Draw(Board board);
    }

    /// <summary>Bước D1: nguồn lá chụp / khôi phục được vị trí rút (booster Hoàn tác ở Endless / test).</summary>
    public interface IRestorableCardSource : ICardSource
    {
        /// <summary>Trạng thái hiện tại (bất biến — chụp bao nhiêu lần cũng được).</summary>
        object CaptureState();
        void RestoreState(object state);
    }
}
