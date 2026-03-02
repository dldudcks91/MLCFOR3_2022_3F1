//using UnityEngine;
//using System.Collections.Generic;
//public class UIScaleOnCenter : MonoBehaviour
//{

//    /// <summary>
//    /// Scale applies to all involved childs, dependent on distance from center object,
//    /// the higher distance the lower scale modifier is applied.
//    /// </summary>

//    public Vector3 scaleIncreaseBy = Vector3.zero;

//    /// <summary>
//    /// Variable describe how much items around centered object will take effect of scale.
//    /// </summary>

//    public int childsInvolved = 2;
//    private float maxOffset;

//    private UISprite[] items;
//    private Vector3[] _itemsOriginalPosition;
//    private Vector3[] startingScale;

//    private bool scrollViewIsHorizontal;

//    //UIDraggablePanel mDrag;
//    UIScrollView mScrollView;

//    public GameObject mCenterPivot;

//    private int _itemWidth;
//    private int _itemHeight;
//    private int _itemScale;

//    private List<int> _calcIndex = new List<int>();

//    Transform dt;
//    Vector3 center;
//    Transform trans;

//    public UICenterOnChild _UCOC;
//    //public GameObject _CenterObj;

//    void Start()
//    {
//        if (mScrollView == null)
//        {
//            mScrollView = NGUITools.FindInParents<UIScrollView>(gameObject);

//            if (mScrollView == null)
//            {
//                Debug.LogWarning(GetType() + " requires " + typeof(UIScrollView) + " on a parent object in order to work", this);
//                Destroy(this);
//            }
//        }

//        //if (mDrag == null)
//        //{
//        //    mDrag = NGUITools.FindInParents<UIDraggablePanel>(gameObject);

//        //    if (mDrag == null)
//        //    {
//        //        Debug.LogWarning(GetType() + " requires " + typeof(UIDraggablePanel) + " on a parent object in order to work", this);
//        //        Destroy(this);
//        //    }

//        //}

//        UIGrid grid = GetComponent<UIGrid>();

//        if (grid == null)
//        {
//            Debug.LogWarning(GetType() + " requires " + typeof(UIGrid) + " object in order to work", this);
//            Destroy(this);
//        }

//        if (grid.arrangement == UIGrid.Arrangement.Horizontal)
//        {
//            maxOffset = grid.cellWidth * childsInvolved;
//            scrollViewIsHorizontal = true;
//        }
//        else
//        {
//            scrollViewIsHorizontal = false;
//            maxOffset = grid.cellHeight * childsInvolved;
//            //maxOffset = grid.cellHeight;
//        }

//        Transform trans = transform;
//        int childCount = trans.childCount;

//        items = new UISprite[childCount];
//        _itemsOriginalPosition = new Vector3[childCount];
     
//        startingScale = new Vector3[childCount];

//        for (int i = 0; i < childCount; i++)
//        {
//            Transform child = trans.GetChild(i);
//            items[i] = child.GetComponentInChildren<UISprite>();
//            startingScale[i] = child.localScale;
//            _itemsOriginalPosition[i] = items[i].transform.localPosition;
//        }

//        _itemWidth = items[0].width;
//        _itemHeight = items[0].height;
//        _itemScale = (int)items[0].gameObject.transform.localScale.x;

//        dt = mScrollView.panel.cachedTransform;
//        center = mCenterPivot.transform.position;
//        trans = transform;
//    }
//    public float temp_1 = 0.0f;
//    //void Update()
//    //{
//    //    if (mScrollView.panel == null) return;

//    //    Transform dt = mScrollView.panel.cachedTransform;
//    //    //Vector3 center = dt.localPosition;

//    //    Vector3 center = mCenterPivot.transform.position;
//    //    Transform trans = transform;

//    //    for (int i = 0, imax = items.Length; i < imax; i++)
//    //    {
//    //        //float distance = (scrollViewIsHorizontal == true) ? Mathf.Abs(center.x + items[i].transform.parent.localPosition.x) : Mathf.Abs(center.y + items[i].transform.parent.localPosition.y);
//    //        float distance = (scrollViewIsHorizontal == true) ? Mathf.Abs(center.x + items[i].transform.parent.position.x) : Mathf.Abs(center.y - items[i].transform.position.y);

//    //        //float modifierStrength = 1.0f - distance / maxOffset;

