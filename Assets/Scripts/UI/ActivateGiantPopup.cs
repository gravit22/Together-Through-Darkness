using Giant;
using Player;
using UnityEngine;

[RequireComponent(typeof(WorldLabel), typeof(CanvasGroup))]
public class ActivateGiantPopup : MonoBehaviour
{
    [SerializeField] private PlayerInstance _playerInstance;
    [SerializeField] private GiantInstance _giantInstance;
    [SerializeField] private float transSpeed = 10;
    private CanvasGroup _canvasGroup;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    // Update is called once per frame
    void Update()
    {
        var isCloseEnough =
            _playerInstance.Companion.DistanceToTarget(_playerInstance.Companion.GiantTransform.position) <=
            _playerInstance.Companion.HealDistance;
        
        var isGiantHealthly = _giantInstance.Giant.maxHealth == _giantInstance.Giant.Health;
        
        // only show popup to heal if giant is damaged and you close enough and you have something to heal with
        var alphaValue = isCloseEnough && !isGiantHealthly && GameManager.Instance.HealsAmount > 0 ? 1 : 0;
        _canvasGroup.alpha = Mathf.Lerp(_canvasGroup.alpha, alphaValue, Time.deltaTime *  transSpeed);
    }
}
