using UnityEngine;
using System.Collections;

public class AI_Ambulance : AI_Enemy
{
    //Vector3 temp_direction;
    float temp_offset_ = 1.0f;

    public override void LateUpdate()
    {
        //if (_AC != null)
        //{
        //    if (GameInfoManager.instance._IsPause && _AC.enabled)
        //        _AC.enabled = false;
        //    else if (!GameInfoManager.instance._IsPause && !_AC.enabled)
        //        _AC.enabled = true;
        //}

        if (!_gameManagerInstance._IsGamePlaying)
            return;

        if (!_isDrive)
            return;

        if (_gameManagerInstance._PlayerAI._IsDie)
            currentSpeed = 18.0f;
        else
            currentSpeed = 4.0f;

        temp_deltaTime = Time.smoothDeltaTime;

        if (Trans.position.z >= 18)
            MapPoolManager.instance.Remove(gameObject, gameObject.name);

        //if (_gameManagerInstance.IsPlayerFriction)
        //{
        //    if (currentSpeed <= maxspeeed * 0.5f)
        //        currentSpeed = maxspeeed * 0.5f;
        //}

        if (IsFriction)
        {
            currentSpeed -= friction;

            if (currentSpeed <= maxspeeed * 0.5f)
                currentSpeed = maxspeeed * 0.5f;

            Trans.Translate(_VForward * currentSpeed * temp_deltaTime, Space.World);
        }
        else
        {
            Trans.Translate(_VForward * currentSpeed * 0.6f * temp_deltaTime, Space.World);
        }

        //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        //  CarState

        
        switch (_Enemystatetype)
        {
            case EnemyStateType.NONE:
                {

                }
                break;

            case EnemyStateType.ITEM:
            case EnemyStateType.OBSTACLE:
                {
                    if (Trans.position.x > _ObjectTrans.position.x)
                        Trans.Translate(_VRight * currentSpeed * temp_offset_ * temp_deltaTime, Space.World);
                    else
                        Trans.Translate(_VLeft * currentSpeed * temp_offset_ * temp_deltaTime, Space.World);
                }
                break;
        }
    }

    void OnCollisionEnter(Collision col)
    {
        if (_IsWatched)
            return;

        GameObject temp_Obj = col.gameObject;

        if (temp_Obj.CompareTag("MultiCar"))
        {
            // Effect
            _gameManagerInstance.ShowCrushEffedct(temp_Obj.transform);
        }

        if (temp_Obj.CompareTag("Player"))
        {
            if (_gameManagerInstance._IsInvincibility)
            {
                gameObject.GetComponent<AI_Enemy>().ChangeState(AISTATE.DESTORY);
            }
            else
            {
                _IsWatched = true;

#if !UNITY_EDITOR && UNITY_ANDROID
            SoundManager.instance.PlayEFMForAndroid(COMMONEFFCLIP.EFF_HEY);
#elif UNITY_EDITOR || UNITY_IOS
                SoundManager.instance.PlayEFM(COMMONEFFCLIP.EFF_HEY);
#endif

                //if (Trans.localPosition.x > col.gameObject.transform.localPosition.x)
                //{
                //    _Ai_Player.IsRightSlip = false;
                //    _gameManagerInstance.AddHelpHud(col.gameObject.transform, false);
                //}
                //else
                //{
                //    _Ai_Player.IsRightSlip = true;
                //    _gameManagerInstance.AddHelpHud(col.gameObject.transform, true);
                //}

                if (Trans.position.x > col.gameObject.transform.position.x)
                {
                    _Ai_Player.IsRightSlip = false;
                    _gameManagerInstance.AddHelpHud(col.gameObject.transform, false);
                }
                else
                {
                    _Ai_Player.IsRightSlip = true;
                    _gameManagerInstance.AddHelpHud(col.gameObject.transform, true);
                }

                GameCamera.instance.HitShake();
                _Ai_Player.ChangeState(AISTATE.SLIP);
            }
        }
    }
}