//    //        if (i == 0)
//    //        {
//    //            temp_1 = distance;
//    //            //Debug.Log("1 distance : " + temp_1.ToString());
//    //        }


//    //        //if (modifierStreng    th > 0.0f)

//    //        //if (distance > 2.10f)
//    //        //{
//    //        //    float modifierStrength = Mathf.Max(0f, (.1f - distance) * 4f);
//    //        //    Debug.LogError("modifierStrength = " + modifierStrength);
//    //        //    items[i].depth = Mathf.RoundToInt(modifierStrength * 10.0f);
//    //        //    items[i].transform.localScale = new Vector3(
//    //        //        startingScale[i].x - scaleIncreaseBy.x * modifierStrength,
//    //        //        startingScale[i].y - scaleIncreaseBy.y * modifierStrength,
//    //        //        startingScale[i].z - scaleIncreaseBy.z * modifierStrength);
//    //        //}

//    //        if (distance < .2f)
//    //        {
//    //            float modifierStrength = 0.5f + (((0.2f - distance) / 0.2f) * (1.2f - 0.5f));
//    //            //Debug.LogError("modifierStrength = " + modifierStrength);
//    //            //items[i].depth = Mathf.RoundToInt(modifierStrength * 10.0f);
//    //            Vector3 temp_vector = Vector3.one;
//    //            temp_vector *= modifierStrength;
//    //            items[i].transform.localScale = temp_vector;

//    //            //float modifierStrength = Mathf.Max(0f, (.1f - distance) * 4f);
//    //            //Debug.LogError("modifierStrength = " + modifierStrength);
//    //            //items[i].depth = Mathf.RoundToInt(modifierStrength * 10.0f);
//    //            //items[i].transform.localScale = new Vector3(
//    //            //    startingScale[i].x + scaleIncreaseBy.x * modifierStrength,
//    //            //    startingScale[i].y + scaleIncreaseBy.y * modifierStrength,
//    //            //    startingScale[i].z + scaleIncreaseBy.z * modifierStrength);

//    //            float baseScale = items[i].transform.localScale.x - 1f;
//    //            int calcXpos = (int)(_itemWidth * baseScale);
//    //            int calsYpos = (int)(_itemHeight * baseScale);
//    //            int calcScalse = (int)(_itemScale * baseScale);
//    //            int startIndex = Mathf.Max(0, i - 2);
//    //            int maxIndex = Mathf.Min(i + 2, items.Length - 1);
//    //            Vector3 position = Vector3.zero;
//    //            Vector3 Scale = Vector3.one;
//    //            _calcIndex.Clear();
//    //            for (int idx = startIndex; idx <= maxIndex; idx++)
//    //            {
//    //                float multiValue = 0;
//    //                if (idx < i)
//    //                    multiValue = i - idx;
//    //                else if(idx > i)
//    //                    multiValue = idx - i;

//    //                if (multiValue == 2)
//    //                    multiValue = 1.2f;

//    //                if (idx < i)
//    //                {
//    //                    //가로인지 새로인지
//    //                    switch (mScrollView.movement)
//    //                    {
//    //                        case UIScrollView.Movement.Horizontal:
//    //                            {

//    //                            }
//    //                            break;
//    //                        case UIScrollView.Movement.Vertical:
//    //                            {
//    //                                //Scale = startingScale[idx];
//    //                                //Scale.x += (calcScalse * multiValue);
//    //                                //Scale.y += (calcScalse * multiValue);
//    //                                //Scale.z += (calcScalse * multiValue);
//    //                                //items[idx].transform.localScale = Scale;

//    //                                position = _itemsOriginalPosition[idx];
//    //                                position.y += (calsYpos * multiValue);
//    //                                items[idx].transform.localPosition = position;
//    //                            }
//    //                            break;
//    //                    }
//    //                    _calcIndex.Add(idx);
//    //                }
//    //                else if (idx > i)
//    //                {
//    //                    switch (mScrollView.movement)
//    //                    {
//    //                        case UIScrollView.Movement.Horizontal:
//    //                            {

//    //                            }
//    //                            break;
//    //                        case UIScrollView.Movement.Vertical:
//    //                            {
//    //                                //Scale = startingScale[idx];
//    //                                //Scale.x -= (calcScalse * multiValue);
//    //                                //Scale.y -= (calcScalse * multiValue);
//    //                                //Scale.z -= (calcScalse * multiValue);
//    //                                //items[idx].transform.localScale = Scale;

