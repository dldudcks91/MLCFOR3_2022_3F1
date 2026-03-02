using UnityEngine;
using System.Collections;
using System.Text;

public class CloudManager : MonoSingleton<CloudManager>
{
    public int _ExistentCloudCnt = 0;
    //readonly string[] SlowName_Blank = { "Cloud_1", "Cloud_1", "Cloud_1", "Cloud_1", "Cloud_1", "Cloud_1", "Cloud_1", "Cloud_1", "Cloud_1", "Cloud_1" };
    StringBuilder sb = new StringBuilder();

    // Use this for initialization
    void Start ()
    {
        StartCoroutine("CreateCloud");
	}

    IEnumerator CreateCloud()
    {
        while (true)
        {
            if (_ExistentCloudCnt <= 0) //  필드에 나와있는 구름의 수를 한정함
            {
                CloudCreate();
                _ExistentCloudCnt++;
            }

            yield return null;
        }
    }

    int temp_index = 0;
    string temp_CName = "";
    Vector3 _VZero = Vector3.zero;
    Vector3 temp_pos = new Vector3();
    Quaternion _QIdentity = Quaternion.identity;

    float temp_x = 0.0f;
    float temp_z = 0.0f;
    float temp_spd = 0.0f;

    void CloudCreate()
    {
        temp_index = Random.Range(1, 3);
        sb.Length = 0;
        temp_CName = sb.AppendFormat("Cloud_{0}", temp_index).ToString();

        GameObject Cloud = null;
        Cloud = MapPoolManager.instance.Instantiate(temp_CName);

        temp_pos = _VZero;
        temp_x = Random.Range(-5.0f, 10.0f);
        temp_pos.x = temp_x;
        temp_pos.y = 3.0f;
        temp_z = Random.Range(15.0f, 30.0f);
        temp_pos.z = temp_z;

        temp_spd = Random.Range(0.3f, 1.5f);

        if(temp_index == 1)
            Cloud.GetComponent<Cloud>().Init(temp_spd, temp_pos, _QIdentity, true);
        else
            Cloud.GetComponent<Cloud>().Init(temp_spd, temp_pos, _QIdentity, false);
    }
}
