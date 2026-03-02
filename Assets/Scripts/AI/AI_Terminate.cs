using UnityEngine;
using System.Collections;

public class AI_Terminate : AI_Enemy
{
    //Vector3 temp_direction;
    //float temp_offset = 1.0f;

    public override void LateUpdate()
    {
        if (!_gameManagerInstance._IsGamePlaying)
            return;

        if (!_isDrive)
            return;

        //if (_AC != null)
        //{
        //    if (GameInfoManager.instance._IsPause && _AC.enabled)
        //        _AC.enabled = false;
        //    else if (!GameInfoManager.instance._IsPause && !_AC.enabled)
        //        _AC.enabled = true;
        //}

        currentSpeed = 2.0f;
        maxspeeed = 8.0f;
        temp_direction = _VForward;
        temp_deltaTime = Time.smoothDeltaTime;

        if (Trans.position.z >= 18)
        {
            _gameManagerInstance._IsTerminateCar = false;
            MapPoolManager.instance.Remove(gameObject, gameObject.name);
        }

        //if (GameManager.instance.IsPlayerFriction)
        //{
        //    if (currentSpeed <= maxspeeed * 0.5f)
        //        currentSpeed = maxspeeed * 0.5f;
        //}

        //if (IsFriction)
        //{
        //    currentSpeed -= friction;

        //    if (currentSpeed <= maxspeeed * 0.5f)
        //        currentSpeed = maxspeeed * 0.5f;

        //    currentSpeed = Mathf.Min(currentSpeed, maxspeeed);
        //    Trans.Translate(temp_direction * currentSpeed * temp_deltaTime, Space.World);
        //}
        //else
        //{
            currentSpeed += acceleration;
            currentSpeed = Mathf.Min(currentSpeed, maxspeeed);
            Trans.Translate(temp_direction * currentSpeed * 0.6f * temp_deltaTime, Space.World);
        //}

        switch (_PType)
        {
            case PassiveType.NONE: { } break;
            case PassiveType.TERMINATE:
                {
                    if (Trans.position.x > _PlayerCar.position.x)
                        Trans.Translate(Vector3.left * currentSpeed * 0.25f * temp_deltaTime, Space.World);
                    else
                        Trans.Translate(Vector3.right * currentSpeed * 0.25f * temp_deltaTime, Space.World);
                }
                break;
        }
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("MultiCar"))
        {
            // Effect
            _gameManagerInstance.ShowCrushEffedct(col.gameObject.transform);
        }

        if (col.gameObject.CompareTag("Player"))
        {
            if (_gameManagerInstance._IsInvincibility)
            {
                gameObject.GetComponent<AI_Enemy>().ChangeState(AISTATE.DESTORY);
            }
            else
            {
                //if (Trans.localPosition.x > col.gameObject.transform.localPosition.x)
                //    col.gameObject.GetComponent<AI_Player>().IsRightSlip = false;
                //else
                //    col.gameObject.GetComponent<AI_Player>().IsRightSlip = true;

                GameCamera.instance.HitShake();
                col.gameObject.GetComponent<AI_Player>().ChangeState(AISTATE.DESTORY);
                _PType = PassiveType.NONE;
            }
        }

        if (col.gameObject.CompareTag("Enemy"))
        {
            col.gameObject.GetComponent<AI_Enemy>().ChangeState(AISTATE.DESTORY);
            _PType = PassiveType.NONE;
        }
    }

    protected override IEnumerator CheckRender()
    {
        for (int i = 0; i < tempRenderers.Length; i++)
        {
            tempRenderers[i].enabled = true;
        }

        yield return null;

        //while (true)
        //{
        //    Vector3 viewPos = GameManager.instance._MainCamera.WorldToViewportPoint(Trans.position);

        //    if (viewPos.x > 0f && viewPos.x < 1f && viewPos.y > 0f && viewPos.y < 1f && viewPos.z > 0.0f)
        //    {
        //        for (int i = 0; i < tempRenderers.Length; i++)
        //        {
        //            tempRenderers[i].enabled = true;
        //        }
        //    }
        //    else
        //    {
        //        for (int i = 0; i < tempRenderers.Length; i++)
        //        {
        //            tempRenderers[i].enabled = false;
        //        }
        //    }

        //    yield return new WaitForSeconds(0.5f);
        //}
    }
}
