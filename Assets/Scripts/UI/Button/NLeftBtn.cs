using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NLeftBtn : MonoBehaviour
{
    public AI_Player _player;
    public bool buttonDown = false;
    protected GameManager _gameManagerInstance;

    void Start()
    {
        _gameManagerInstance = GameManager.instance;
    }

    void Update()
    {
        if (buttonDown)
        {
            if (_player.state == AI_Base.AISTATE.SLIP)
            {
                if (_player.escapeLeft == _player.escapeRight || _player.escapeLeft == _player.escapeRight - 1)
                    _player.escapeLeft++;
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

            if (_player.IsRight)
                _player.preRight = true;

            _player.IsRight = false;
            _player.IsClick = true;

            _gameManagerInstance._IsMoving = true;

            if (!GameInfoManager.instance._IsNoOilFray && !_player._IsDie)
                _gameManagerInstance.CurFuel -= 1;

            //  업적 정보 갱신
            GameInfoManager.instance.SetUserInfo(UserInfoType.CONSUME_OILCOUNT, 1);

            _player.IsLeft = true;
            _player.preLeft = true;
        }
        else
        {
            if (!_gameManagerInstance._IsGamePlaying || _gameManagerInstance._IsGameStop || _player._IsDie)
                return;

            buttonDown = false;
            _player.preLeft = false;

            if (_player.preRight)
            {
                _player.IsClick = true;
                _player.IsLeft = false;

                _gameManagerInstance._IsMoving = true;
                if (!_gameManagerInstance._IsFever && !_player._IsDie)
                    _gameManagerInstance.CurFuel -= 1;

                _player.IsRight = true;
                _player.preRight = false;
            }
            else
            {
                if (_player.state == AI_Base.AISTATE.SLIP)
                {

                }
                else
                {
                    _player.IsClick = false;
                    _player.IsLeft = false;
                    _gameManagerInstance._IsMoving = false;
                }
            }
        }
    }

    void AcctiveBtn()
    {
        Debug.Log("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~   123123   ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
        if (!_gameManagerInstance._IsGamePlaying || _gameManagerInstance._IsGameStop || _player._IsDie)
            return;

        buttonDown = true;

        if (_player.IsRight)
            _player.preRight = true;

        _player.IsRight = false;
        _player.IsClick = true;

        _gameManagerInstance._IsMoving = true;
        if (!_gameManagerInstance._IsFever && !_player._IsDie)
            _gameManagerInstance.CurFuel -= 1;

        //  업적 정보 갱신
        GameInfoManager.instance.SetUserInfo(UserInfoType.CONSUME_OILCOUNT, 1);

        _player.IsLeft = true;
        _player.preLeft = true;
    }

    public void ResetInfo()
    {
        buttonDown = false;
        _player.preLeft = false;
        _player.IsClick = false;
        _player.IsLeft = false;
        _player.IsRight = false;
        _player.preRight = false;
        _gameManagerInstance._IsMoving = false;
    }
}
