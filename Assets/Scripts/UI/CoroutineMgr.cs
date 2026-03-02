using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public struct CoroutineInfo
{
    public IEnumerator coroutine;
    public int Index;
    public CoroutineMgr.RUN_KIND runKind;
    public CoroutineMgr.KIND keyKind;
}

public class CoroutineMgr : MonoSingleton<CoroutineMgr>
{
    private static int m_Index;
    public enum KIND
    {
        co_UIDraggablePanel2_Smooth = 0,
        co_UIDraggablePanel2_Smooth2 = 0,
        co_UIDraggablePanel2_Alpha,
        SIZE,
    }

    public enum RUN_KIND
    {
        REMOVE,
        WAIT,
        SIZE,
    }


    private Dictionary<KIND, List<CoroutineInfo>> m_Dic = new Dictionary<KIND, List<CoroutineInfo>>();

    //protected override void Awake()
    //{
    //    base.Awake();
    //}

    //protected override void OnDestroy()
    //{
    //    base.OnDestroy();
    //}

    /// <summary>
    /// 코루틴 등록
    /// </summary>
    /// <param name="kind">코루틴 키</param>
    /// <param name="Coroutine">코루틴</param>
    /// <param name="runKind">연속으로 코루틴 들어오면 대기할지, 지우고 실행할지 구분</param>
    /// <returns>코루틴 정보 </returns>
    public CoroutineInfo RunCoroutine(KIND kind, IEnumerator Coroutine, RUN_KIND runKind = RUN_KIND.REMOVE)
    {
        if (m_Dic.ContainsKey(kind))
        {
            CoroutineInfo info = new CoroutineInfo();
            info.coroutine = Coroutine;
            info.Index = m_Index++;
            info.runKind = runKind;
            info.keyKind = kind;

            m_Dic[kind].Add(info);
        }
        else
        {
            List<CoroutineInfo> _list = new List<CoroutineInfo>();
            CoroutineInfo info = new CoroutineInfo();
            info.coroutine = Coroutine;
            info.Index = m_Index++;
            info.runKind = runKind;
            info.keyKind = kind;
            _list.Add(info);
            m_Dic.Add(kind, _list);
        }
        
        switch (runKind)
        {
            case RUN_KIND.REMOVE:
                if (m_Dic[kind].Count > 1)
                {
                    StopCoroutine(m_Dic[kind][0].coroutine);
                    m_Dic[kind].Remove(m_Dic[kind][0]);
                }
                StartCoroutine(m_Dic[kind][0].coroutine);
                return m_Dic[kind][0];
            case RUN_KIND.WAIT:
                {
                    if (m_Dic[kind].Count <= 1)
                    {
                        StartCoroutine(m_Dic[kind][0].coroutine);
                        return m_Dic[kind][0];
                    }
                    else
                        return m_Dic[kind][0];
                }
        }
        return new CoroutineInfo();
    }


    /// <summary>
    /// 코루틴 끝난후 처리하는 함수
    /// </summary>
    /// <param name="coroutineInfo"></param>
    /// <returns></returns>
    public CoroutineInfo resultCoroutine(CoroutineInfo coroutineInfo)
    {
        KIND kind = coroutineInfo.keyKind;
        if (m_Dic.ContainsKey(kind))
        {
            for (int idx = 0; idx < m_Dic[kind].Count; idx++)
            {
                if (coroutineInfo.Index == m_Dic[kind][idx].Index)
                {
                    m_Dic[kind].RemoveAt(idx);
                    break;
                }
            }

            if (m_Dic[kind].Count > 0 && m_Dic[kind][0].runKind == RUN_KIND.WAIT)
            {
                StartCoroutine(m_Dic[kind][0].coroutine);
                return m_Dic[kind][0];
            }
        }
        return new CoroutineInfo();
    }

    /// <summary>
    /// 코루틴 강제로 제거 
    /// </summary>
    /// <param name="key">제거할 코루틴의 등록키</param>
    /// <returns>지우면 true 없으면 false</returns>
    public bool removeCoroutine(KIND key)
    {
        if(m_Dic.ContainsKey(key))
        {
            Debug.Log(string.Format("지울 코루틴의 갯수 : {0}", m_Dic[key].Count));
            for(int idx = 0; idx < m_Dic[key].Count; idx++)
            {
                StopCoroutine(m_Dic[key][idx].coroutine);
            }

            m_Dic[key].Clear();
            m_Dic.Remove(key);
            Debug.Log(string.Format("지운 코루틴 등록키 : {0}", key));

            return true;
        }

        return false;
    }

    public int GetRemainCountOrRemove(KIND key, bool isRemove = false, int limitCount = 0)
    {
        if (m_Dic.ContainsKey(key))
        {
            int count = m_Dic[key].Count;
            if (isRemove)
            {
                if (count > limitCount)
                    removeCoroutine(key);
            }
            return count;
        }
        else
            return 0;
    }
}
