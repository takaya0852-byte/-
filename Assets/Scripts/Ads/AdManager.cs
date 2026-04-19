using UnityEngine;

namespace ReverseRun.Ads
{
    /// <summary>
    /// 広告の仮実装。AdMob / UnityAds を後から差し替えられるよう、
    /// インタフェースだけ整えてある。
    /// </summary>
    public interface IAdProvider
    {
        void ShowInterstitial(System.Action onClosed);
        void ShowRewarded(System.Action<bool> onFinished); // true = 報酬獲得
        bool IsRewardedReady { get; }
    }

    /// <summary>ログだけを出す、SDK不要のダミー実装。</summary>
    public class DummyAdProvider : IAdProvider
    {
        public bool IsRewardedReady => true;

        public void ShowInterstitial(System.Action onClosed)
        {
            Debug.Log("[Ad] Interstitial shown (dummy).");
            onClosed?.Invoke();
        }

        public void ShowRewarded(System.Action<bool> onFinished)
        {
            Debug.Log("[Ad] Rewarded shown (dummy). Granting reward.");
            onFinished?.Invoke(true);
        }
    }

    /// <summary>
    /// シーンに配置するマネージャ本体。
    /// - N プレイごとに ShowInterstitialIfNeeded を呼ぶ
    /// - ShowRewardedRevive で復活用リワードを表示
    /// </summary>
    public class AdManager : MonoBehaviour
    {
        [SerializeField] private int interstitialEveryNPlays = 3;

        private IAdProvider _provider;
        private int _playCount;

        private void Awake()
        {
            _provider = new DummyAdProvider();
        }

        public void NotifyPlayEnded(System.Action onNext)
        {
            _playCount++;
            if (_playCount % interstitialEveryNPlays == 0)
            {
                _provider.ShowInterstitial(onNext);
            }
            else
            {
                onNext?.Invoke();
            }
        }

        public void ShowRewardedRevive(System.Action<bool> onResult)
        {
            if (_provider == null || !_provider.IsRewardedReady)
            {
                onResult?.Invoke(false);
                return;
            }
            _provider.ShowRewarded(onResult);
        }
    }
}