//    //                                position = _itemsOriginalPosition[idx];
//    //                                position.y -= (calsYpos * multiValue);
//    //                                items[idx].transform.localPosition = position;
//    //                            }
//    //                            break;
//    //                    }
//    //                    _calcIndex.Add(idx);
//    //                }
//    //                else
//    //                    continue;

//    //            }

//    //        }
//    //        else
//    //        {
//    //            bool isBreak = false;
//    //            for(int idx = 0; idx < _calcIndex.Count; idx++)
//    //            {
//    //                if (_calcIndex[idx] == i)
//    //                {
//    //                    isBreak = true;
//    //                    break;
//    //                }
//    //            }

//    //            if (isBreak)
//    //                continue;

//    //            items[i].depth = 0;
//    //            items[i].transform.localPosition = _itemsOriginalPosition[i];
//    //            //items[i].transform.localScale = new Vector3(startingScale[i].x, startingScale[i].y, startingScale[i].z);
//    //            items[i].transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
//    //        }

//    //        //if (modifierStrength > 0.0f)
//    //        //{
//    //        //    items[i].depth = Mathf.RoundToInt(modifierStrength * 10.0f);
//    //        //    items[i].transform.parent.localScale = new Vector3(
//    //        //        startingScale[i].x + scaleIncreaseBy.x * modifierStrength,
//    //        //        startingScale[i].y + scaleIncreaseBy.y * modifierStrength,
//    //        //        startingScale[i].z + scaleIncreaseBy.z * modifierStrength);
//    //        //}
//    //        //else
//    //        //{
//    //        //    items[i].depth = 0;
//    //        //    items[i].transform.parent.localScale = new Vector3(startingScale[i].x, startingScale[i].y, startingScale[i].z);
//    //        //}
//    //    }

//    //    //if (mDrag.panel == null) return;

//    //    //Transform dt = mDrag.panel.cachedTransform;
//    //    //Vector3 center = dt.localPosition;

//    //    //Transform trans = transform;

//    //    //for (int i = 0, imax = items.Length; i < imax; i++)
//    //    //{
//    //    //    float distance = (scrollViewIsHorizontal == true) ? Mathf.Abs(center.x + items[i].transform.parent.localPosition.x) :
//    //    //                                                                                                            Mathf.Abs(center.y + items[i].transform.parent.localPosition.y);

//    //    //    float modifierStrength = 1.0f - distance / maxOffset;

//    //    //    if (modifierStrength > 0.0f)
//    //    //    {
//    //    //        items[i].depth = Mathf.RoundToInt(modifierStrength * 10.0f);
//    //    //        items[i].transform.parent.localScale = new Vector3(startingScale[i].x + scaleIncreaseBy.x * modifierStrength,
//    //    //                                                                                                           startingScale[i].y + scaleIncreaseBy.y * modifierStrength,
//    //    //                                                                                                           startingScale[i].z + scaleIncreaseBy.z * modifierStrength);
//    //    //    }
//    //    //    else
//    //    //    {
//    //    //        items[i].depth = 0;
//    //    //        items[i].transform.parent.localScale = new Vector3(startingScale[i].x, startingScale[i].y, startingScale[i].z);
//    //    //    }
//    //    //}
//    //}

    
    
//    //float temp_maxYdis = 0.4f;
//    float temp_IV = 150.0f;
    

//    //void Update()
//    //{
//    //    if (mScrollView.panel == null)
//    //        return;

//    //    //Transform dt = mScrollView.panel.cachedTransform;
//    //    ////Vector3 center = dt.localPosition;
//    //    //Vector3 center = mCenterPivot.transform.position;
//    //    //Transform trans = transform;

//    //    for (int i = 0, imax = items.Length; i < imax; i++)
//    //    {
//    //        float distance = (scrollViewIsHorizontal == true) ? Mathf.Abs(center.x + items[i].transform.parent.position.x) : Mathf.Abs(center.y - items[i].transform.position.y);
//    //        float dis = center.y - items[i].transform.position.y;
//    //        if (i == 0)
//    //            temp_1 = distance;

