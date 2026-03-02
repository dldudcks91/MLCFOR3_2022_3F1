using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Text;

public struct PRODUCT_INFO
{
    public string texturename;
    public string producttitle;
    public string price;
}

public class ProductItem : MonoBehaviour
{
    public SHOP_PRODUCT _ShopProduct = SHOP_PRODUCT.NONE;

    public UITexture _UITexture;
    public UILabel _ProductTitle;
    public UILabel _Price;

    public PRODUCT_INFO _ProductInfo { get; private set; }

    private StringBuilder _sb = new StringBuilder();

    public void SetProductTitle()
    {

    }

    public void Init(PRODUCT_INFO info)
    {
        _ProductInfo = info;

        //Object temp_obj = Resources.Load("RenderTexture/Garage" + _ProductInfo.texturename);
        _UITexture.mainTexture = Resources.Load("RenderTexture/Garage/" + _ProductInfo.texturename) as RenderTexture;

        //_sb.Length = 0;
        //_sb.AppendFormat("{0:#,##0}", _SkillInfo.level);
        //_level.text = _sb.ToString();

        _sb.Length = 0;
        _sb.AppendFormat("{0}", _ProductInfo.producttitle);
        _ProductTitle.text = _sb.ToString();

        _sb.Length = 0;
        _sb.AppendFormat("{0}", _ProductInfo.price);
        _Price.text = _sb.ToString();

        //_sb.Length = 0;
        //_sb.AppendFormat("{0:#,##0}", _SkillInfo._score);
        //_score.text = _sb.ToString();
    }
}
