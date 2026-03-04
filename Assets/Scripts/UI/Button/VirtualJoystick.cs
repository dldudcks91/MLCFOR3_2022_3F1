using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public AI_Player _player;
    public GameObject _joystickVisual;  // 조이스틱 전체 UI 부모 (배경+핸들)
    public RectTransform _background;   // 배경 원
    public RectTransform _handle;       // 핸들(노브)

    private float _deadZone = 30f;
    private float _maxRadius = 80f;
    private float _skillSwipeDistance = 300f;

    private Vector2 _touchStartPos;
    private bool _fuelConsumed = false;
    private bool _isActive = false;

    private GameManager _gameManagerInstance;
    private bool _IsBoosterOn = false;
    private bool _IsSlowOn = false;

    void Start()
    {
        _gameManagerInstance = GameManager.instance;
        _gameManagerInstance._virtualJoystick = this;
        if (_joystickVisual != null)
            _joystickVisual.SetActive(false);
    }

    public void Init()
    {
        if (UserDataManager.instance._UserInfo._BoosterLevel == 0)
            _IsBoosterOn = false;
        else
            _IsBoosterOn = true;

        if (UserDataManager.instance._UserInfo._SlowLevel == 0)
            _IsSlowOn = false;
        else
            _IsSlowOn = true;
    }

    public void OnPointerDown(PointerEventData ped)
    {
        if (!_gameManagerInstance._IsGamePlaying || _gameManagerInstance._IsGameStop || _player._IsDie)
            return;

        if (_gameManagerInstance._IsClearDirection)
            return;

        _isActive = true;
        _fuelConsumed = false;
        _touchStartPos = ped.position;

        if (_joystickVisual != null)
        {
            _joystickVisual.SetActive(true);
            // 조이스틱 배경을 터치 위치로 이동
            if (_background != null)
            {
                _background.position = ped.position;
            }
            if (_handle != null)
            {
                _handle.anchoredPosition = Vector2.zero;
            }
        }
    }

    public void OnDrag(PointerEventData ped)
    {
        if (!_isActive) return;
        if (!_gameManagerInstance._IsGamePlaying || _gameManagerInstance._IsGameStop || _player._IsDie)
            return;

        if (_gameManagerInstance._IsClearDirection)
            return;

        if (_player.GetCurState() == AI_Base.AISTATE.ACCIDENT) return;
        if (_player.GetCurState() == AI_Base.AISTATE.SLIP) return;
        if (_gameManagerInstance._IsInvincibility || _gameManagerInstance.IsSlowly) return;

        Vector2 delta = ped.position - _touchStartPos;

        // 핸들 위치 업데이트 (maxRadius 내로 클램프)
        if (_handle != null)
        {
            Vector2 clampedDelta = Vector2.ClampMagnitude(delta, _maxRadius);
            _handle.anchoredPosition = clampedDelta;
        }

        float dx = delta.x;

        if (Mathf.Abs(dx) >= _deadZone)
        {
            if (dx > 0)
            {
                // 오른쪽 이동
                if (!_player.IsRight)
                {
                    if (_player.IsLeft) _player.preLeft = true;
                    _player.IsLeft = false;
                    _player.IsRight = true;
                    _player.IsClick = true;
                    _gameManagerInstance._IsMoving = true;

                    if (!_fuelConsumed && !GameInfoManager.instance._IsNoOilFray && !_player._IsDie)
                    {
                        _gameManagerInstance.CurFuel -= 1;
                        GameInfoManager.instance.SetUserInfo(UserInfoType.CONSUME_OILCOUNT, 1);
                        _fuelConsumed = true;
                    }
                }
            }
            else
            {
                // 왼쪽 이동
                if (!_player.IsLeft)
                {
                    if (_player.IsRight) _player.preRight = true;
                    _player.IsRight = false;
                    _player.IsLeft = true;
                    _player.IsClick = true;
                    _gameManagerInstance._IsMoving = true;

                    if (!_fuelConsumed && !GameInfoManager.instance._IsNoOilFray && !_player._IsDie)
                    {
                        _gameManagerInstance.CurFuel -= 1;
                        GameInfoManager.instance.SetUserInfo(UserInfoType.CONSUME_OILCOUNT, 1);
                        _fuelConsumed = true;
                    }
                }
            }
        }
        else
        {
            // 데드존 내: 이동 중지
            if (_player.IsClick)
            {
                _player.IsClick = false;
                _player.IsLeft = false;
                _player.IsRight = false;
                _gameManagerInstance._IsMoving = false;
                _fuelConsumed = false;
            }
        }
    }

    public void OnPointerUp(PointerEventData ped)
    {
        if (!_isActive) return;
        _isActive = false;

        // 이동 플래그 리셋
        _player.preLeft = false;
        _player.preRight = false;
        _player.IsClick = false;
        _player.IsLeft = false;
        _player.IsRight = false;
        _gameManagerInstance._IsMoving = false;
        _fuelConsumed = false;

        // 조이스틱 UI 숨김
        if (_joystickVisual != null)
            _joystickVisual.SetActive(false);
        if (_handle != null)
            _handle.anchoredPosition = Vector2.zero;

        // 수직 드래그: 스킬 발동 (SwipeMotions와 동일 로직)
        if (GameInfoManager.instance._IsPause || _gameManagerInstance._IsFever)
            return;
        if (_gameManagerInstance._IsFeverSkill) return;
        if (_player.GetCurState() == AI_Base.AISTATE.ACCIDENT) return;
        if (_player.GetCurState() == AI_Base.AISTATE.SLIP) return;
        if (_player._IsDie) return;
        if (_gameManagerInstance._IsClearDirection) return;

        Vector2 delta = ped.position - _touchStartPos;
        float distance = delta.magnitude;

        if (distance < _skillSwipeDistance) return;

        float absDx = Mathf.Abs(delta.x);
        float absDy = Mathf.Abs(delta.y);

        // 수직 스와이프 우세일 때만 스킬
        if (absDy > absDx)
        {
            if (delta.y < 0)
            {
                // 아래 스와이프: 슬로우 스킬
                if (_IsSlowOn && _gameManagerInstance._CurBreakVal >= 3.0f)
                {
                    SoundManager.instance.PlayEFM(UEFFCLIP.EFF_SKILL_SLOW);
                    _gameManagerInstance.IsSlowly = true;
                }
            }
            else
            {
                // 위 스와이프: 부스터 스킬
                if (_IsBoosterOn && _gameManagerInstance._CurInvincibility >= 3.0f)
                {
                    SoundManager.instance.PlayEFM(UEFFCLIP.EFF_SKILL_BOOSTER);
                    SoundManager.instance.PlayEFMForVolme(UEFFCLIP.EFF_SKILL_BOOSTER_2);
                    _gameManagerInstance._IsInvincibility = true;
                }
            }
        }
    }

    public void ResetInfo()
    {
        _isActive = false;
        _fuelConsumed = false;
        _player.preLeft = false;
        _player.IsClick = false;
        _player.IsLeft = false;
        _player.IsRight = false;
        _player.preRight = false;
        _gameManagerInstance._IsMoving = false;

        if (_joystickVisual != null)
            _joystickVisual.SetActive(false);
        if (_handle != null)
            _handle.anchoredPosition = Vector2.zero;
    }
}