//    //        //if (distance < temp_maxYdis)
//    //        //{
//    //        //    //float modifierStrength = (((temp_maxYdis - distance) / temp_maxYdis) * 80f);
//    //        //    float modifierStrength = 0f + (((temp_maxYdis - distance) / temp_maxYdis) * (200.0f - 0f));
//    //        //    //float modifierStrength = 20.0f;
//    //        //    //modifierStrength *= 1.3f;
//    //        //    if (dis < 0)
//    //        //    {
//    //        //        Vector3 temp_p = _itemsOriginalPosition[i];
//    //        //        temp_p.y += modifierStrength;//temp_IV * modifierStrength;
//    //        //        items[i].transform.localPosition = temp_p;
//    //        //    }
//    //        //    else
//    //        //    {
//    //        //        Vector3 temp_p = _itemsOriginalPosition[i];
//    //        //        temp_p.y -= modifierStrength;//temp_IV * modifierStrength;
//    //        //        items[i].transform.localPosition = temp_p;
//    //        //    }
//    //        //}
//    //        //else
//    //        //{
//    //        //    items[i].transform.localPosition = _itemsOriginalPosition[i];
//    //        //}

//    //        if (distance < temp_maxYdis)
//    //        {
//    //            items[i].transform.localPosition = _itemsOriginalPosition[i];
//    //        }
//    //        else
//    //        {
//    //            float modifierStrength = (((temp_maxYdis - distance) / temp_maxYdis) * 80f);
//    //            if (dis < 0)
//    //            {
//    //                Vector3 temp_p = _itemsOriginalPosition[i];
//    //                temp_p.y += temp_IV + modifierStrength;
//    //                items[i].transform.localPosition = temp_p;
//    //            }
//    //            else
//    //            {
//    //                Vector3 temp_p = _itemsOriginalPosition[i];
//    //                temp_p.y -= temp_IV + modifierStrength;
//    //                items[i].transform.localPosition = temp_p;
//    //            }
//    //        }

//    //        if (distance < temp_maxdis)
//    //        {
//    //            float modifierStrength = min_Size + (((temp_maxdis - distance) / temp_maxdis) * (1.0f - min_Size));
//    //            Vector3 temp_vector = Vector3.one;
//    //            temp_vector *= modifierStrength;
//    //            items[i].transform.localScale = temp_vector;
//    //            //items[i].transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
//    //        }
//    //        else
//    //        {
//    //            items[i].transform.localScale = new Vector3(min_Size, min_Size, min_Size);
//    //        }
//    //    }
//    //}

//    public float maxoff = 200.0f;
//    public float minoff = 0.0f;
//    //float temp_maxYdis = 2.0f;
//    public float temp_maxdis = 0.4f;

//    public float A = 1.0f;
//    public float B = 1.0f;
//    public float C = 1.0f;
//    public float D = 1.0f;
//    public float E = 1.0f;
//    public float F = 1.0f;

//    public float max_Size = 1.0f;
//    public float min_Size = 0.4f;


//    void LateUpdate()
//    {
//        if (mScrollView.panel == null)
//            return;

//        for (int i = 0, imax = items.Length; i < imax; i++)
//        {
//            //float distance = (scrollViewIsHorizontal == true) ? Mathf.Abs(center.x + items[i].transform.position.x) : Mathf.Abs(center.y - items[i].transform.position.y);
//            float dis = center.y - items[i].transform.position.y;
//            float distance = Mathf.Abs(dis);

//            //  Position
//            if (distance < temp_maxdis)
//            {
//                items[i].transform.localPosition = _itemsOriginalPosition[i];

//                //float modifierStrength = min_Size + (((temp_maxdis - distance) / temp_maxdis) * (1.0f - min_Size));
//                float modifierStrength = min_Size + ((((temp_maxdis - (distance * E)) * A / temp_maxdis * B) * (max_Size - min_Size)) * C) * D;
//                Vector3 temp_vector = Vector3.one;
//                temp_vector *= modifierStrength;
//                items[i].transform.localScale = temp_vector;
//            }
//            else
//            {
//                float modifierStrength = minoff + ((((temp_maxdis - (distance * E)) * A / temp_maxdis * B) * (maxoff - minoff)) * C) * D;
//                if (dis < 0)
//                {
//                    Vector3 temp_p = _itemsOriginalPosition[i];
//                    temp_p.y += modifierStrength * F;
//                    items[i].transform.localPosition = temp_p;
//                }
//                else
//                {
//                    Vector3 temp_p = _itemsOriginalPosition[i];
//                    temp_p.y -= modifierStrength * F;
//                    items[i].transform.localPosition = temp_p;
//                }

//                items[i].transform.localScale = new Vector3(min_Size, min_Size, min_Size);
//            }
//        }
//    }
//}
