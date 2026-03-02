using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NRightBtn : MonoBehaviour
{
    public AI_Player _player;
    public bool buttonDown = false;
    protected GameManager _gameManagerInstance;

    void Start()
    {
        _gameManagerInstance = GameManager.instance;
    }

    //public Transform player; // Drag your player here
    private Vector2 fp; // first finger position
    private Vector2 lp; // last finger position

    void Update()
    {
        if (buttonDown)
        {
            if (_player.state == AI_Base.AISTATE.SLIP)
            {
                if (_player.escapeRight == _player.escapeLeft || _player.escapeRight == _player.escapeLeft - 1)
                    _player.escapeRight++;
            }
        }
    }

    bool _IsPress = false;
    void OnPress(bool value)
    {
        _IsPress = value;

        if (_IsPress)
        {
            _gameManagerInstance._touch += 1;

            if (_gameManagerInstance._IsClearDirection)
                return;

            if (!_gameManagerInstance._IsGamePlaying || _gameManagerInstance._IsGameStop || _player._IsDie)
                return;

            buttonDown = true;

            if (_player.IsLeft)
                _player.preLeft = true;

            _player.IsClick = true;
            _player.IsLeft = false;

            _gameManagerInstance._IsMoving = true;

            if (!GameInfoManager.instance._IsNoOilFray && !_player._IsDie)
                _gameManagerInstance.CurFuel -= 1;

            //  업적 정보 갱신
            GameInfoManager.instance.SetUserInfo(UserInfoType.CONSUME_OILCOUNT, 1);

            _player.IsRight = true;
            _player.preRight = true;
        }
        else
        {
            if (!_gameManagerInstance._IsGamePlaying || _gameManagerInstance._IsGameStop || _player._IsDie)
                return;

            buttonDown = false;
            _player.preRight = false;

            if (_player.preLeft)
            {
                _player.IsClick = true;
                _player.IsRight = false;

                _gameManagerInstance._IsMoving = true;
                if (!_gameManagerInstance._IsFever && !_player._IsDie)
                    _gameManagerInstance.CurFuel -= 1;

                _player.IsLeft = true;
                _player.preLeft = false;
            }
            else
            {
                if (_player.state == AI_Base.AISTATE.SLIP)
                {

                }
                else
                {
                    _player.IsClick = false;
                    _player.IsRight = false;

                    _gameManagerInstance._IsMoving = false;
                }
            }
        }
    }

    public void BtnUp()
    {

    }

    public void ResetInfo()
    {
        buttonDown = false;
        _player.preRight = false;
        _player.IsClick = false;
        _player.IsRight = false;
        _player.IsLeft = false;
        _player.preLeft = false;
        _gameManagerInstance._IsMoving = false;
    }
}
